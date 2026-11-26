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

    // Start is called before the first frame update
    void Start()
    {
        SoundButton = GetComponent<Button>();
        SoundButton.onClick.AddListener(soundToggle);
    }

    private void Update()
    {
    }

    void soundToggle()
    {
        soundOn = !soundOn;
        musicText.SetActive(soundOn);
        levelMusic.SetActive(soundOn);
    }
}
