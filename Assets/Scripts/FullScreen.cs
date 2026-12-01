using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FullScreen : MonoBehaviour
{
    public bool fullset = false;
    //private bool cursorSet = false;

    private Button FSButton;

    // Start is called before the first frame update
    void Start()
    {
        //Screen.SetMSAASamples(0);
        FSButton = GetComponent<Button>();
        FSButton.onClick.AddListener(toggleFS);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F11))
        {
            toggleFS();
        }
    }

    void toggleFS()
    {
        Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, fullset);
        fullset = !fullset;
    }
}
