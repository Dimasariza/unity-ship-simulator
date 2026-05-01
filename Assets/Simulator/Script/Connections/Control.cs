using UnityEngine;
using TMPro;
using System.IO;


/*
    Example data for throttle
    $PENG,THR,75.0,A,50.0,A*7D

    $PENG	Proprietary sentence identifier
    THR	Specifies throttle data
    75.0	Throttle position for engine 1 (75.0%)
    A	Status of engine 1 throttle data (A for data valid, V for data not valid)
    50.0	Throttle position for engine 2 (50.0%)
    A	Status of engine 2 throttle data (A for data valid, V for data not valid)   
    *7D	Checksum
*/

public class Control : MonoBehaviour
{
    private VehicleControl vehicleControl;
    public SerialPortConnection serial = new SerialPortConnection(); 
    public bool enableConnection = true;
    public GameObject information;
    public GameObject button;
    public SettingsManager settingsManager;
    public ConnectionManager controlManager;
    private SimulatorSettings simulatorSettings;
    
    // Start is called before the first frame update
    void Start()
    {
        SetupControlManager();

        vehicleControl = gameObject.GetComponent<VehicleControl>();
        serial.portName = controlManager.portConnection;
        serial.baudRate = controlManager.baudRate; 
        serial.OpenSerialPort();
        
        SetInformation();
    }

    void SetupControlManager()
    {
        settingsManager = transform.GetComponent<SettingsManager>();
        simulatorSettings = (SimulatorSettings)settingsManager.LoadSettings();

        controlManager = simulatorSettings.connections.controlManager;
    }


    private void SetInformation()
    {

        SetTitleAndData("Type", controlManager.connectionType);
        SetTitleAndData("Direction", controlManager.dataDirection);
        SetTitleAndData("Protocol", controlManager.dataProtocol);
        SetTitleAndData("Comment", controlManager.comment);
        if(controlManager.connectionType == "Serial")
        {
            SetTitleAndData("NetworkAdress", controlManager.portConnection, "Port");
            SetTitleAndData("NetworkPort", controlManager.baudRate.ToString(), "Baudrate");
        } 
        else
        {
            SetTitleAndData("NetworkAdress", controlManager.networkConnection);
            SetTitleAndData("NetworkPort", controlManager.networkPort.ToString());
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

    void OnApplicationQuit()
    {
        serial.CloseSerialPort();
    }

    public void EnableOrDisableControl()
    {
        TextMeshProUGUI buttonText = button.transform.Find("Activate").Find("Text").GetComponent<TextMeshProUGUI>(); 
        if(enableConnection)
        {
            serial.CloseSerialPort();
            buttonText.text = "Enable";
        }
        else{
            serial.OpenSerialPort();
            buttonText.text = "Disable";
        }
        enableConnection = !enableConnection;
    }
}
