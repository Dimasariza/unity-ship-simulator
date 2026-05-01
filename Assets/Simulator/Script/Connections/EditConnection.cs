using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.IO.Ports;
using System.Linq;
using System;
public class EditConection : MonoBehaviour
{
    public TextMeshProUGUI editorTitle;
    public SettingsManager settingsManager;
    public ECDIS eCDIS;
    private TMP_InputField _userComment;
    private TMP_Dropdown _dataProtocol;
    private TMP_Dropdown? _baudRate;
    private TMP_Dropdown _dropdownPorts;
    private TMP_Dropdown _dropdownDirection;
    private TMP_InputField _networkAddress;
    private TMP_InputField _networkPort;
    private string[] availablePort;
    SimulatorSettings simulatorSettings;

    private string activeConType = "Serial";
    void Awake()
    {
        availablePort = SerialPort.GetPortNames();
        SetBaudRate(0);
        SetNetworkPort(0);
    }
    
    void OnEnable() {
        simulatorSettings = (SimulatorSettings)settingsManager.LoadSettings();

        ConnectionManager eCDISManager = simulatorSettings.connections.eCDISManager;
        ConnectionManager controlManager = simulatorSettings.connections.controlManager;
        ConnectionManager radarManager = simulatorSettings.connections.radarManager;
        ConnectionManager echosounderManager = simulatorSettings.connections.echosounderManager;
        ConnectionManager engineIndManager = simulatorSettings.connections.engineIndManager;

        switch(editorTitle.text)
        {
            case "Edit Ecdis":
                ConnectionEditor(eCDISManager);
            break;
            case "Edit Control":
                ConnectionEditor(controlManager);
            break;
            case "Edit Radar":
                ConnectionEditor(radarManager);
            break;
            case "Edit Echosounder":
                ConnectionEditor(echosounderManager);
            break;
            case "Edit Engine Indicator":
                ConnectionEditor(engineIndManager);
            break;
            default:
                SetActiveToggle("Serial");
            break;
        }
    }

    private void OnDisable() {
        SetDataProtocol("NMEA 0183");
        SetComment("");
    }

    private void ConnectionEditor(ConnectionManager connectionManager)
    {
        SetActiveToggle(connectionManager.connectionType);
        if(connectionManager.connectionType == "Serial")
        {
            GetAllPorts();
            SetBaudRate(connectionManager.baudRate);
            SetDataPort(connectionManager.portConnection);
        } 
        else if(connectionManager.connectionType == "Network")
        {
            SetNetworkAdress(connectionManager.networkConnection);
            SetNetworkPort(connectionManager.networkPort);
        }
        
        SetDataProtocol(connectionManager.dataProtocol);
        SetComment(connectionManager.comment);
        SetDirection(connectionManager.dataDirection);
    }

    void SetActiveToggle(string connectionType)
    {
        foreach(Transform toogles in GetBodyChild("Connection Type").Find("Options"))
        {
            Toggle toogle = toogles.GetComponent<Toggle>();
            if(toogle.name == connectionType) toogle.isOn = true;
            else toogle.isOn = false;
        }
        activeConType = connectionType;

        ReconstructToggle();
    }

    public void SwitchToggle()
    {
        foreach(Transform t in GetBodyChild("Connection Type").Find("Options"))
        {
            Toggle toggle = t.gameObject.GetComponent<Toggle>();
            if(toggle.isOn) activeConType = toggle.name;
        }

        ReconstructToggle();
    }

    void ReconstructToggle()
    {
        Transform address = GetBodyChild("Address");
        Transform dataPort = GetBodyChild("Data Port");
        Transform serialPort = GetBodyChild("Serial Data Port");
        Transform baudRate = GetBodyChild("Baud Rate");

        if(activeConType == "Serial")
        {
            serialPort.gameObject.SetActive(true);
            baudRate.gameObject.SetActive(true);
            address.gameObject.SetActive(false);
            dataPort.gameObject.SetActive(false);

            GetAllPorts();
        }
        else if(activeConType == "Network")
        {
            serialPort.gameObject.SetActive(false);
            baudRate.gameObject.SetActive(false);
            address.gameObject.SetActive(true);
            dataPort.gameObject.SetActive(true);
        }
    }

    private void GetAllPorts()
    {
        _dropdownPorts = 
        GetBodyChild("Serial Data Port")
        .Find("DropDown")
        .GetComponent<TMP_Dropdown>();

        _dropdownPorts.ClearOptions();
        _dropdownPorts.AddOptions(availablePort.ToList());
    }

    void SetNetworkAdress(string address)
    {
        _networkAddress = GetBodyChild("Address").Find("InputField").GetComponent<TMP_InputField>();
        _networkAddress.text = address;
    }

    void SetNetworkPort(int port)
    {
        _networkPort = GetBodyChild("Data Port").Find("InputField").GetComponent<TMP_InputField>();
        _networkPort.text = port.ToString();
    }

    void SetDataPort(string port)
    {
        int portIndex = Array.IndexOf(availablePort, port);
        _dropdownPorts.value = portIndex;
    }

    void SetBaudRate(int baudRateNumber)
    {
        _baudRate = GetBodyChild("Baud Rate")
        .Find("DropDown")
        .GetComponent<TMP_Dropdown>();
        List<string> tmp_dropdown = _baudRate.options.Select(n => n.text).ToList<string>();

        int baudrateIndex = tmp_dropdown.IndexOf(baudRateNumber.ToString());
        _baudRate.value = baudrateIndex;
    }

