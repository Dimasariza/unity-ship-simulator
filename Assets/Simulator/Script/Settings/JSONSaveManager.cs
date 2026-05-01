using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.InteropServices;
using System;

public class JSONSaveManager : MonoBehaviour
{
    public string filePath;
    private void Start()
    {
        filePath = Application.persistentDataPath + "/userdata.json";
    }

    public struct ReturnSavingData
    {
        public object data;
        public bool complete;
    }

    public ReturnSavingData SaveData(object data)
    {
        ReturnSavingData returningData = new ReturnSavingData();
        returningData.data = data;
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(filePath, json);
            returningData.complete = true;
            Debug.Log($"Data saved to: {filePath}");
            return returningData;
        }
        catch(Exception e)
        {
            returningData.complete = false;
            Debug.Log($"Failed to save data: {e.Message}");
            return returningData;
        }
    }

    public string LoadData()
    {
        if (File.Exists(filePath))
        {
            Debug.Log("Data loaded successfully.");
            return File.ReadAllText(filePath);
            // return JsonUtility.FromJson<UserList>(json);
        }
        else
        {
            Debug.LogWarning("Save file not found!");
            return null;
        }
    }
}


