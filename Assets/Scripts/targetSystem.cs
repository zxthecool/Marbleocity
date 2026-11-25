using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class targetSystem : MonoBehaviour
{

    private GameObject _mainCamera;
            
            
    [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
    public GameObject cam;
    public float three;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        //ContactPoint contact = other.contacts[0];
        
    }

}
