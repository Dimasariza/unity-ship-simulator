using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using System.Threading.Tasks;
using System.IO;
using UnityEngine.UI;
using System.Linq;

[Serializable]
public class DisplaysList  : IEnumerable<DisplayManager>
{
    public List<DisplayManager> activeDisplay = new List<DisplayManager>();

    public DisplaysList(DisplayManager display)
    {
        activeDisplay.Add(display);
    }
    public DisplaysList()
    {}

    public DisplayManager this[int index]
    {
        get => activeDisplay[index];
    }

    public IEnumerator<DisplayManager> GetEnumerator()
    {
        return activeDisplay.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

public class DisplaySettings : MonoBehaviour
{
    [Header("Prefab and game object")]
    public GameObject targetCanvas;
    public GameObject targetCamera;
    public GameObject canvasPrefab;
    public GameObject cameraPrefab;

    [Header("Display Settings")]
    public GameObject displayInformation;
    public SettingsManager settingsManager;
    public SimulatorSettings simulatorSettings;

    public enum ShowStates
    {
        Hide = 0,
        Normal = 1,
        Minimized = 2,
        Maximized = 3,
        ShowNoActivateRecentPosition = 4,
        Show = 5,
        MinimizeActivateNext = 6,
        MinimizeNoActivate = 7,
        ShowNoActivate = 8,
        Restore = 9,
        ShowDefault = 10,
        ForceMinimize = 11
    }

    static int hWnd = 0;
    private const int SW_SHOW = 5;
    private const int SW_HIDE = 0;

    [DllImport("User32")]
    private static extern int ShowWindowAsync(int hwnd, int nCmdShow);

    [DllImport("user32.dll", EntryPoint = "FindWindowEx", CharSet = CharSet.Auto)]
    static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll", EntryPoint = "SetWindowText", SetLastError = true)]
    private static extern bool SetWindowText(IntPtr hWnd, string lpString);
    private const string UNITY_WINDOW_CLASS = "UnityWndClass"; // Default Unity window class on Windows
    public List<string>  availableDisplay = new List<string>();
    
    public void Awake()
    {

    }

    public void SetDisplaySetting()
    {
        settingsManager.filePath = Path.Combine(Application.persistentDataPath, "settings.dat"); 
        simulatorSettings = (SimulatorSettings)settingsManager.LoadSettings();

        foreach(DisplayManager d in simulatorSettings?.display)
        {
            AddInformationDisplay(d);
        }
    }

    public void ActivatedAllDisplay()
    {
        // Change Main display and at to active list
        Display.displays[0].Activate();
        IntPtr mainWindow = FindWindow(UNITY_WINDOW_CLASS, Application.productName);
        string mainTitle = "Main Display - ITS Marine";
        if (mainWindow != IntPtr.Zero)
        {
            SetWindowText(mainWindow, mainTitle);
        }
        if(!availableDisplay.Contains(mainTitle)) 
        {
            availableDisplay.Add(mainTitle);
        }

        // for(int i = 1; i < 5; i++){
        //     availableDisplay.Add("Test Display " + i);
        //     AddCamera(i);
        //     AddCanvas(i);
        // }
  
        // Check secondary display
        IntPtr secondaryWindow = IntPtr.Zero;
        for (int i = 1; i < Display.displays.Length; i++)
        {
            Display.displays[i].Activate();
            if((secondaryWindow = FindWindow(null, "Unity Secondary Display")) != IntPtr.Zero)
            {
                string title = $"Secondary {i} - ITS Marine";
                SetWindowText(secondaryWindow, title);
                if(!availableDisplay.Contains(title))
                {
                    availableDisplay.Add(title);
                }
            }
            AddCanvas(i);
            AddCamera(i);
        }

        foreach(DisplayManager d in simulatorSettings?.display)
        {
            ActivatedCanvasAndCamera(d);
        }

        HideDisplay();
    }
    
    public void HideDisplay()
    {
        foreach(string d in availableDisplay)
        {
            DisplayManager result = simulatorSettings.display.activeDisplay.Find(n => n.displayName == d);
            if(result == null) {
                hWnd = FindWindow(null, d).ToInt32();
                ShowWindowAsync(hWnd, SW_HIDE);
            }
        }
    }

    public void ShowDisplay()
    {
        foreach(string d in availableDisplay)
        {
            hWnd = FindWindow(null, d).ToInt32();
            ShowWindowAsync(hWnd, SW_SHOW);
        }
    }

    public void DeleteInformationDisplay(DisplayManager d, int number)
    {
        Destroy(transform.GetChild(number - 1).gameObject);

        simulatorSettings.display.activeDisplay.RemoveAll(pair => pair.displayIndex == d.displayIndex);
        settingsManager.SaveSettings(simulatorSettings);
        HideDisplay(); 
    }

    public void AddWindows()
    {
        int displayLength = simulatorSettings.display.activeDisplay.Count; 
        if (displayLength > 6) return;
        ShowDisplay();

        ScreenResolution resolution = new ScreenResolution(1920, 1080, 60);
        DisplayManager newDisplay = new DisplayManager($"Secondary {displayLength} - ITS Marine", displayLength, 0, 0, resolution);
        AddInformationDisplay(newDisplay);

        simulatorSettings.display.activeDisplay.Add(newDisplay);
        settingsManager.SaveSettings(simulatorSettings);

        HideDisplay();
    }   

    public void ActivatedCanvasAndCamera(DisplayManager d)
    {
        Camera camera = targetCamera.transform.GetChild(d.displayIndex).GetComponent<Camera>();
        GameObject canvas = targetCanvas.transform.GetChild(d.displayIndex).gameObject;
        ViewFrustrum cameraView = camera.gameObject.GetComponent<ViewFrustrum>();
        camera.gameObject.SetActive(true);
        canvas.SetActive(true);
        cameraView.horizontalOblique = d.horizontalRotation;
        cameraView.verticalOblique = d.verticalRotation;
    }

    void AddInformationDisplay(DisplayManager d)
    {
        GameObject newObject = Instantiate(displayInformation, transform.position, Quaternion.identity);
        DisplayInformation disp = newObject.GetComponent<DisplayInformation>();
        disp.displayManager = d;
        disp.targetCamera = targetCamera;
        disp.targetCanvas = targetCanvas;
        GameObject informationHeader = newObject.transform.Find("Head").gameObject; 
        string title = d.displayIndex == 0 ? "Main Window" : $"Secondary {d.displayIndex} Window";
        informationHeader.transform.Find("WindowTitle").GetComponent<TextMeshProUGUI>().text = title;
        GameObject deleteBtn = informationHeader.transform.Find("Button").transform.Find("Delete").gameObject;
        deleteBtn.SetActive(d.displayIndex > 0);
        deleteBtn.GetComponent<Button>().onClick.AddListener(() => DeleteInformationDisplay(d, transform.childCount));
        DisplayInformation information = newObject.GetComponent<DisplayInformation>();

        newObject.transform.SetParent(transform); // Make it a child of this GameObject
    }

    public async void IdentifyDisplay()
    {
        ShowDisplay();

        for(int i = 0; i < targetCanvas.transform.childCount; i++)
        {
            GameObject cNumberObject = targetCanvas.transform.GetChild(i).Find("CanvasNumber").gameObject;
            cNumberObject.SetActive(true);
            TextMeshProUGUI cNumberText = cNumberObject.GetComponent<TextMeshProUGUI>();
            cNumberText.text = i.ToString();
        }

        await Task.Delay(1000);
        HideDisplay();

        for(int i = 0; i < targetCanvas.transform.childCount; i++)
        {
            GameObject cNumberObject = targetCanvas.transform.GetChild(i)?.Find("CanvasNumber").gameObject;
            if(cNumberObject != null) cNumberObject?.SetActive(false);
        }
    }

    void AddCanvas(int i)
    {
        GameObject newCanvasPrefab = Instantiate(canvasPrefab);
        // newCanvasPrefab.SetActive(false);
        newCanvasPrefab.transform.SetParent(targetCanvas.transform, true);
        Canvas newCanvas = newCanvasPrefab.GetComponent<Canvas>();
        newCanvas.targetDisplay = i;
    }

    void AddCamera(int i)
    {
        GameObject newCameraPrefab = Instantiate(cameraPrefab);

        newCameraPrefab.SetActive(false);
        newCameraPrefab.transform.SetParent(targetCamera.transform, true);
        Camera newCamera = newCameraPrefab.GetComponent<Camera>();

        newCamera.transform.localPosition = cameraPrefab.transform.localPosition;
        newCamera.transform.localRotation = cameraPrefab.transform.localRotation;
        newCamera.transform.localScale = cameraPrefab.transform.localScale;

        newCamera.targetDisplay = i;
    }
}
