using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ManageUser : MonoBehaviour
{
    public TextMeshProUGUI editorTitle;
    public UserDataManager userDataManager;
    public DeletingAlretion deletingAlretion;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddUser()
    {
        editorTitle.text = "Add User";
        OpenManagement();
    }

    public void UpdateUser()
    {
        editorTitle.text = "Update User";
        OpenManagement();
    }

    public void DeleteUser()
    {
        editorTitle.text = "Delete User";
        OpenManagement();
    }

    private void OpenManagement()
    {
        gameObject.SetActive(true);
        gameObject.transform.parent.gameObject.GetComponent<Image>().enabled = true;

        if(editorTitle.text == "Add User")
        {
            ClearInputs();
        }
    }

    void ClearInputs()
    {
        TMP_InputField name = gameObject.transform.Find("Body").Find("InputName").Find("Input").GetComponent<TMP_InputField>();
        name.text = "";
        TMP_InputField username = gameObject.transform.Find("Body").Find("InputUsername").Find("Input").GetComponent<TMP_InputField>();
        username.text = "";
    }

    public void CloseManagement()
    {
        gameObject.SetActive(false);
        gameObject.transform.parent.gameObject.GetComponent<Image>().enabled = false;
    }
}
