using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



public class EndlineTrigger_4 : MonoBehaviour
{
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Flower")
        {

            
            Fade_4.danchu = true;
        }
        
        if (other.tag == "pangxie")
        {
            Fade_41.danchu = true;
            

            
           
        }
     }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Fade_4.danchu1 = true;
        }
    }
    
    

}
