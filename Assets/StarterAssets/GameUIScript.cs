using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace StarterAssets
{
public class GameUIScript : MonoBehaviour
{
    public ThirdPersonController PlayerControl;
    public UIDocument UIDoc;
    private VisualElement HealthBar6;
    private VisualElement HealthBar5;
    private VisualElement HealthBar4;
    private VisualElement HealthBar3;
    private VisualElement HealthBar2;
    private VisualElement HealthBar1;
    private VisualElement HealthBar0;
    public GameObject player;
    public ThirdPersonController playerScript;
    private Label Coins;
    private Label Score;
    private Label Pineapples;


    // Start is called before the first frame update
    void Start()
    {
        playerScript = player.GetComponent <ThirdPersonController> ();
        var root = UIDoc.rootVisualElement;
        HealthBar6 = root.Q<VisualElement>("HealthBar6");
        HealthBar5 = root.Q<VisualElement>("HealthBar5");
        HealthBar4 = root.Q<VisualElement>("HealthBar4");
        HealthBar3 = root.Q<VisualElement>("HealthBar3");
        HealthBar2 = root.Q<VisualElement>("HealthBar2");
        HealthBar1 = root.Q<VisualElement>("HealthBar1");
        HealthBar0 = root.Q<VisualElement>("HealthBar0");
        Coins = root.Q<Label>("CoinNum");
        Score = root.Q<Label>("Score");
        Pineapples = root.Q<Label>("PineappleNum");
        //PlayerControl.OnHealthChange += HealthChanged;
        //m_HealthBar = UIDoc.rootVisualElement.Q<VisualElement>("HealthBar");
    }

    void OnEnable()
    {
        playerScript = player.GetComponent <ThirdPersonController> ();
        var root = UIDoc.rootVisualElement;
        HealthBar6 = root.Q<VisualElement>("HealthBar6");
        HealthBar5 = root.Q<VisualElement>("HealthBar5");
        HealthBar4 = root.Q<VisualElement>("HealthBar4");
        HealthBar3 = root.Q<VisualElement>("HealthBar3");
        HealthBar2 = root.Q<VisualElement>("HealthBar2");
        HealthBar1 = root.Q<VisualElement>("HealthBar1");
        HealthBar0 = root.Q<VisualElement>("HealthBar0");
        Coins = root.Q<Label>("CoinNum");
        Score = root.Q<Label>("Score");
        Pineapples = root.Q<Label>("PineappleNum");
    }

    // Update is called once per frame
    void Update()
    {
        Score.text = playerScript.playerScore.ToString();
        Coins.text = playerScript.coins.ToString();
        Pineapples.text = playerScript.pineapples.ToString();
        switch(PlayerControl.playerHealth) 
        {
        case 6:
            HealthBar6.visible = true;
            HealthBar5.visible = false;
            HealthBar4.visible = false;
            HealthBar3.visible = false;
            HealthBar2.visible = false;
            HealthBar1.visible = false;
            HealthBar0.visible = false;
            break;
        case 5:
            HealthBar6.visible = false;
            HealthBar5.visible = true;
            HealthBar4.visible = false;
            HealthBar3.visible = false;
            HealthBar2.visible = false;
            HealthBar1.visible = false;
            HealthBar0.visible = false;
            break;
        case 4:
            HealthBar6.visible = false;
            HealthBar5.visible = false;
            HealthBar4.visible = true;
            HealthBar3.visible = false;
            HealthBar2.visible = false;
            HealthBar1.visible = false;
            HealthBar0.visible = false;
            break;
        case 3:
            HealthBar6.visible = false;
            HealthBar5.visible = false;
            HealthBar4.visible = false;
            HealthBar3.visible = true;
            HealthBar2.visible = false;
            HealthBar1.visible = false;
            HealthBar0.visible = false;
            break;
        case 2:
            HealthBar6.visible = false;
            HealthBar5.visible = false;
            HealthBar4.visible = false;
            HealthBar3.visible = false;
            HealthBar2.visible = true;
            HealthBar1.visible = false;
            HealthBar0.visible = false;
            break;
        case 1:
            HealthBar6.visible = false;
            HealthBar5.visible = false;
            HealthBar4.visible = false;
            HealthBar3.visible = false;
            HealthBar2.visible = false;
            HealthBar1.visible = true;
            HealthBar0.visible = false;
            break;
        default:
            HealthBar6.visible = false;
            HealthBar5.visible = false;
            HealthBar4.visible = false;
            HealthBar3.visible = false;
            HealthBar2.visible = false;
            HealthBar1.visible = false;
            HealthBar0.visible = true;
            break;
        }
    }

}
}