using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class UserManager
{
    public string username;
    public string name;
    public string role;
    public int simulationScore;
    public int instructorScore;

    public UserManager()
    {}

    public UserManager(string username, string name, string role)
    {
        this.username = username;
        this.name = name;
        this.role = role;
    }
}

[System.Serializable]
public class UserList : IEnumerable<UserManager>
{
    public List<UserManager> users = new List<UserManager>();
    
    public UserList(UserManager user)
    {
        users.Add(user);
    }
    public UserList()
    {}

    public UserManager this[int index]
    {
        get => users[index];
    }

    public IEnumerator<UserManager> GetEnumerator()
    {
        return users.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
} 

public class UserDataManager : MonoBehaviour
{
    JSONSaveManager jSONSaveManager = new JSONSaveManager();
    private UserList userList = new UserList();
    [SerializeField] private GameObject userTable;
    [SerializeField] private GameObject userManagement;
    [SerializeField] private GameObject userPrefab;

    private GameObject tableBody;

    public UserManager? selectedUser;

    // Start is called before the first frame update
    void Start()
    {
        selectedUser = null;
        jSONSaveManager.filePath = Application.persistentDataPath + "/userdata.json";
        string json = jSONSaveManager.LoadData();
        userList = JsonUtility.FromJson<UserList>(json);

        tableBody = FindChild(userTable, "Body");

        foreach(var (user, index) in userList.users.Select((user, index) => (user, index)))
        {
            BuildUserTable(user, index);
        }
    }

    void BuildUserTable(UserManager user, int index)
    {
        GameObject newUserPrefab = Instantiate(userPrefab);

        Button button = newUserPrefab.GetComponent<Button>();
        ColorBlock cb = button.colors;
        if(index % 2 == 0) cb.normalColor = new Color(0, 0, 0, 0); 
        button.colors = cb;

        button.onClick.AddListener(() => OnUserClicked(index));
 
        TextMeshProUGUI pName = FindChild(newUserPrefab, "Name").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI pUserName = FindChild(newUserPrefab, "Username").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI pRole = FindChild(newUserPrefab, "Role").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI pSimulationScore = FindChild(newUserPrefab, "SimulationScore").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI pInstructionScore = FindChild(newUserPrefab, "InstructorScore").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI pAvgscore = FindChild(newUserPrefab, "AvgScore").GetComponent<TextMeshProUGUI>();

        pName.text = user.name;
        pUserName.text = user.username;
        pRole.text = user.role;
        pSimulationScore.text = user.simulationScore.ToString();
        pInstructionScore.text = user.instructorScore.ToString();
        pAvgscore.text = ((user.simulationScore + user.instructorScore) / 2).ToString();

        newUserPrefab.transform.SetParent(tableBody.transform, true);
    }

    private void OnUserClicked(int index)
    {
        selectedUser = userList.users[index];
    }

    private GameObject FindChild(GameObject parent, string child)
    {
        return parent.gameObject.transform.Find(child).gameObject;
    }

    public void UpdateUser(string username, string newName, string newRole, int simulationScore, int instructorScore)
    {
        // Find the user in the list and update their details
        foreach (var user in userList.users)
        {
            if (user.username == username)
            {
                user.name = newName;
                user.role = newRole;
                user.simulationScore = simulationScore;
                user.instructorScore = instructorScore;
                Debug.Log($"User {username} updated.");
                jSONSaveManager.SaveData(userList);
                return;
            }
        }

        Debug.LogWarning($"User {username} not found. No changes made.");
    }

    public void AddUser(string username, string newName, string newRole)
    {
        userList.users.Add(new UserManager(username, newName, newRole));
        jSONSaveManager.SaveData(userList);
        Debug.Log($"User {username} added.");
    }
}
