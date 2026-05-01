using UnityEngine;
using TMPro;
using System;

public class ECDIS : MonoBehaviour
{
    public ConnectionManager eCDISManager;
    private SettingsManager settingsManager;
    private SimulatorSettings simulatorSettings;
    public GameObject information;
    public GameObject button;
    public bool enableConnection = true;
    public ServerScript serverScript;
    public GameObject ship; 
    private InstrumentsData shipInstrumentData = new InstrumentsData();

    // Start is called before the first frame update
    void Start()
    {
        SetupEcdisManager();
        ConnectionManager ecdis = simulatorSettings.connections.eCDISManager;
        serverScript = new ServerScript(ecdis.networkConnection, ecdis.networkPort);
    }

    void Update()
    {
        if(!serverScript.client.Client.Connected) return;
        serverScript.SendMessageToClient(UpdateShipPosition());
    }

    public struct LotLan
    {
        public double lat;
        public double lon;
    }

    public string UpdateShipPosition()
    {
        LotLan shipLatLong = new LotLan();
        shipLatLong.lat = -7.208;
        shipLatLong.lon = 112.77815;

        shipInstrumentData.Lat = TranslateLatLon(shipLatLong.lat, shipLatLong.lon, ship.transform.localPosition.z, ship.transform.localPosition.x).lat;
        shipInstrumentData.Lon = TranslateLatLon(shipLatLong.lat, shipLatLong.lon, ship.transform.localPosition.z, ship.transform.localPosition.x).lon;

        return shipInstrumentData.generateNMEA();
    }

    public LotLan TranslateLatLon(double old_lat, double old_long, double lat_translation_meters, double long_translation_meters)
    {
        double earth_rad = 6399.5936259;
        double m_lat = (1 / ((2 * Math.PI / 360) * earth_rad)) / 1000; 
        double lat_new = old_lat + (lat_translation_meters * m_lat);

        double m_long = (1 / ((2 * Math.PI / 360) * earth_rad)) / 1000;
        double long_new = old_long + (long_translation_meters * m_long) / Math.Cos(old_lat * (Math.PI / 180));
        LotLan lotLan = new LotLan();
        lotLan.lat = lat_new;
        lotLan.lon = long_new;
        return lotLan;
    }

    public void SetupEcdisManager()
    {
        settingsManager = transform.GetComponent<SettingsManager>();
        simulatorSettings = (SimulatorSettings)settingsManager.LoadSettings();

        eCDISManager = simulatorSettings.connections.eCDISManager;

        SetInformation();
    }
    
    private void SetInformation()
    {
        SetTitleAndData("Type", eCDISManager.connectionType);
        SetTitleAndData("Direction", eCDISManager.dataDirection);
        SetTitleAndData("Protocol", eCDISManager.dataProtocol);
        SetTitleAndData("Comment", eCDISManager.comment);
        if(eCDISManager.connectionType == "Serial")
        {
            SetTitleAndData("NetworkAdress", eCDISManager.portConnection, "Port");
            SetTitleAndData("NetworkPort", eCDISManager.baudRate.ToString(), "Baudrate");
        } 
        else
        {
            SetTitleAndData("NetworkAdress", eCDISManager.networkConnection);
            SetTitleAndData("NetworkPort", eCDISManager.networkPort.ToString());
        }
    }

    private void SetTitleAndData(string child, string text, string setTitle = "")
    {
        Transform t = information.transform.Find(child);
        t.Find("Data").GetComponent<TextMeshProUGUI>().text = text;

        if(setTitle.Length > 0)
        {
            t.Find("Title").GetComponent<TextMeshProUGUI>().text = setTitle;
        }
    }

    public void EnableOrDisableEcdis()
    {
        TextMeshProUGUI buttonText = button.transform.Find("Activate").Find("Text").GetComponent<TextMeshProUGUI>(); 
        if(enableConnection)
        {
            // serial.CloseSerialPort();
            buttonText.text = "Enable";
        }
        else{
            // serial.OpenSerialPort();
            buttonText.text = "Disable";
        }
        enableConnection = !enableConnection;
    }
}
