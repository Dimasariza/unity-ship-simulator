using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimulationMenu : MonoBehaviour
{
    public GameObject environtment;
    public GameObject vessel;
    public GameObject conditions;
    public GameObject user;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnvirontmentMenu()
    {
        environtment.SetActive(true);
        gameObject.SetActive(false);
    }

    public void VesselMenu()
    {
        vessel.SetActive(true);
        gameObject.SetActive(false);
    }

    public void ConditionsMenu()
    {

    }

    public void UserMenu()
    {

    }


}
