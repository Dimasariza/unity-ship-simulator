using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BodySettings : MonoBehaviour
{
    // Start is called before the first frame update
    private SettingsManager settingsManager;
    private ScrollRect scrollRect;
    public GameObject sideBarButton;
    void Start()
    {
        settingsManager = gameObject.GetComponent<SettingsManager>();
    }

    void OnEnable()
    {
        scrollRect = gameObject.GetComponent<ScrollRect>();
        UserSettings();
        GameObject button = sideBarButton.transform.GetChild(0).gameObject;
        EventSystem.current.SetSelectedGameObject(button);
    }

    public void UserSettings()
    {
        ActivatedMenu("UsersSettings");
    }
    public void GraphicSettings()
    {
        ActivatedMenu("GraphicsSettings");
    }

    public void SoundSettings()
    {
        ActivatedMenu("SoundsSettings");
    }

    public void ConnectionsSettings()
    {
        ActivatedMenu("ConnectionsSettings");
    }

    public void DisplaysSettings()
    {
        ActivatedMenu("DisplaysSettings");
    }

    void ActivatedMenu(string menu)
    {
        foreach(Transform child in transform)
        {
            if(child.gameObject.name == menu)
            {
                child.gameObject.SetActive(true);
                scrollRect.content = child.GetComponent<RectTransform>();
            }
            else
            {
                child.gameObject.SetActive(false);
            }
        }
    }

    public GameObject GetChild(string child)
    {
        return gameObject.transform.Find(child).gameObject;
    }
}
