using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 挂在触发器下
/// 隐藏/显示物体
/// </summary>
public class TriggerHOrSObj : HideOrShowObject
{
    [Header("控制触发类型")]
    [Tooltip("anyState：进入/离开触发器都可以触发\ntriggerEnter：进入触发器时触发\ntriggerExit：离开触发器时触发")]
    [SerializeField] private TriggerType triggerType = TriggerType.anyState;

    private void OnTriggerEnter(Collider other)
    {
        if (triggerType == TriggerType.triggerEnter || triggerType == TriggerType.anyState)
        {
            //Hide();
            Show();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (triggerType == TriggerType.triggerExit || triggerType == TriggerType.anyState)
        {
            Hide();
            //Show();
        }
    }
}

/// <summary>
/// 触发器触发条件类型
/// </summary>
public enum TriggerType
{
    anyState,
    triggerEnter,
    triggerExit
}