    void SetDataProtocol(string protocol)
    {
        _dataProtocol = GetBodyChild("Data Protocol")
        .Find("DropDown")
        .GetComponent<TMP_Dropdown>();

        string[] protocolList = {"NMEA 0183", "NMEA 2000"};
        int protocolIndex = Array.IndexOf(protocolList, protocol);
        _dataProtocol.value = protocolIndex;
    }

    void SetDirection(string direction)
    {
        _dropdownDirection = GetBodyChild("Direction")
        .Find("DropDown")
        .GetComponent<TMP_Dropdown>();

        string[] directionList = {"Out", "In/Out"};
        int directionIndex = Array.IndexOf(directionList, direction);
        _dropdownDirection.value = directionIndex;
    }

    void SetComment(string comment)
    {
        _userComment = GetBodyChild("User Comment").Find("InputField").GetComponent<TMP_InputField>();
        _userComment.text = comment;
    }

    Transform GetBodyChild(string child)
    {
        return transform.Find("Body").Find(child).transform;
    }

    public void OpenEditor(string titile = "")
    {
        editorTitle.text = titile;
        gameObject.transform.parent.gameObject.GetComponent<Image>().enabled = true;
        gameObject.SetActive(true);
    }

    public void CloseEditor()
    {
        gameObject.transform.parent.gameObject.GetComponent<Image>().enabled = false;
        gameObject.SetActive(false);
    }

    public void SaveSettings()
    {
        Connections connections = simulatorSettings.connections;

        string portConnection = "";
        int baudRate = 0;
        string networkConnection = "";
        int networkPort = 0;

        if(activeConType == "Serial")
        {
            portConnection = _dropdownPorts.options[_dropdownPorts.value].text;
            baudRate =  int.TryParse(_baudRate.options[_baudRate.value].text, out int temp) ? temp : 0;
        }
        else if(activeConType == "Network")
        {
            networkConnection = _networkAddress.text;
            networkPort = int.TryParse(_networkPort.text, out int temp) ? temp : 0;
        }

        if(editorTitle.text == "Edit Ecdis")
        {
            connections.eCDISManager.connectionType = activeConType;
            connections.eCDISManager.portConnection = portConnection;
            connections.eCDISManager.baudRate = baudRate;
            connections.eCDISManager.networkConnection = networkConnection;
            connections.eCDISManager.networkPort = networkPort;
            connections.eCDISManager.dataProtocol = _dataProtocol.options[_dataProtocol.value].text;
            connections.eCDISManager.dataProtocol = _dropdownDirection.options[_dropdownDirection.value].text;
            connections.eCDISManager.comment = _userComment.text;
        } 
        else if(editorTitle.text == "Edit Control")
        {
            connections.controlManager.connectionType = activeConType;
            connections.controlManager.portConnection = portConnection;
            connections.controlManager.baudRate = baudRate;
            connections.controlManager.networkConnection = networkConnection;
            connections.controlManager.networkPort = networkPort;
            connections.controlManager.dataProtocol = _dataProtocol.options[_dataProtocol.value].text;
            connections.controlManager.dataProtocol = _dropdownDirection.options[_dropdownDirection.value].text;
            connections.controlManager.comment = _userComment.text;
        }
        else if(editorTitle.text == "Edit Radar")
        {
            connections.radarManager.connectionType = activeConType;
            connections.radarManager.portConnection = portConnection;
            connections.radarManager.baudRate = baudRate;
            connections.radarManager.networkConnection = networkConnection;
            connections.radarManager.networkPort = networkPort;
            connections.radarManager.dataProtocol = _dataProtocol.options[_dataProtocol.value].text;
            connections.radarManager.dataProtocol = _dropdownDirection.options[_dropdownDirection.value].text;
            connections.radarManager.comment = _userComment.text;
        }
        else if(editorTitle.text == "Edit Echosounder")
        {            
            connections.echosounderManager.connectionType = activeConType;
            connections.echosounderManager.portConnection = portConnection;
            connections.echosounderManager.baudRate = baudRate;
            connections.echosounderManager.networkConnection = networkConnection;
            connections.echosounderManager.networkPort = networkPort;
            connections.echosounderManager.dataProtocol = _dataProtocol.options[_dataProtocol.value].text;
            connections.echosounderManager.dataProtocol = _dropdownDirection.options[_dropdownDirection.value].text;
            connections.echosounderManager.comment = _userComment.text;
        }
        else if(editorTitle.text == "Edit Engine Indicator")
        {
            connections.engineIndManager.connectionType = activeConType;
            connections.engineIndManager.portConnection = portConnection;
            connections.engineIndManager.baudRate = baudRate;
            connections.engineIndManager.networkConnection = networkConnection;
            connections.engineIndManager.networkPort = networkPort;
            connections.engineIndManager.dataProtocol = _dataProtocol.options[_dataProtocol.value].text;
            connections.engineIndManager.dataProtocol = _dropdownDirection.options[_dropdownDirection.value].text;
            connections.engineIndManager.comment = _userComment.text;
        }

        settingsManager.SaveSettings(simulatorSettings);

        switch(editorTitle.text)
        {
            case "Edit Ecdis":
                eCDIS.SetupEcdisManager();
            break;
        }

        
        CloseEditor();
    }

}
