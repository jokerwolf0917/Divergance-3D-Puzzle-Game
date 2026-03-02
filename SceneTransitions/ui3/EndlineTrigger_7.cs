using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.SceneManagement;



public class EndlineTrigger_7 : MonoBehaviour
{
    void Start()
    {

    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            Fade_7.danchu1 = true;
        }


        
        
    }
    
    
    
    public void JumpTo()
    {
        

            
        Fade_7.danchu = true;
        
     }
    
    

}
