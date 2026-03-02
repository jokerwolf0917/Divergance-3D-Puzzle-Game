using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 隐藏/显示物体
/// </summary>
public class HideOrShowObject : MonoBehaviour
{
    [Header("要隐藏的物体")]
    [SerializeField] private GameObject[] hideObjects;
    [Header("要显示的物体")]
    [SerializeField] private GameObject[] showObjects;

    /// <summary>
    /// 隐藏物体
    /// </summary>
    protected void Hide()
    {
        foreach (GameObject hObject in hideObjects)
        {
            foreach (Renderer renderer in hObject.GetComponentsInChildren<Renderer>())
            {
                renderer.enabled = false;
            }
        }
    }

    /// <summary>
    /// 显示物体
    /// </summary>
    protected void Show()
    {
        foreach (GameObject sObject in showObjects)
        {
            foreach (Renderer renderer in sObject.GetComponentsInChildren<Renderer>())
            {
                renderer.enabled = true;
            }
        }
    }
}

