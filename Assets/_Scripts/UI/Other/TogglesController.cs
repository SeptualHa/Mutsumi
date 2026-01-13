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
    private void OnDisable()
    {
        if (reselectOnEnable) SwitchToggleOn(0);
    }
    public void ActivateController()
    {
        /*
        if (saveNavi)
        {
            toggles[currentToggleIndex].navigation = navi;
            saveNavi = false;
        }
        StartCoroutine(IEDelaySelect(currentToggleIndex));*/

        toggles[currentToggleIndex].Select();
    }
    public void InactivateController()
    {
        /*
        navi = toggles[currentToggleIndex].navigation;
        toggles[currentToggleIndex].navigation = new Navigation();
        saveNavi = true;*/

    }
    void AutoSelect()
    {
        SwitchToggleOn(autoSelected ? 1 : 0);

        //StartCoroutine(IEDelaySelect(autoSelected ? 1 : 0));
    }
    IEnumerator IEDelaySelect(int index)
    {
        yield return null;
        SwitchToggleOn(index);
    }


    public void UINavigate(InputAction.CallbackContext obj)
    {
        //Debug.Log(" >>> UINavigate() ");

        Vector2 input = InputController.Instance.NavigateDirection;
        if (input == Vector2.zero) return;

        if (input == Vector2.up)
        {
            // 选中上一个
            SwitchToggleOn(GetLastIndex());
        }
        else if (input == Vector2.down)
        {
            // 选中下一个
            SwitchToggleOn(GetNextIndex());
        }

        int GetNextIndex()
        {
            int index = currentToggleIndex;
            for (int i = 0; i < toggles.Length; i++)
            {
                index++;
                index %= toggles.Length;
                if (toggles[index].gameObject.activeInHierarchy && toggles[index].interactable)
                {
                    return index;
                }
            }
            return -1;
        }
        int GetLastIndex()
        {
            int index = currentToggleIndex;
            for (int i = 0; i < toggles.Length; i++)
            {
                index--;
                index = (index + toggles.Length) % toggles.Length;
                if (toggles[index].gameObject.activeInHierarchy && toggles[index].interactable)
                {
                    return index;
                }
            }
            return -1;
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
        //Debug.Log(gameObject.name + " >>> SwitchToggleOn 1 : " + index);
        if (index >= toggles.Length) index = 1;

        currentToggleIndex = index;

        for (int i = 0; i < toggles.Length; i++)
        {
            toggles[i].isOn = false;
        }

        if (currentToggleIndex > -1)
        {
            toggles[currentToggleIndex].isOn = true;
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
                Debug.Log(gameObject.name + " >>> 1 UpdateCurrentIndex currentToggleIndex = " + currentToggleIndex);
                currentToggleIndex = i;
                Debug.Log(gameObject.name + " >>> 2 UpdateCurrentIndex currentToggleIndex = " + currentToggleIndex);
                return;
            }
        }

        currentToggleIndex = 0;
        Debug.Log(gameObject.name + " >>> 3 UpdateCurrentIndex currentToggleIndex = " + currentToggleIndex);
    }

    public int GetCurrentIndex()
    {
        return currentToggleIndex;
    }

}
