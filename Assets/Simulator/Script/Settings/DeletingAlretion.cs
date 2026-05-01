using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeletingAlretion : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenPopUp()
    {
        gameObject.SetActive(true);
        gameObject.transform.parent.gameObject.GetComponent<Image>().enabled = true;
    }

    public void ClosePopUp()
    {
        gameObject.SetActive(false);
        gameObject.transform.parent.gameObject.GetComponent<Image>().enabled = false;
    }

    public void ConfirmDeletion()
    {
        ClosePopUp();
    }
}
