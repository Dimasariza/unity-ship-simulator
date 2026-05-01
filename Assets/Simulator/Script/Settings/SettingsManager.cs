using System;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

[Serializable]
public class SimulatorSettings
{
    public DisplaysList display = new DisplaysList();
    public UserList user = new UserList();
    public Connections connections = new Connections();
}

public class SettingsManager : MonoBehaviour
{
    public string filePath;
    public SimulatorSettings simulatorSettings;

    private void Start()
    {
        // Determine the file path for settings.dat
        filePath = Path.Combine(Application.persistentDataPath, "settings.dat"); 

        simulatorSettings = (SimulatorSettings)LoadSettings();

        // Create a new settings file
        if (!File.Exists(filePath))
        {
            CreateNewSettingsFile();
        }
    }

    public void CreateNewSettingsFile()
    {
        Debug.Log("New settings.dat file created.");
        BinaryFormatter formatter = new BinaryFormatter();

        using (FileStream stream = new FileStream(filePath, FileMode.Create))
        {
            ScreenResolution resolution = new ScreenResolution(1920, 1080, 60);
            DisplaysList newDisplayList = new DisplaysList(new DisplayManager("Main Display - ITS Marine", 0, 0, 0, resolution));
            SimulatorSettings newSettings = new SimulatorSettings();
            newSettings.display = newDisplayList;
            
            formatter.Serialize(stream, newSettings);
        }

        Debug.Log($"Settings saved to {filePath}");
    }

    public void SaveSettings(object settings)
    {
        BinaryFormatter formatter = new BinaryFormatter();

        using (FileStream stream = new FileStream(filePath, FileMode.Create))
        {
            formatter.Serialize(stream, settings);
        }

        Debug.Log($"Settings saved to {filePath}");
    }

    public SimulatorSettings LoadSettings()
    {
        if (File.Exists(filePath))
        {
            BinaryFormatter formatter = new BinaryFormatter();

            using (FileStream stream = new FileStream(filePath, FileMode.Open))
            {
                return (SimulatorSettings)formatter.Deserialize(stream);
            }
        }
        else
        {
            Debug.LogWarning("Settings file not found.");
            return null;
        }
    }
}
