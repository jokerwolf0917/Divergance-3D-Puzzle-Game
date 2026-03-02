using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveTrigger : MonoBehaviour
{
    [Header("物体")]
    
    public GameObject wuti;
    
    

    private void OnTriggerEnter(Collider other)
    {
        
        
        wuti.SetActive(true);
            
        
    }

}
