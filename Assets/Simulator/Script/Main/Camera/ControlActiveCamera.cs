using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LerpCam = Crest.Examples.LerpCam;
using System.Linq;

public class ControlActiveCamera : MonoBehaviour
{
    List<GameObject> lerpCamList = new List<GameObject>();
    public GameObject vehicleCameras;
    public GameObject targetCamera;

    // Start is called before the first frame update
    void Start()
    {
        foreach(Transform child in transform)
        {
            lerpCamList.Add(child.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown("1"))
        {
            OrbitView();
        }
        else if(Input.GetKeyDown("2"))
        {
            BowView();
        }
        else if(Input.GetKeyDown("3"))
        {
            RoofTopView();
        }
        else if(Input.GetKeyDown("4"))
        {
            HelmsView();
        }
        else if(Input.GetKeyDown("5"))
        {
            PortSideView();
        }
        else if(Input.GetKeyDown("6"))
        {
            StarBoardView();
        }
        else if(Input.GetKeyDown("7"))
        {
            SternView();
        }
    }

    public void OrbitView()
    {
        ChangeCamera("CameraOrbit");
    }

    public void BowView()
    {
        ChangeCamera("CameraBow");
    }

    public void RoofTopView()
    {
        ChangeCamera("CameraRoofTop");
    }

    public void HelmsView()
    {
        ChangeCamera("CameraHelms");
    }

    public void SternView()
    {
        ChangeCamera("CameraStern");
    }

    public void StarBoardView()
    {
        ChangeCamera("CameraSB");
    }

    public void PortSideView()
    {
        ChangeCamera("CameraPS");
    }

    void ChangeCamera(string activatedCamera)
    {
        string[] smallAlpha = {"CameraBow", "CameraBinocular", "CameraHelms", "CameraStern", "CameraSB", "CameraPS"};

        foreach(GameObject camera in lerpCamList)
        {
            LerpCam l = camera.GetComponent<LerpCam>();
            l._targetPos = vehicleCameras.transform.Find(activatedCamera);

            if(activatedCamera == "CameraStern")
            {
                l._targetLookatPos = targetCamera.transform.Find("Back"); 
            }
            else
            {
                l._targetLookatPos = targetCamera.transform.Find("Front"); 
            }

            if(smallAlpha.Contains(activatedCamera)) 
            {
                l._lerpAlpha = 0.15f;
            }
            else 
            {
                l._lerpAlpha = 0.03f;
            }
        }
    }
}
