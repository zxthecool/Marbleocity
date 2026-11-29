using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerSkins : MonoBehaviour
{
    public int playerSkin;
    public int playerMaterial;

    //public List<int> skins;
    //public List<int> materials;
    //public GameState GS = new GameState();
    private Animator animator;


    // Start is called before the first frame update
    void Start()
    {
        playerMaterial = GameState.getSkins().x;
        playerSkin = GameState.getSkins().y;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetInteger("skin", playerSkin);
        animator.SetInteger("material", playerMaterial);
    }
}
