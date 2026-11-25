using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;


public class ResolutionCorrector : MonoBehaviour
{
    private bool fullset = true;
    private bool cursorSet = false;
    public GameObject gameUI;
    public GameObject P2UI;

    // Start is called before the first frame update
    void Start()
    {
        //Screen.SetMSAASamples(0);
    }

    // Update is called once per frame
    void Update()
    {

        if(Input.GetKeyDown(KeyCode.F11)){
            Screen.SetResolution (Screen.currentResolution.width, Screen.currentResolution.height, fullset);
            fullset = !fullset;
        }
        else if(Input.GetKeyDown(KeyCode.F12)){
            Screen.SetResolution (320, 240, fullset);
            fullset = !fullset;
        }
        else if (Input.GetKeyDown(KeyCode.F2))
        {
            if(gameUI && P2UI){
                gameUI.SetActive(!gameUI.activeSelf);
                P2UI.SetActive(!P2UI.activeSelf);
            }
        }
        // Check the number of monitors connected.
        else if (Display.displays.Length > 1)
        {
            if(Input.GetKeyDown(KeyCode.F5)){
                Display.displays[0].Activate();
                //gameUI.GetComponent<GameUIScript>().player.transform.GetChild(2).GetChild(0).targetDisplay = 1;
                Screen.SetResolution (320, 240, true);
            }
            else if(Input.GetKeyDown(KeyCode.F6)){
                Display.displays[1].Activate();
                //gameUI.GetComponent<GameUIScript>().player.transform.GetChild(2).GetChild(0).targetDisplay = 2;
                Screen.SetResolution (320, 240, true);
            }
            else if(Display.displays.Length > 2 && Input.GetKeyDown(KeyCode.F7)){
                Display.displays[2].Activate();
                //gameUI.GetComponent<GameUIScript>().player.transform.GetChild(2).GetChild(0).targetDisplay = 3;
                Screen.SetResolution (320, 240, true);
            }
        }

        //else if (Screen.currentResolution.width > 320 && Screen.currentResolution.width > 240 && !Screen.fullScreen)
        //{
        //    Screen.SetResolution (320, 240, false);
            //QualitySettings.resolutionScalingFixedDPIFactor = .5f;
        //    fullset = false;
        //}
        //else if (!Screen.fullScreen)
        //{
        //    fullset = false;
        //}

        if (SceneManager.GetActiveScene().name == "LevelOne" && !cursorSet)
        {
            Cursor.visible = false;       
            cursorSet = true;
        }
        else if (SceneManager.GetActiveScene().name == "Cutscene" || SceneManager.GetActiveScene().name == "End Cutscene")
        {
            Cursor.visible = true;  
            cursorSet = false;
        }
    }

}
