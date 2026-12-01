using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DeleteSave : MonoBehaviour
{

    private Button deleteButton;

    public bool confirm;
    public bool deny;

    // Start is called before the first frame update
    void Start()
    {
        deleteButton = GetComponent<Button>();
        if(!confirm && !deny){
            deleteButton.onClick.AddListener(DeleteSaveConfirmation);
        }
        else if(confirm && !deny){
            deleteButton.onClick.AddListener(DeleteSaveData);
        }
        else if(!confirm && deny){
            deleteButton.onClick.AddListener(Back);
        }
    }

    void DeleteSaveConfirmation()
    {
        
    }

    void DeleteSaveData()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("MainMenu");
    }

    void Back()
    {
        
    }

}
