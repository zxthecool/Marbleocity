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
    public bool locked;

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

        if(locked && currentLevel >= levelNum)
        {
            gameObject.SetActive(true);
        }
        else if (locked)
        {
            gameObject.SetActive(false);
        }
    }

    void goToLevel()
    {
        if (SceneManager.GetActiveScene().name == "MainMenu" && gameObject.name != "Credits")
        {
            transform.parent.parent.GetChild(6).gameObject.GetComponent<AudioSource>().Play();
        }
        Time.timeScale = 1;
        SceneManager.LoadScene(gameObject.name);
    }
}
