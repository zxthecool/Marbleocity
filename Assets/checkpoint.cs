using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace StarterAssets
{
public class checkpoint : MonoBehaviour
{
    public GameObject player;
    public player playerScript;
    //public Rotator rotator;
    private Renderer objectMesh;
    private bool scoreGiven = false;

    // Start is called before the first frame update
    void Start()
    {
        objectMesh = gameObject.GetComponent<Renderer>();
        playerScript = player.GetComponent <player> ();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player"){
            player = other.gameObject;
            playerScript = player.GetComponent <player> ();

            playerScript.startPos = transform.position;
            //rotator.speed = 200;
            objectMesh.material.SetColor("_Color", new Color(0f, 1f, 0.3193738f, 1.0f));
            objectMesh.material.SetColor("_SpecColor", new Color(1f, 0f, 0.9233589f, 1.0f));
            objectMesh.material.SetColor("_Emission", new Color(0.4180788f, 0f, 1f, 1.0f));
            GetComponent<AudioSource>().Play();

            if (!scoreGiven)
            {
                playerScript.playerScore += 50;
                scoreGiven = true;
            }
        }
    }
}
}