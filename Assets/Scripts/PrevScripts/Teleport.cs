using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    private GameObject player;
    public GameObject tele2;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void OnTriggerEnter(Collider other)
        {
            if(other.tag == "Player"){
                player = other.gameObject;

                if (tele2)
                {
                    player.transform.position = tele2.transform.position;
                }
            }
        }
}
