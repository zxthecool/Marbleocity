using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class soundButton : MonoBehaviour
{
    private Button SoundButton;
    public bool soundOn;
    public GameObject musicText;
    public GameObject levelMusic;
    public GameObject Menu;
    public GameObject dimScreen;
    private Button backButton;

    // Start is called before the first frame update
    void Start()
    {
        SoundButton = GetComponent<Button>();
        SoundButton.onClick.AddListener(soundToggle);
        Menu = transform.parent.GetChild(1).gameObject;
        dimScreen = transform.parent.GetChild(3).gameObject;
        backButton = Menu.transform.GetChild(0).GetComponent<Button>();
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
    }


    void soundToggle()
    {
        soundOn = !soundOn;
        musicText.SetActive(soundOn);
        levelMusic.SetActive(soundOn);
    }
}
