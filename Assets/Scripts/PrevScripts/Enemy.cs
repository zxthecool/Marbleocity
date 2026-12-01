using UnityEngine;
 using UnityEngine.Animations;

namespace StarterAssets
{
public class Enemy : MonoBehaviour
{
    public int enemyID;
    public GameObject playerAttack;
    public int enemyHealth;
    private bool enemyHit;
    public int damage = 1;
    public GameObject player;
    private ThirdPersonController playerScript;
    public float chargeColor = 1.0f;
    private Renderer bullets;
    

    // Start is called before the first frame update
    void Start()
    {
        playerScript = player.GetComponent <ThirdPersonController> ();
        bullets = transform.GetChild(2).GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        bullets.material.SetColor("_Color", new Color(chargeColor, 1f, 1f, 1.0f));

        Invoke("chargeDecrement", .01f);

        if (enemyHealth <= 0)
        {
            playerScript.playerScore += 100;
            player.GetComponents<AudioSource>()[1].Play();
            GetComponent<AimConstraint>().constraintActive = false;
            playerScript.enemyClose = false;
            playerScript._input.target = false;
            player.GetComponent<Animator>().SetBool("targetEnemy", false);
            transform.parent.gameObject.SetActive(false);
        }
    }

    void chargeDecrement()
        {
            if(chargeColor > 0.0f){
                chargeColor -= .004f;
                if(chargeColor < 0.0f)
                {
                    chargeColor = 0.0f;
                }        
            }
        }


    /*
    void OnCollisionEnter(Collision other)
    {
        //if(other.CompareTag("Player") && playerHit == false){
            Debug.Log("hit3");
            playerScript.playerHealth -= 1;
            playerHit = true;
            Invoke("colRefresh", 2);
        //}
    }*/

    void colRefresh()
    {
        playerScript.playerHit = false; 
    }


    
    /*private void OnCollisionEnter(Collision other)
    {
        
        if(other.collider.tag == "Player" && playerScript.playerHit == false){
            Debug.Log("hit3");
            playerScript.playerHealth -= 1;
            playerScript.playerHit = true;
            //other.gameObject.transform.GetChild(1).GetComponent<Renderer>().material.SetColor("_Color", new Color(0f, 1f, 0.3193738f, 1.0f));
            Invoke("colRefresh", 1);
        }
    }*/
    
    /*private void OnCollisionStay(Collision other)
    {
        if(other.collider.tag == "Attack" && !enemyHit){
            enemyHealth -= 1;
            enemyHit = true;
        }
    }*/

/*
    private void OnCollisionExit(Collision other)
    {
        enemyHit = false;
    }*/
    
    private void OnTriggerEnter(Collider other)
    {
        /*
        if(other.tag == "Player" && playerScript.playerHit == false){
            Debug.Log("hit3");
            playerScript.playerHealth -= 1;
            playerScript.playerHit = true;
            Invoke("colRefresh", 1);
        }*/
        if(other.tag == "Attack" && !enemyHit){
            player = other.gameObject.transform.parent.parent.gameObject;
            playerScript = player.GetComponent <ThirdPersonController> ();

            GetComponent<AimConstraint>().SetSource(0,  
                new ConstraintSource
                {
                    sourceTransform = other.gameObject.transform,
                    weight = 1f
                });

            GetComponent<AudioSource>().Play();
            enemyHealth -= 1;
            enemyHit = true;
            Invoke("attackRefresh", 0.5f);
        }
    }

    private void attackRefresh()
    {
        enemyHit = false;
    }

/*
    private void OnTriggerExit(Collider other)
    {
        enemyHit = false;
    }
*/

}
}