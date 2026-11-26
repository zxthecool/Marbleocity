using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncePad : MonoBehaviour
{
    public GameObject player;
    public player playerScript;
    public Rigidbody playerRB;
    public float bounceForce;

    //public Rotator rotator;
    private Renderer objectMesh;

    // Start is called before the first frame update
    void Start()
    {
        objectMesh = gameObject.GetComponent<Renderer>();
        playerScript = player.GetComponent <player> ();
        playerRB = gameObject.GetComponent<Rigidbody>();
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
            playerRB = player.GetComponent<Rigidbody>();

            float velocX = playerRB.velocity.x;
            float velocZ = playerRB.velocity.z;
            playerRB.velocity = (new Vector3(velocX, bounceForce, velocZ));
            //playerRB.AddForce(new Vector3(0,bounceForce,0));
            //rotator.speed = 200;
            //objectMesh.material.SetColor("_Color", new Color(0f, 1f, 0.3193738f, 1.0f));
            //objectMesh.material.SetColor("_SpecColor", new Color(1f, 0f, 0.9233589f, 1.0f));
            objectMesh.material.SetColor("_EmissionColor", new Color(0f, 1f, 0.3193738f, 1.0f));
            //GetComponent<AudioSource>().Play();
            Invoke("colorReset", .5f);
        }
    }

    private void colorReset()
    {
        objectMesh.material.SetColor("_EmissionColor", new Color(1f, 1f, 1.0f, 1.0f));
    }
}
