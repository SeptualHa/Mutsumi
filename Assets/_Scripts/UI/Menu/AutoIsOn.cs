using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AutoIsOn : MonoBehaviour,ISelectHandler
{
    public  void OnSelect(BaseEventData eventData)
    {
        //Debug.Log($"{gameObject.name} : AutoIsOn > OnSelect()");
        GetComponent<Toggle>().isOn = true;
    }
}
