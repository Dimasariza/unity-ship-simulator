using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BodyLobbyMenu : MonoBehaviour
{
    private GameObject bodyMenu;

    
    // Start is called before the first frame update
    void Start()
    {
        bodyMenu = GetChild("Frame");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TriggerScene()
    {
        SceneManager.LoadSceneAsync((int)SceneIndexes.Persistence);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex == (int)SceneIndexes.Persistence)
        {
            GameObject targetObject = GameObject.Find("SimulatorManager");
            if (targetObject != null)
            {
                // targetObject.GetComponent<SimulatorManager>().LoadGame();
            }
        }
    }

    public void TrainingMenu()
    {
        ActivatedMenu("TrainingMenu");
    }

    public void SimulationMenu()
    {
        ActivatedMenu("SimulationMenu");
    }

    public void ManuveringTrainingMenu()
    {
        ActivatedMenu("ManuveringTraining");
    }

    public void SettingsMenu()
    {
        ActivatedMenu("SettingsMenu");
    } 

    void ActivatedMenu(string menu)
    {
        foreach(Transform child in bodyMenu.transform)
        {
            if(child.gameObject.name == menu)
            {
                child.gameObject.SetActive(true);
            }
            else
            {
                child.gameObject.SetActive(false);
            }
        }

        if(menu == "SimulationMenu")
        {
            GetChild("Button").SetActive(true);
        }
        else
        {
            GetChild("Button").SetActive(false);
        }
    }

    public GameObject GetChild(string child)
    {
        return gameObject.transform.Find(child).gameObject;
    }

    public void EnterIntroductionScene()
    {
        SceneManager.LoadScene("introduction");
    }

    public void EnterSimulationScene()
    {
        SceneManager.LoadScene("main");
    }
}
