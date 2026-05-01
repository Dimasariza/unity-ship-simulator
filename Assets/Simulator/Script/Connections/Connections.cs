using System;

[Serializable]
public class ConnectionManager
{
    public bool enableConnection {get; set;}
    public string connectionType {get; set;}
    public string portConnection {get; set;}
    public int baudRate {get; set;}
    public string networkConnection {get; set;}
    public int networkPort {get; set;}
    public string dataProtocol {get; set;}
    public string dataDirection {get; set;}
    public string comment {get; set;}
    public ConnectionManager()
    {}
}

[Serializable]
public class Connections
{
    public ConnectionManager eCDISManager = new ConnectionManager();
    public ConnectionManager controlManager = new ConnectionManager();
    public ConnectionManager radarManager = new ConnectionManager();
    public ConnectionManager echosounderManager = new ConnectionManager();
    public ConnectionManager engineIndManager = new ConnectionManager();
    public Connections()
    {
        eCDISManager.connectionType = "Network";
        eCDISManager.networkConnection = "127.0.0.1";
        eCDISManager.networkPort = 1981;
        eCDISManager.dataProtocol = "NMEA 0183";
        eCDISManager.dataDirection = "In/Out";
        eCDISManager.comment = "Connection for Ecdis";
        eCDISManager.enableConnection = true;

        controlManager.connectionType = "Serial";
        controlManager.portConnection = "COM3";
        controlManager.baudRate = 9600;
        controlManager.dataProtocol = "NMEA 0183";
        controlManager.dataDirection = "In/Out";
        controlManager.comment = "Connection for control";
        controlManager.enableConnection = true;

        radarManager.connectionType = "Network";
        radarManager.networkConnection = "127.0.0.1";
        radarManager.networkPort = 1982;
        radarManager.dataProtocol = "NMEA 0183";
        radarManager.dataDirection = "In/Out";
        radarManager.comment = "Connection for Radar";
        radarManager.enableConnection = true;

        echosounderManager.connectionType = "Network";
        echosounderManager.networkConnection = "127.0.0.1";
        echosounderManager.networkPort = 1983;
        echosounderManager.dataProtocol = "NMEA 0183";
        echosounderManager.dataDirection = "In/Out";
        echosounderManager.comment = "Connection for Echosounder";
        echosounderManager.enableConnection = true;

        engineIndManager.connectionType = "Network";
        engineIndManager.networkConnection = "127.0.0.1";
        engineIndManager.networkPort = 1984;
        engineIndManager.dataProtocol = "NMEA 0183";
        engineIndManager.dataDirection = "In/Out";
        engineIndManager.comment = "Connection for EngineIndicator";
        engineIndManager.enableConnection = true;
    }
}
