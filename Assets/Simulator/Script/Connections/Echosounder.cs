using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class Echosounder : MonoBehaviour
{
    public ConnectionManager echosounderManager;
    private SettingsManager settingsManager;
    public bool enableConnection = true;
    public GameObject button;



    // Start is called before the first frame update
    void Start()
    {
        settingsManager = transform.GetComponent<SettingsManager>();
        echosounderManager = settingsManager.simulatorSettings.connections.echosounderManager;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnableOrDisableEchosounder()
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
