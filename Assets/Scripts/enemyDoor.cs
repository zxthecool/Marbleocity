using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyDoor : MonoBehaviour
{
    public GameObject Enemy1;
    public GameObject Enemy2;
    public GameObject Enemy3;
    private Material mat;
    private Vector2 offset;
    // Start is called before the first frame update
    void Start()
    {
        mat = GetComponent<Renderer>().material;
        offset = new Vector2(0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        offset.y += .001f;
        mat.SetTextureOffset("_MainTex", offset);
        if(!Enemy1.activeSelf && !Enemy2.activeSelf && !Enemy3.activeSelf)
        {
            gameObject.SetActive(false);
        }
    }
}
