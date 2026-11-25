using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelButton : MonoBehaviour
{
    private Button levelButton;

    // Start is called before the first frame update
    void Start()
    {
        levelButton = GetComponent<Button>();
        levelButton.onClick.AddListener(goToLevel);
    }

    void goToLevel()
    {
        SceneManager.LoadScene(gameObject.name);
    }
}
