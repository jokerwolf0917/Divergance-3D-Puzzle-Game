using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



public class EndlineTrigger_1 : MonoBehaviour
{
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Flower")
        {

            
            Fade_1.danchu = true;
        }
     }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Fade_1.danchu1 = true;
        }
    }

}
