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
        currentToggleIndex = 0;
    }
    void SaveData()
    {
        GameManager.Instance.TrySaveData();
    }

    public int testTglIndex;
    public int currentToggleIndex;
    /*{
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
       }*/
    public List<Toggle> toggles = new List<Toggle>();

    [Header("屏蔽部分UI")]
    public GameObject EquipToggle;
    public GameObject[] MagicUi;


    private void OnEnable()
    {
        /* 暂停 */
        Time.timeScale = 0;

        if (!InputController.Instance) return;

        /* 禁用角色输入 */
        InputController.Instance.SwitchUIInput();

        /* 输入事件*/
        AddInputEvents();

        /* 检查屏蔽部分UI */
        CheckShowEquip();
        CheckShowMagic();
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
        int cur = currentToggleIndex;
        DoLastToggle();

        void DoLastToggle()
        {
            int target = cur == 0 ? toggles.Count - 1 : cur - 1;
            if (toggles[target].gameObject.activeInHierarchy)
            {
                SwitchToggleOn(target);
            }
            else
            {
                cur = target;
                DoLastToggle();
            }
        }
    }
    void NextToggle(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        int cur = currentToggleIndex;
        DoNextToggle();

        void DoNextToggle()
        {
            int target = cur == toggles.Count - 1 ? 0 : cur + 1;
            if (toggles[target].gameObject.activeInHierarchy)
            {
                SwitchToggleOn(target);
            }
            else
            {
                cur = target;
                DoNextToggle();
            }
        }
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


    void CheckShowEquip()
    {
        EquipToggle.SetActive(PlayerDataManager.Instance.ActivePlayerData.UnlockEquip);
    }

    void CheckShowMagic()
    {
        bool show = PlayerDataManager.Instance.ActivePlayerData.UnlockMagic;
        foreach(var obj in MagicUi)
        {
            obj.SetActive(show);
        }
    }

}
