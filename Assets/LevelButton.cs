using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using static GameState;

public class LevelButton : MonoBehaviour
{
    private Button levelButton;
    public int levelNum;

    // Start is called before the first frame update
    void Start()
    {
        levelButton = GetComponent<Button>();
        levelButton.onClick.AddListener(goToLevel);
        int currentLevel = GameState.getLevel();
        if (currentLevel >= levelNum) {
            levelButton.interactable = true;
        }
        else
        {
            levelButton.interactable = false;
        }
    }

    void goToLevel()
    {
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            transform.parent.parent.GetChild(6).gameObject.GetComponent<AudioSource>().Play();
        }
        SceneManager.LoadScene(gameObject.name);
    }
}
