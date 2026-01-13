using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateSwitch : MonoBehaviour
{
    public int objID;
    public int currentState = -1;
    protected float state_count;

    public virtual void SwitchState(int index)
    {
        if(index < 0 || index >= state_count)
        {
            Debug.LogWarning($"{gameObject.name} 试图进入状态{index}，超出可用状态范围");
            return;
        }
        if (index == currentState)
        {
            Debug.LogWarning($"{gameObject.name} 重复进入状态{index}");
            return;
        }

        currentState = index;
        Debug.LogWarning($"{gameObject.name} 进入状态{index}");
    }
}
