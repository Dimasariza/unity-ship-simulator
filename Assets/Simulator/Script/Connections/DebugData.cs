using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class DebugData : MonoBehaviour
{
    [SerializeField]
    public TextMeshProUGUI debugTitle;
    [SerializeField]
    public GameObject content;
    [SerializeField]
    public ScrollRect scrollRect;  // Reference to the ScrollRect component
    [SerializeField]
    public Control control;
    [SerializeField]
    public ECDIS eCDIS;
    [SerializeField]
    GameObject autoscrollToogle;
    
    private RectTransform contentRectTransform; 
    private bool autoscroll;
    private int maximumContent = 100;

    // Start is called before the first frame update
    void Start()
    {
        contentRectTransform = content.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        autoscroll = autoscrollToogle.GetComponent<Toggle>().isOn;

        if (scrollRect != null && contentRectTransform != null)
        {
            // If the user isn't actively scrolling, automatically scroll to the bottom
            if (autoscroll)
            {
                scrollRect.verticalNormalizedPosition = 0f; // Scroll to bottom
            }
        }

        switch(debugTitle.text)
        {
            case "Debug Ecdis":
                EcdisDebugging();
            break;
            case "Debug Control":
                ControlDebugging();
            break;
            case "Debug Radar":
                RadarDebugging();
            break;
            case "Debug Echosounder":
                EchosounderDebugging();
            break;
            case "Debug Engine Indicator":
                EngineIndDebugging();                
            break;
        }
    }

    void EcdisDebugging()
    {
        ServerScript server = eCDIS.serverScript;
        if(server.client.Client.Connected)
        {
            string[] msg = server.messageToClient.Split("$");
            foreach(string m in msg)
            {
                if(m.Length > 0)  SetTextToParent("$" + m );
            }
            maximumContent = 100;
        }
        else
        {
            SetTextToParent("Connection not available");
            maximumContent = 0;
        }
    }

    void ControlDebugging()
    {
        SerialPortConnection connection = control.serial;    
        DateTime currentDate = DateTime.Now;

        SetTextToParent("Debugging Control" + currentDate);
        
        if(connection.serialPort.IsOpen)
        {
            SetTextToParent(connection.receivedData);
            maximumContent = 100;
        }
        else
        {
            SetTextToParent("Connection not available");
            maximumContent = 0;
        }
    }

    void RadarDebugging()
    {

    }

    void EchosounderDebugging()
    {

    }

    void EngineIndDebugging()
    {

    }
    void SetTextToParent(string data)
    {

        if (content.transform.childCount > maximumContent)
        {
            // Get the first child
            Transform firstChild = content.transform.GetChild(0);

            // Destroy the first child
            Destroy(firstChild.gameObject);
        }

        if (data.Length > 0 && content != null)
        {
            GameObject newObject = NewText(data);
            // Set the parent of the child object to the parent object
            newObject.transform.SetParent(content.transform);

            // Optionally, reset local position, rotation, and scale if needed
            newObject.transform.localPosition = Vector3.zero;  // Zero position relative to the parent
            newObject.transform.localRotation = Quaternion.identity;  // Zero rotation
            newObject.transform.localScale = Vector3.one;  // Default scale (1,1,1)
        }
    }

    public void DebugEcdis()
    {
        debugTitle.text = "Debug Ecdis";
        OpenDebugging();
    }
    public void DebugControl()
    {
        debugTitle.text = "Debug Control";
        OpenDebugging();
    }

    public void DebugRadar()
    {
        debugTitle.text = "Debug Radar";
        OpenDebugging();
    }

    public void DebugEchosounder()
    {
        debugTitle.text = "Debug Echosounder";
        OpenDebugging();
    }

    public void DebugEngineInd()
    {
        debugTitle.text = "Debug Engine Indicator";
        OpenDebugging();
    }

    private void OpenDebugging()
    {
        gameObject.transform.parent.gameObject.GetComponent<Image>().enabled = true;
        gameObject.SetActive(true);
    }

    public void CloseDebugging()
    {
        foreach(Transform child in content.transform)
        {
            Destroy(child.gameObject);
        }
        gameObject.transform.parent.gameObject.GetComponent<Image>().enabled = false;
        gameObject.SetActive(false);
    }

    GameObject NewText(string text = "")
    {
        GameObject dataObject = new GameObject("Debug Data " + content.transform.childCount);
        RectTransform rectTransform = dataObject.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(800, 25);
        
        TextMeshProUGUI dataText = dataObject.AddComponent<TextMeshProUGUI>();
        dataText.verticalAlignment = VerticalAlignmentOptions.Middle;
        dataText.fontSize = 18;
        dataText.text = text;

        return dataObject;
    }
}
