using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SimulatorManager : MonoBehaviour
{
    public static SimulatorManager Instance;
    public GameObject objectToPass; // Reference to the object


    [SerializeField] private GameObject _loadingScreen;
    [SerializeField] private Image _progressBar;
    [SerializeField] private DisplaySettings _displaySettings;

    void Awake() {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else 
        {
            Destroy(gameObject);
        }

        _displaySettings.SetDisplaySetting();
        _displaySettings.ActivatedAllDisplay();
    }


    // Update is called once per frame
    public void LoadMainScene()
    {
        LoadScene((int)SceneIndexes.Main);
    }

    public void LoadIntroductionScene()
    {
        LoadScene((int)SceneIndexes.Introduction);
    }

    public void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex, LoadSceneMode.Additive);
        // scene.allowSceneActivation = false;
        // _loadingScreen.SetActive(true);
        // Slider slider = _progressBar.GetComponent<Slider>();

        // do {
        //     await Task.Delay(100);
        //     slider.value = scene.progress;
        //     Debug.Log(scene.progress);
        // } while (scene.progress < 0.9f);

        // slider.value = 1;

        // await Task.Delay(1000);
        // scene.allowSceneActivation = true;
        // _loadingScreen.SetActive(false);
    }
}
