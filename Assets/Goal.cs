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

    // Start is called before the first frame update
    void Start()
    {
        objectMesh = gameObject.GetComponent<Renderer>();
        playerScript = player.GetComponent <player> ();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player") {
            player = other.gameObject;
            playerScript = player.GetComponent<player>();

            //cylinder = player.transform.GetChild(0).gameObject;

            playerScript.goalReached = true;
            playerScript.spawnAnimHalf = false;
            playerScript.justSpawned = false;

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
                GS.SaveLevel(levelNum);
            }

            if (levelNum < 15)
            {
                SceneManager.LoadScene("Level" + (levelNum + 1).ToString());
            }
            else if(levelNum == 15)
        {
            SceneManager.LoadScene("Credits");
        }
            else
            {
                SceneManager.LoadScene("MainMenu");
            }
        }

}
