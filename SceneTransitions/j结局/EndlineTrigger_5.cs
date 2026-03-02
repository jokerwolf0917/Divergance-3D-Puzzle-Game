using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;



public class EndlineTrigger_5 : MonoBehaviour
{
    
    
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Fade_5.danchu1 = true;
        }
    }

}
