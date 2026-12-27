using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransitionPoint : MonoBehaviour
{
    public enum TransitionType
    {
        SameScene,DifferentScene
    }

    [Header("Transition Info")]
    public string sceneName;
    public TransitionType transitionType;

    public TransitionDestination.DestinationTag destinationTag;

    private bool canTrans;


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)&& canTrans)
        {
            var controller = SceneControllerW.Instance;
            if (controller != null)
                controller.TransitionToDestination(this);
            else
                Debug.LogWarning("No SceneControllerW is available for this transition.", this);

        }
        
    }
    
    void OnTriggerStay(Collider other)
    {
        if(other.CompareTag("Player"))
            canTrans = true;
        
    }
    
    private void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Player"))
            canTrans = false;
        
    }
}
