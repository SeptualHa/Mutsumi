using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIMenuController : MonoBehaviour
{
    public static UIMenuController Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void Start()
    {
        InitiateToggleOn();
        gameObject.SetActive(false);
    }
    void SaveData()
    {
        PlayerDataManager.Instance.Save();
    }

    public int testTglIndex;
    public int currentToggleIndex {
        get
        {
            testTglIndex = PlayerDataManager.Instance.ActivePlayerData.CurrentMenuToggleIndex;
            return PlayerDataManager.Instance.ActivePlayerData.CurrentMenuToggleIndex;
        }
        set
        {
            testTglIndex = PlayerDataManager.Instance.ActivePlayerData.CurrentMenuToggleIndex;
            PlayerDataManager.Instance.ActivePlayerData.CurrentMenuToggleIndex = value;
            SaveData();
        }
    }
    public List<Toggle> toggles = new List<Toggle>();


    private void OnEnable()
    {
        /* 暂停 */
        Time.timeScale = 0;

        if (!InputController.Instance) return;

        /* 禁用角色输入 */
        InputController.Instance.SwitchUIInput();

        /* 输入事件*/
        AddInputEvents();
    }

    private void OnDisable()
    {
        /* 取消暂停 */
        Time.timeScale = 1.0f;
        // UIItemController.Instance.UpdateItems();

        if (!InputController.Instance) return;

        /* 启用角色输入 */
        InputController.Instance.SwitchCharInput();

        /* 输入事件*/
        RemoveInputEvents();
    }
    void AddInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddEscapeAction(UIExit);
        InputController.Instance.AddLR1Action(LastToggle, NextToggle);
        InputController.Instance.AddCancelAction(UICancel);
    }
    void RemoveInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddEscapeAction(UIExit, false);
        InputController.Instance.AddLR1Action(LastToggle, NextToggle, false);
        InputController.Instance.AddCancelAction(UICancel, false);
    }

    public void ReturnFromOther()
    {
        AddInputEvents();
    }


    #region input事件

    void UIExit(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        UIExit();
    }
    void LastToggle(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        SwitchToggleOn(currentToggleIndex == 0 ? toggles.Count - 1 : currentToggleIndex - 1);
    }
    void NextToggle(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        SwitchToggleOn(currentToggleIndex == toggles.Count - 1 ? 0 : currentToggleIndex + 1);
    }
    void UICancel(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        UIExit();
    }

    #endregion


    public void UIShow()
    {
        gameObject.SetActive(true);
    }
    public void UIExit()
    {
        gameObject.SetActive(false);
    }

    void InitiateToggleOn()
    {
        /*foreach (var toggle in toggles)
        {
            toggle.isOn = true;
            toggle.isOn = false;
        }*/
        toggles[currentToggleIndex].isOn = true;
    }

    void SwitchToggleOn(int index)
    {
        /*foreach (var toggle in toggles)
        {
            toggle.isOn = false;
        }*/
        currentToggleIndex = index;
        toggles[currentToggleIndex].isOn = true;
    }

    public void UpdateCurrentIndex(bool isOn)
    {
        if (!isOn) return;

        for (int i = 0; i < toggles.Count; i++)
        {
            if (toggles[i].isOn == true)
            {
                currentToggleIndex = i;
                break;
            }
        }
    }
}
