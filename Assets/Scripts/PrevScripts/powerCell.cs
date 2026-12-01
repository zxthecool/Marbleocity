using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StarterAssets
{
public class powerCell : MonoBehaviour
{
    public GameObject Enemy1;
    public GameObject bossColl;
    public Camera endCamera;
    public Animator _animator;
    public GameObject endCobalt;
    public GameObject player;
    public ThirdPersonController playerScript;
    public GameObject gameUI;
    public GameObject twoPlayer;
    public bool finish = false;

    Camera m_MainCamera;


    private Material mat;
    private Vector2 offset;
    // Start is called before the first frame update
    void Start()
    {
        _animator = endCobalt.GetComponent<Animator>();
        m_MainCamera = Camera.main;
        mat = GetComponent<Renderer>().material;
        offset = new Vector2(0, 0);
        GetComponent<MeshCollider>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        //offset.y += .001f;
        //mat.SetTextureOffset("_MainTex", offset);
        if(!Enemy1.activeSelf)
        {
            bossColl.SetActive(false);
            GetComponent<MeshCollider>().enabled = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player" && !finish)
        {
            player = other.gameObject;
            playerScript = player.GetComponent <ThirdPersonController> ();
            
            
            player.GetComponent<Animator>().SetBool("cellGet", true);

            gameUI.SetActive(false);
            endCobalt.SetActive(true);
            player.transform.position = new Vector3(transform.position.x, transform.position.y - 4.0f, transform.position.z);
            player.transform.rotation = gameUI.transform.rotation;
            //player.transform.GetChild(0).gameObject.SetActive(false);
            //player.transform.GetChild(1).gameObject.SetActive(false);
            player.transform.GetChild(2).gameObject.SetActive(false);
                if (twoPlayer.activeSelf)
                {
                    if(playerScript.playerNum == 1){

                        endCamera.rect = new Rect(0.0f, 0.0f, 0.5f, 1.0f);
                        GlobalVariables.player1Score += 150;
                        //twoPlayer.transform.GetChild(0).gameObject.SetActive(false);
                    }
                    else if(playerScript.playerNum == 2){
                        endCamera.rect = new Rect(0.5f, 0.0f, 0.5f, 1.0f);
                        GlobalVariables.player2Score += 150;
                        //twoPlayer.transform.GetChild(1).gameObject.SetActive(false);
                    }
                }
                else
                {
                    GlobalVariables.player1Score += 150;
                }
            playerScript.playerScore += 150;
            playerScript.enabled = false;
            endCamera.enabled = true;
            //player.SetActive(false);
            //m_MainCamera.enabled = false;
            _animator.SetBool("cellGet", true);
            player.transform.GetChild(3).GetChild(3).gameObject.SetActive(true);
            finish = true;
        }
    }
}
}