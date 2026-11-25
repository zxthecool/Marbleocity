using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StarterAssets
{
public class Spikes : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject player;
    public ThirdPersonController playerScript;
    //private bool playerHit = false;
    //private bool switchbool;
    //private bool afterHit = true;
    // Start is called before the first frame update
    void Start()
    {
        //switchbool = true;
        playerScript = player.GetComponent <ThirdPersonController> ();
    }

    // Update is called once per frame
    void Update()
    {
        /*
            if (playerScript.playerHit == true)
            {
                Invoke("flash", .5f);
            }
            else if(afterHit == false)
            {
                player.transform.GetChild(1).GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1.0f));
                afterHit = true;
            }
        */
    }
    
    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player"){
            //2p
            //player = other.gameObject.transform.parent.gameObject;
            player = other.gameObject;
            playerScript = player.GetComponent <ThirdPersonController> ();
            if(playerScript.playerHit == false){
                //Debug.Log("hit2");
                player.GetComponents<AudioSource>()[7].PlayOneShot(player.GetComponents<AudioSource>()[7].clip, 4.0f);
                playerScript.playerHealth -= 2;
                playerScript.playerHit = true;
                //afterHit = false;
                //other.transform.GetChild(1).GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1.0f));
                //Invoke("colRefresh", 2); 
            }
        }
    }

      void OnTriggerStay(Collider other)
    {
        if(other.tag == "Player"){
            //2p
            player = other.gameObject;
            playerScript = player.GetComponent <ThirdPersonController> ();
            if(playerScript.playerHit == false){
                //Debug.Log("hit2");
                player.GetComponents<AudioSource>()[7].PlayOneShot(player.GetComponents<AudioSource>()[7].clip, 4.0f);
                playerScript.playerHealth -= 2;
                playerScript.playerHit = true;
                //afterHit = false;
                //other.transform.GetChild(1).GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1.0f));
                //Invoke("colRefresh", 2);
            }
        }
    }

/*
    void colRefresh()
        {
           playerScript.playerHit = false; 
           player.transform.GetChild(1).GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1.0f));
        }

    void flash()
        {
            switchbool = !switchbool;
            player.transform.GetChild(1).GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, System.Convert.ToSingle(switchbool)));
        }
    
    private void OnDisable()
    {
        playerScript.playerHit = false; 
        if(player){
            player.transform.GetChild(1).GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1.0f));
        }
    }
*/
}
}