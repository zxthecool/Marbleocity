using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static GameState;

public class skinScrollButtons : MonoBehaviour
{
    public bool isSkinButton;
    public bool isBack;
    public int skinIndex;
    public int matIndex;
    public GameObject playerPreview;
    public playerSkins playerSkinScript;

    public List<int> skins;
    public List<int> materials;
    private Button scrollButton;
    public GameState GS = new GameState();


    // Start is called before the first frame update
    void Start()
    {
        scrollButton = GetComponent<Button>();
        scrollButton.onClick.AddListener(clicked);
    }

    private void Update()
    {
        matIndex = GameState.getSkins().x;
        skinIndex = GameState.getSkins().y;
        skins = GS.getSkinList();
        materials = GS.getMatList();
    }

    void clicked()
    {
        if (isSkinButton)
        {
            if (isBack && skinIndex != 0)
            {
                skinIndex = skinIndex - 1;
            }
            else if (!isBack && skinIndex < skins.Count)
            {
                skinIndex = skinIndex + 1;
            }
            playerSkinScript.playerSkin = skinIndex;
            GS.SaveSkin(matIndex, skinIndex);
        }
        else
        {
            if (isBack && matIndex != 0)
            {
                matIndex = matIndex - 1;
            }
            else if (!isBack && matIndex < materials.Count)
            {
                matIndex = matIndex + 1;
            }
            playerSkinScript.playerMaterial = matIndex;
            GS.SaveSkin(matIndex, skinIndex);
        }
    }
}
