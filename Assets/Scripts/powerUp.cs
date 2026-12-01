using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class powerUp : MonoBehaviour
{
    public int powerUpID;
    private GameObject player;
    private player playerScript;
    public Material matChange;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            player = other.gameObject;
            playerScript = player.GetComponent<player>();

            if (matChange != null)
            {
                //player.GetComponent<MeshRenderer>().material = matChange;
            }
            player.transform.GetChild(1).gameObject.SetActive(true);

            playerScript.powerUp = powerUpID;


            death();
        }
    }

    void death()
    {
        GetComponent<AudioSource>().Play();
        GetComponent<powerUp>().enabled = false;
        GetComponent<SphereCollider>().enabled = false;
        GetComponent<MeshRenderer>().enabled = false;
        Invoke("death2", 7);
    }

    void death2()
    {
        GetComponent<MeshRenderer>().enabled = true;
        GetComponent<SphereCollider>().enabled = true;
        GetComponent<powerUp>().enabled = true;
    }

}
