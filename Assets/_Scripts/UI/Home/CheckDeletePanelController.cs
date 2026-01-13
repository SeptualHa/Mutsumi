using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CheckDeletePanelController : MonoBehaviour
{
    public static CheckDeletePanelController Instance;

    public int savedIndex;
    [Header("获取组件")]
    public TMP_Text text;


    private void Awake()
    {
        Instance = this;

        gameObject.SetActive(false);
    }


    private void OnEnable()
    {
        if (!InputController.Instance) return;

        /* 输入事件*/
        AddInputEvents();
    }

    private void OnDisable()
    {
        if (!InputController.Instance) return;

        /* 输入事件*/
        RemoveInputEvents();
    }
    void AddInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(DeleteSaved);
        InputController.Instance.AddCancelAction(UICancel);
    }
    void RemoveInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(DeleteSaved, false);
        InputController.Instance.AddCancelAction(UICancel, false);
    }



    #region input事件

    void UICancel(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        gameObject.SetActive(false);
        SavedGamePanelController.Instance.ReturnFromOther();
    }
    public void DeleteSaved(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        PlayerDataManager.Instance.DeletePlayerData(savedIndex);
        gameObject.SetActive(false);
        SavedGamePanelController.Instance.ReturnFromOther();
    }

    #endregion

    public void OpenPanel(int index)
    {
        gameObject.SetActive(true);
        savedIndex = index;
        UpdateSavedName();
        Debug.Log("OpenPanel >>> index = " + index);
    }

    void UpdateSavedName()
    {
        text.text = $"要删除 存档{savedIndex + 1} 吗？";
    }


}
