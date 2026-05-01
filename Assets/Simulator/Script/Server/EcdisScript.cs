using UnityEngine;
using System;
public class EcdisScript : MonoBehaviour
{
    private InstrumentsData shipInstrumentData = new InstrumentsData();
    public GameObject ship; 
    public ServerScript serverScript;
    
    // Start is called before the first frame update
    void Start()
    {
        serverScript = new ServerScript("127.0.0.1", 1984);
    }

    private void Update()
    {
        // SendMessageToClient("$GPGGA,161229.487,3723.2475,N,12158.3416,W,1,07,1.0,9.0,M,,,,0000*18");
        // SendMessageToClient("$GPVTG,309.62,T,,M,0.13,N,0.2,K,A*23");
        // SendMessageToClient("$GPRMC,161229.487,A,3723.2476,N,12158.3416,W,0.13,309.62,120598,,*10");
        // SendMessageToClient("$GPGGA,002153.000,3342.6618,N,11751.3858,W,1,10,1.2,27.0,M,-34.2,M,,0000*5E");
        // SendMessageToClient("$GPGGA,055814.841,0711.853,S,11243.400,E,1,12,1.0,0.0,M,0.0,M,,*7B"); 
        // SendMessageToClient("$GPGSA,A,3,01,02,03,04,05,06,07,08,09,10,11,12,1.0,1.0,1.0*30"); 
        // Debug.Log("Current UTC time: " + utcNow.ToString("HHmmss.fff"));
        // Debug.Log(CalculateCheckSum("GPGGA,161229.487,3723.2475,N,12158.3416,W,1,07,1.0,9.0,M,,,,"));
        // Debug.Log(shipInstrumentData.generateNMEA());
        // shipInstrumentData.SpeedOverGround = 10;
        // shipInstrumentData.CourseOverGround = 19;

        // if(!client.Client.Connected) return;

        // string utcNow = DateTime.UtcNow.ToString("HHmmss.fff");
        // Tuple<double, double> Ship1LatLong = new Tuple<double, double>(-7.208, 112.77815);
        // shipInstrumentData.Lat = TranslateLatLong(Ship1LatLong.Item1, Ship1LatLong.Item2, ship.transform.localPosition.z, ship.transform.localPosition.x).Item1;
        // shipInstrumentData.Lon = TranslateLatLong(Ship1LatLong.Item1, Ship1LatLong.Item2, ship.transform.localPosition.z, ship.transform.localPosition.x).Item2;
        // shipInstrumentData.Heading = (int)ship.transform.eulerAngles.y;

        // SendMessageToClient(shipInstrumentData.generateNMEA());
        // SendMessageToClient("$IIXDR,P,158300.00,P,MAIN,C,23.11,C,MAIN,U,13.86,V,MAIN*6A $IIXDR,T,804.50,R,MAIN*54 $IIXDR,G,1.16,H,MAIN*52");
        // string batteryVoltage = "IIXDR,U,10.0,V,STRT,U,5.0,A,STRT";
        // string checkSumBattery = CalculateCheckSum(batteryVoltage);
        // SendMessageToClient("$" + batteryVoltage + "*" + checkSumBattery);
        // string rudderSentence = "IIRSA," + 30 +",A,,";
        // // SendMessageToClient("$APHDM,046.1,M*30");
        // string checkSumRudder = CalculateCheckSum(rudderSentence);
        // SendMessageToClient("$" + rudderSentence + "*" + checkSumRudder);

        // string exTemperature = "IIXDR,C,100.0,C,ENGINEEXHAUST#0";
        // string checkSumExTemp = CalculateCheckSum(exTemperature);
        // SendMessageToClient("$" + exTemperature + "*" + checkSumExTemp);
        // SendMessageToClient("!AIVDM,1,1,,A,14eG;o@034o8sd<L9i:a;WF>062D,0*7D");

        // SendMessageToClient("$GPTTM,01,1.5,135.5,0.3,145.0,T,02,Vessel1,Active*2F");
        // SendMessageToClient("$GPTLL,4916.45,N,12311.12,W,01,Target1,Active*75");
        // DebugConnection();
    }

    public Tuple<double, double> TranslateLatLong(double old_lat, double old_long, double lat_translation_meters, double long_translation_meters)
    {
        double earth_rad = 6399.5936259;
        double m_lat = (1 / ((2 * Math.PI / 360) * earth_rad)) / 1000; 
        double lat_new = old_lat + (lat_translation_meters * m_lat);

        double m_long = (1 / ((2 * Math.PI / 360) * earth_rad)) / 1000;
        double long_new = old_long + (long_translation_meters * m_long) / Math.Cos(old_lat * (Math.PI / 180));

        return Tuple.Create(lat_new, long_new);
    }
}
