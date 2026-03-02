using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



public class EndlineTrigger_3 : MonoBehaviour
{
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Flower")
        {

            
            Fade_3.danchu = true;
        }
     }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Fade_3.danchu1 = true;
        }
    }

}
