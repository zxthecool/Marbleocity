using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncePad : MonoBehaviour
{
    public GameObject player;
    public player playerScript;
    public Rigidbody playerRB;
    public float bounceForce;
    public bool cooldown;
    private AudioSource sound;

    //public Rotator rotator;
    private Renderer objectMesh;

    // Start is called before the first frame update
    void Start()
    {
        objectMesh = gameObject.GetComponent<Renderer>();
        //playerScript = player.GetComponent <player> ();
        //playerRB = gameObject.GetComponent<Rigidbody>();
        sound = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player" && !cooldown || other.tag == "Enemy" && !cooldown){
            player = other.gameObject;
            playerScript = player.GetComponent <player> ();
            playerRB = player.GetComponent<Rigidbody>();
            sound.Play();


            //Vector3 bounceVector = transform.TransformDirection(-transform.right) * bounceForce;
            //Debug.Log(bounceVector);
            float velocX = playerRB.velocity.x;
            float velocY = playerRB.velocity.y;
            float velocZ = playerRB.velocity.z;
            //playerRB.velocity = new Vector3(velocX, velocY, velocZ) + bounceVector;
            playerRB.velocity = new Vector3(velocX, bounceForce, velocZ);
            //playerRB.AddForce(new Vector3(0,bounceForce,0));
            //rotator.speed = 200;
            //objectMesh.material.SetColor("_Color", new Color(0f, 1f, 0.3193738f, 1.0f));
            //objectMesh.material.SetColor("_SpecColor", new Color(1f, 0f, 0.9233589f, 1.0f));
            objectMesh.material.SetColor("_EmissionColor", new Color(0f, 1f, 0.3193738f, 1.0f));
            //GetComponent<AudioSource>().Play();
            cooldown = true;
            Invoke("colorReset", .2f);
        }
    }

    private void colorReset()
    {
        cooldown = false;
        objectMesh.material.SetColor("_EmissionColor", new Color(1f, 1f, 1.0f, 1.0f));
    }
}
