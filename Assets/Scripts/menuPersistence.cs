using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class menuPersistence : MonoBehaviour
{
    private static menuPersistence _instance;

    public static menuPersistence instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = GameObject.FindObjectOfType<menuPersistence>();

                //Tell unity not to destroy this object when loading a new scene!
                DontDestroyOnLoad(_instance.gameObject);
            }

            return _instance;
        }
    }

    void Awake()
    {

        if (_instance == null)
        {
            //If I am the first instance, make me the Singleton
            _instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            //If a Singleton already exists and you find
            //another reference in scene, destroy it!
            if (this != _instance)
                Destroy(this.gameObject);
        }

        
    }

    private void Update()
    {
        if (!SceneManager.GetActiveScene().name.Contains("Level"))
        {
            _instance.gameObject.SetActive(false);
            this.gameObject.SetActive(false);
            Destroy(_instance.gameObject);
            Destroy(this.gameObject);
        }
    }

}
