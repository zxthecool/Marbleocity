using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static GameState;

public class Goal : MonoBehaviour
{
    public GameObject player;
    public player playerScript;
    //public Rotator rotator;
    private Renderer objectMesh;
    public int levelNum;
    private Vector3 cylinderSize;
    private Vector3 cylinderSmall;
    public bool goalReached = false;
    private bool animHalf = false;
    public GameObject cylinder;
    private float interpolationTime;

    // Start is called before the first frame update
    void Start()
    {
        objectMesh = gameObject.GetComponent<Renderer>();
        playerScript = player.GetComponent <player> ();
        cylinderSize = new Vector3(1.028741f, 38.17842f, 1.028741f);
        cylinderSmall = new Vector3(0.002017994f, 0.07489137f, 0.002017994f);
        interpolationTime = 1.0f * Time.deltaTime;
    }

    private void Update()
    {
        if (goalReached)
        {
            //cylinder.transform.Rotate(0.0f, 0.0f, 0.0f, Space.World);
            if (!animHalf)
            {
                cylinder.transform.localScale = Vector3.Lerp(cylinder.transform.localScale, cylinderSize, interpolationTime);
                if (cylinder.transform.localScale.x >= 1.02f)
                {
                    player.GetComponent<MeshRenderer>().enabled = false;
                    animHalf = true;
                }
            }
            else if (animHalf)
            {
                cylinder.transform.localScale = Vector3.Lerp(cylinder.transform.localScale, cylinderSmall, interpolationTime);
            }
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player") {
            player = other.gameObject;
            playerScript = player.GetComponent<player>();

            cylinder = player.transform.GetChild(0).gameObject;

            goalReached = true;

            playerScript.startPos = transform.position;
            //rotator.speed = 200;
            objectMesh.material.SetColor("_Color", new Color(0f, 1f, 0.3193738f, 1.0f));
            objectMesh.material.SetColor("_SpecColor", new Color(1f, 0f, 0.9233589f, 1.0f));
            objectMesh.material.SetColor("_Emission", new Color(0.4180788f, 0f, 1f, 1.0f));
            //GetComponent<AudioSource>().Play();
            playerScript.playerScore += 100;

            Invoke("endLevel", 2);
        }
    }

        private void endLevel()
        {
            int currentScene = SceneManager.GetActiveScene().buildIndex;

            GameState GS = new GameState();
            int currentLevel = GameState.getLevel();

            if (currentLevel == levelNum)
            {
                GS.SaveGame(levelNum);
            }

            if (levelNum < 15)
            {
                SceneManager.LoadScene("Level" + (levelNum + 1).ToString());
            }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        }

}
