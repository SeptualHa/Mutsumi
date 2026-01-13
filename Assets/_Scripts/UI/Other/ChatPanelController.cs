using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class ChatPanelController : MonoBehaviour
{
    public static ChatPanelController Instance;

    [Header("组件")]
    public TMP_Text txt_content;
    public TMP_Text txt_talker;
    public Image img_talker;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        ResetPanel();

        if (!InputController.Instance) return;
        /* 禁用角色输入 */
        InputController.Instance.SwitchUIInput();
        /* 输入事件*/
        AddInputEvents();
    }

    private void OnDisable()
    {
        /* 输入事件*/
        RemoveInputEvents();
    }
    void AddInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(UISubmit);
        //InputController.Instance.AddCancelAction(UICancel);
    }
    void RemoveInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(UISubmit, false);
        //InputController.Instance.AddCancelAction(UICancel, false);
    }

    public void ReturnFromOther()
    {
        /* 输入事件*/
        AddInputEvents();
    }

    #region input事件

    void UISubmit(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnSubmit();
    }
    void UICancel(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        UIExit();

        /* 退出对话 */
    }

    public void OnSubmit()
    {
        ChatController.Instance.DoNext();
    }
    public void UIShow()
    {
        gameObject.SetActive(true);
    }
    public void UIExit()
    {
        gameObject.SetActive(false);
    }

    #endregion


    /* 刷新内容、头像、名字 */
    public void ResetPanel()
    {
        if(ChatController.Instance == null)
        {
            Debug.LogWarning("ChatController.Instance == null");
            return;
        }
        txt_content.text = "";
        txt_talker.text = ChatController.Instance.GetTalkerName();
        img_talker.sprite = Resources.Load<Sprite>("Art/Talker/" + ChatController.Instance.GetTalkerImage());
    }

    public void AddChar(char a)
    {
        txt_content.text += a;
    }

    public void OpenBranchPanel()
    {
        RemoveInputEvents();
        BranchPanelController.Instance.UIShow();
    }




}
