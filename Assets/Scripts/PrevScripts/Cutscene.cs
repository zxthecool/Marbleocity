using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StarterAssets
{
    public class Cutscene : MonoBehaviour
    {
        public Button startButton;
        public StarterAssetsInputs _input;

        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            if(_input.move.y > .1)
            {
                startButton.Select();
            }
        }
    }
}