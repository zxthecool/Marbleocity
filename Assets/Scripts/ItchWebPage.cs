using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItchWebPage : MonoBehaviour
{
    private Button zxButton;

    // Start is called before the first frame update
    void Start()
    {
        zxButton = GetComponent<Button>();
        zxButton.onClick.AddListener(webPage);
    }

    void webPage()
    {
        Application.OpenURL("https://zxthecool.itch.io/");
    }
}
