using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player2 : MonoBehaviour
{
    public GameObject player1;
    public GameObject player2;
    private Camera camera1;
    private Camera camera2;
    public GameObject gameUI;
    private Vector3 p1pos;

    // Start is called before the first frame update
    void Start()
    {
        camera1 = player1.transform.GetChild(2).GetChild(0).gameObject.GetComponent<Camera>();
        camera2 = player2.transform.GetChild(2).GetChild(0).gameObject.GetComponent<Camera>();
    }

    void OnEnable()
    {
        camera1 = player1.transform.GetChild(2).GetChild(0).gameObject.GetComponent<Camera>();
        camera2 = player2.transform.GetChild(2).GetChild(0).gameObject.GetComponent<Camera>();
        p1pos = new Vector3(player1.transform.position.x, player1.transform.position.y + 3, player1.transform.position.z);
        player2.transform.position = p1pos;
        player2.SetActive(true);
        camera1.rect = new Rect(0.0f, 0.0f, 0.5f, 1.0f);
        camera2.rect = new Rect(0.5f, 0.0f, 0.5f, 1.0f);
        camera1.fieldOfView = 85.0f;
        camera2.fieldOfView = 85.0f;
    }

    void OnDisable()
    {
        if(camera1){
            camera1.rect = new Rect(0.0f, 0.0f, 1.0f, 1.0f);
            camera1.fieldOfView = 60.0f;
        }
        if(player2){
            player2.SetActive(false);
        }
        //gameUI.GetComponent<UIDocument>().enabled = true;
    }

}
