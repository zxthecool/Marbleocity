using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace StarterAssets
{
public class StatsUIScript1 : MonoBehaviour
{
    //public ThirdPersonController PlayerControl;
    public UIDocument UIDoc;
    //public GameObject player;
    //public ThirdPersonController playerScript;
    //private Label Coins;
    private Label Score;
    private Label Score1;
    private Label Score2;
    private Label P1Wins;
    private Label P2Wins;
    //private Label Pineapples;


    // Start is called before the first frame update
    void Start()
    {
        //playerScript = player.GetComponent <ThirdPersonController> ();
        var root = UIDoc.rootVisualElement;
        //Coins = root.Q<Label>("CoinNum");
        Score = root.Q<Label>("Score");
        Score1 = root.Q<Label>("Score1");
        Score2 = root.Q<Label>("Score2");
        P1Wins = root.Q<Label>("P1Wins");
        P2Wins = root.Q<Label>("P2Wins");

        //Pineapples = root.Q<Label>("PineappleNum");
        //PlayerControl.OnHealthChange += HealthChanged;
        //m_HealthBar = UIDoc.rootVisualElement.Q<VisualElement>("HealthBar");
    }

    void OnEnable()
    {
        //playerScript = player.GetComponent <ThirdPersonController> ();
        var root = UIDoc.rootVisualElement;
        //Coins = root.Q<Label>("CoinNum");
        Score = root.Q<Label>("Score");
        Score1 = root.Q<Label>("Score1");
        Score2 = root.Q<Label>("Score2");
        P1Wins = root.Q<Label>("P1Wins");
        P2Wins = root.Q<Label>("P2Wins");

        if(GlobalVariables.player2Score != 0){
            Score.visible = false;
            //Pineapples = root.Q<Label>("PineappleNum");
            Score1.text = GlobalVariables.player1Score.ToString();
            Score2.text = GlobalVariables.player2Score.ToString();
            if(GlobalVariables.player1Score > GlobalVariables.player2Score)
            {
                P1Wins.visible = true;
                P2Wins.visible = false;
            }
            else if(GlobalVariables.player1Score < GlobalVariables.player2Score)
            {
                P2Wins.visible = true;
                P1Wins.visible = false;
            }
        }
        else
        {
            Score1.visible = false;
            Score2.visible = false;
            P1Wins.visible = false;
            P2Wins.visible = false;
            Score.text = GlobalVariables.player1Score.ToString();
            Score.visible = true;
        }


    }

    // Update is called once per frame
    void Update()
    {
        //Coins.text = playerScript.coins.ToString();
        //Pineapples.text = playerScript.pineapples.ToString();
    }
}
}