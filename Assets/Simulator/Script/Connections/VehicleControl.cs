using System.Collections;
using System.Collections.Generic;
using Crest.Examples;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class VehicleControl : MonoBehaviour
{
    // Update is called once per frame
    public GameObject allVehicle;
    private GameObject activeVehicle;
    private BoatAlignNormal vehicleScript;
    private bool playerControl = false;

    [SerializeField] 
    public GameObject controlConnection;
 
    void Start()
    {
        Debug.Log("Passed Object");
        SimulatorManager manager = gameObject.GetComponent<SimulatorManager>();
        Debug.Log(manager);
        // if (simulatorManager.Instance != null && simulatorManager.Instance.objectToPass != null)
        // {
        //     GameObject passedObject = simulatorManager.Instance.objectToPass;
            // passedObject.transform.position = new Vector3(0, 0, 0); // Example: move to origin
            // Now you can interact with the passedObject
        // }

        foreach(Transform child in allVehicle.transform)
        {

            if(child.gameObject.active) 
            {
                activeVehicle = child.gameObject;
                vehicleScript = activeVehicle.GetComponent<BoatAlignNormal>();
            }
        }
    }

    void Update() 
    {
        // SerialPortConnection connection = controlConnection.GetComponent<Control>().serial;
        // if(connection.serialPort.IsOpen)
        // {
        //     ControlingVehicle(connection.receivedData);
        // }   
    }
     
    public void ControlingVehicle(string data)
    {
        if(playerControl) return;
        
        string[] nmeaSentece = data.Split(",");
        string sentenceIdentifier = nmeaSentece[0];

        DateTime currentDate = DateTime.Now;

        if(sentenceIdentifier is "$IIRSA")
        {
            int rudder1 = int.Parse(nmeaSentece[1]);
            int rudder2 = int.Parse(nmeaSentece[3]);

            vehicleScript._steerBias += (rudder1 * 0.1f); 
        }

        if(sentenceIdentifier is "$PENG")
        {
            if(nmeaSentece[1] is "THR")
            {
                int throttle1 = -int.Parse(nmeaSentece[2]);
                int throttle2 = int.Parse(nmeaSentece[4]);

                vehicleScript._throttleBias = throttle1 / 8f;
            }
        }
    }
}
