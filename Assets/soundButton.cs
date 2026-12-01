using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class soundButton : MonoBehaviour
{
    private Button SoundButton;
    public bool soundOn = true;
    public GameObject musicText;
    public GameObject levelMusic;
    public GameObject Menu;
    public GameObject dimScreen;
    private Button backButton;
    public int currentLevel;
    private GameObject levelText;
    private List<AudioSource> soundList = new List<AudioSource>();

    // Start is called before the first frame update
    void Start()
    {
        SoundButton = GetComponent<Button>();
        SoundButton.onClick.AddListener(soundToggle);
        Menu = transform.parent.GetChild(1).gameObject;
        dimScreen = transform.parent.GetChild(3).gameObject;
        backButton = Menu.transform.GetChild(0).GetComponent<Button>();
        levelText = transform.GetChild(3).gameObject;
        levelMusic.GetComponents<AudioSource>(soundList);

        levelTextUpdate();
    }

    private void Awake()
    {
        levelTextUpdate();
    }

    private void levelTextUpdate()
    {
        if (!(SceneManager.GetActiveScene().name == "MainMenu") && !(SceneManager.GetActiveScene().name == "Credits")) { 
            levelText = transform.GetChild(3).gameObject;
            currentLevel = Int32.Parse(SceneManager.GetActiveScene().name.Substring(5));
            //Debug.Log(currentLevel);
            levelText.GetComponent<TextMeshProUGUI>().text = currentLevel.ToString();
        }
    }

    private void Update()
    {
        if (Input.GetButtonDown("Start"))
        {
            Menu.SetActive(!Menu.activeSelf);
            dimScreen.SetActive(!dimScreen.activeSelf);
            Time.timeScale = 0;

            backButton.Select();
            /*
            Navigation navBack = backButton.navigation;
            navBack.selectOnLeft = backButton;
            backButton.navigation = navBack;
            //= GetComponent(UnityEngine.UI.Selectable).navigation;
            */
        }
        if (Menu.activeSelf == false)
        {
            dimScreen.SetActive(false);
            Time.timeScale = 1;
        }

        if (Input.GetButtonDown("Mute"))
        {
            soundToggle();
        }

        if (currentLevel <= 4)
        {
            soundList[0].enabled = true;
            soundList[1].enabled = false;
            soundList[2].enabled = false;
            soundList[3].enabled = false;
            soundList[4].enabled = false;
        }
        else if (currentLevel <= 8)
        {
            soundList[0].enabled = false;
            soundList[1].enabled = true;
            soundList[2].enabled = false;
            soundList[3].enabled = false;
            soundList[4].enabled = false;
        }
        else if (currentLevel <= 11)
        {
            soundList[0].enabled = false;
            soundList[1].enabled = false;
            soundList[2].enabled = true;
            soundList[3].enabled = false;
            soundList[4].enabled = false;
        }
        else if (currentLevel <= 14)
        {
            soundList[0].enabled = false;
            soundList[1].enabled = false;
            soundList[2].enabled = false;
            soundList[3].enabled = true;
            soundList[4].enabled = false;
        }
        else if (currentLevel <= 15)
        {
            soundList[0].enabled = false;
            soundList[1].enabled = false;
            soundList[2].enabled = false;
            soundList[3].enabled = false;
            soundList[4].enabled = true;
        }

        levelTextUpdate();
    }


    void soundToggle()
    {
        soundOn = !soundOn;
        musicText.SetActive(!soundOn);
        levelMusic.SetActive(soundOn);
    }
}
