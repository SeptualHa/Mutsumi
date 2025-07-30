using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TogglesController : MonoBehaviour
{
    public bool autoSelected;
    public bool reselectOnEnable;
    [SerializeField] private int currentToggleIndex;
    [SerializeField] private Toggle[] toggles;
    [SerializeField] private UnityEvent[] submitEvents;

    void Start()
    {
        if (!reselectOnEnable) AutoSelect();

    }

    private void OnEnable()
    {
        if (reselectOnEnable) AutoSelect();
    }
    void AutoSelect()
    {
        SwitchToggleOn(autoSelected ? 1 : 0);
    }

    public void UINavigate(InputAction.CallbackContext obj)
    {
        if (currentToggleIndex > 0) return;

        Vector2 input = InputController.Instance.NavigateDirection;
        if (input == Vector2.zero) return;

        if (input == Vector2.up)
        {
            /* 选中最后一个 */
            SwitchToggleOn(1); // 疑似按下 Navigate 会触发两次
        }
        else if (input == Vector2.down)
        {
            /* 选中第一个 */
            SwitchToggleOn(toggles.Length - 1);
        }
    }
    public void OnSubmit(InputAction.CallbackContext obj)
    {
        if (currentToggleIndex > 0)
        {
            submitEvents[currentToggleIndex - 1].Invoke();
            toggles[currentToggleIndex].Select();
        }
    }



    void SwitchToggleOn(int index)
    {
        if (index >= toggles.Length) index = 1;

        currentToggleIndex = index;
        
        for (int i = 0; i < toggles.Length; i++)
        {
            toggles[i].isOn = false;
        }

        if (currentToggleIndex > -1)
        {
            //toggles[currentToggleIndex].isOn = true;
            toggles[currentToggleIndex].Select();
        }
    }

    /* OnValueChanged 事件 */
    public void UpdateCurrentIndex(bool isOn)
    {
        if (!isOn) return;

        for (int i = 0; i < toggles.Length; i++)
        {
            if (toggles[i].isOn)
            {
                currentToggleIndex = i;
                return;
            }
        }

        currentToggleIndex = 0;
    }


}
