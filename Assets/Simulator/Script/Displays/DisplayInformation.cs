using UnityEngine;
using System;
using TMPro;
using UnityEngine.UI;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;

[Serializable]
public class DisplayManager
{
    public int displayIndex { get; set; }
    public string displayName { get; set; }
    public float verticalRotation { get; set; }
    public float horizontalRotation { get; set; }
    public ScreenResolution screenResolution { get; set; }
    public DisplayManager() 
    {}

    public DisplayManager(string name, int displayIndex, float verticalRotation, float horizontalRotation, ScreenResolution resolution)
    {
        this.displayName = name;
        this.displayIndex = displayIndex;
        this.verticalRotation = verticalRotation;
        this.horizontalRotation = horizontalRotation;
        this.screenResolution = resolution;
    }
}

[Serializable]
public class ScreenResolution
{   
    public int width {get; set;}
    public int height {get; set;}
    public int freq {get; set;}
    public ScreenResolution(int width, int height, int freq)
    {
        this.width = width;
        this.height = height;
        this.freq = freq;
    }
}

public class DisplayInformation : MonoBehaviour
{
    [Header("Display Information")]
    public TMP_Dropdown targetDisplay; 
    public TMP_Dropdown screenResolution;
    public Slider horizontalSlider;
    public Slider verticalSlider;
    public TMP_InputField horizontalInput;
    public TMP_InputField verticalInput;
    public DisplayManager displayManager;
    private DisplaySettings displaySettings;
    public GameObject targetCanvas;
    public GameObject targetCamera;
    private int prevCamrea; 

    void Awake()
    {
        // ActivateCanvasAndCamera(displayManager.displayIndex);
        // SetDisplaySettings();
    }

    void Start()
    {
        displaySettings = gameObject.transform.parent.GetComponent<DisplaySettings>();

        GetTargetScreen();
        GetScreenResolution();

        targetDisplay.onValueChanged.AddListener(OnTargetDisplayChanged);
        screenResolution.onValueChanged.AddListener(OnScreenResChanged);
        horizontalSlider.onValueChanged.AddListener(OnHSliderValueChanged);
        verticalSlider.onValueChanged.AddListener(OnVSliderValueChanged);
        horizontalInput.onEndEdit.AddListener(OnHInputValueChanged);
        verticalInput.onEndEdit.AddListener(OnVInputValueChanged);

        prevCamrea = displayManager.displayIndex;
        SetDisplaySettings();
    }

    void OnTargetDisplayChanged(int value)
    {
        Camera currentCam = targetCamera.transform.GetChild(value).GetComponent<Camera>();
        Camera prevCam = targetCamera.transform.GetChild(prevCamrea).GetComponent<Camera>();

        currentCam.gameObject.SetActive(true);
        prevCam.gameObject.SetActive(false);

        prevCamrea = value;

        UpdateData("displayIndex", value);
        UpdateData("displayName", displaySettings.availableDisplay[value]);

        Debug.Log("Display name : " + displaySettings.availableDisplay[value]);

        displaySettings.ShowDisplay();
        displaySettings.HideDisplay();
    }
  
    void ActivateCanvasAndCamera(int value)
    {
        // GameObject camera = displaySettings.targetCamera.transform.GetChild(value).gameObject;
        Debug.Log("On Target Display " + value);
        // camera.SetActive(true);
        // GameObject canvas = displaySettings.targetCanvas.transform.GetChild(value).gameObject;
        // canvas.SetActive(true);
    }

    void OnScreenResChanged(int value)
    {
        string displayRes = screenResolution.options[value].text;
        string[] resolution = Regex.Split(displayRes, @"\s*[x@|HZ]\s*");

        ScreenResolution res = new ScreenResolution(int.Parse(resolution[0]), int.Parse(resolution[1]), int.Parse(resolution[2]));

        UpdateData("screenResolution", res);
    }

    void OnHSliderValueChanged(float value)
    {
        horizontalInput.text = horizontalSlider.value.ToString("F2");
        UpdateData("horizontalRotation", value);
    }

    void OnVSliderValueChanged(float value)
    {
        verticalInput.text = verticalSlider.value.ToString("F2");
        UpdateData("verticalRotation", value);
    }

    void OnHInputValueChanged(string value)
    {
        horizontalSlider.value = float.Parse(horizontalInput.text);
        UpdateData("horizontalRotation", value);
    }

    void OnVInputValueChanged(string value)
    {
        verticalSlider.value = float.Parse(verticalInput.text);
        UpdateData("verticalRotation", value);
    }

    void UpdateData(string attr, object value)
    {
        displaySettings.simulatorSettings.display.activeDisplay
        .Where(pair => pair.displayName == displayManager.displayName)
        .ToList()
        .ForEach(n => SetPropertyValue(n, attr, value));

        displaySettings.settingsManager.SaveSettings(displaySettings.simulatorSettings);
    }

    static void SetPropertyValue(object obj, string propertyName, object value)
    {
        PropertyInfo prop = obj.GetType().GetProperty(propertyName);
        if (prop != null && prop.CanWrite)
        {
            if(value is ScreenResolution)
            {
                prop.SetValue(obj, value);
            }
            else if (value is float)
            {
                prop.SetValue(obj, float.Parse(value.ToString()));
            }
            else if(value is string)
            {
                prop.SetValue(obj, value.ToString());
            }
            else
            {
                prop.SetValue(obj, (int)value);
            }
        }
    }

    private void GetScreenResolution()
    {
        TMP_Dropdown screenResListDropDown =  
        gameObject.transform
        .Find("Setting")
        .Find("Resolution DropDown")
        .Find("ResDropDown").gameObject
        .GetComponent<TMP_Dropdown>();
        screenResListDropDown.ClearOptions();

        Resolution[] resolutions = Screen.resolutions;
        List<string> screenResolution = resolutions.Select(x => x.width + " x " + x.height + " @ " + x.refreshRate + "Hz").ToList();

        screenResListDropDown.AddOptions(screenResolution);

        string res = $"{displayManager.screenResolution.width} x {displayManager.screenResolution.height} @ {displayManager.screenResolution.freq}Hz";
        int index = screenResolution.FindIndex(n => n == res);
        screenResListDropDown.value = index > -1 ? index : 0;
    }

    private void GetTargetScreen()
    {
        TMP_Dropdown dispListDropDown =  
        gameObject.transform
        .Find("Setting")
        .Find("Target Display DropDown")
        .Find("TargetDropDown").gameObject
        .GetComponent<TMP_Dropdown>();

        dispListDropDown.ClearOptions();
        dispListDropDown.AddOptions(displaySettings.availableDisplay);

        dispListDropDown.value = displayManager.displayIndex;
    }

    void Inspect(string t)
    {
        TextMeshProUGUI testText =  
        gameObject.transform
        .Find("Setting")
        .Find("Target Display")
        .gameObject
        .GetComponent<TextMeshProUGUI>();
        testText.text = t;
    }

    void SetDisplaySettings()
    {
        horizontalSlider.value = displayManager.horizontalRotation;
        verticalSlider.value = displayManager.verticalRotation;
    }
}
