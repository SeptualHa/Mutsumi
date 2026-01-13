using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BranchPanelController : MonoBehaviour
{
    public static BranchPanelController Instance;

    private TogglesController tctrl;
    public TMP_Text[] texts;
    [SerializeField] private int[] nextChatIndexes;

    private void Awake()
    {
        Instance = this;
        tctrl = GetComponent<TogglesController>();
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
        ResetBranches();

        if (!InputController.Instance) return;
        /* 输入事件*/
        RemoveInputEvents();
        ChatPanelController.Instance.ReturnFromOther();
    }
    void AddInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(UISubmit);
        InputController.Instance.AddNavigateAction(tctrl.UINavigate);
    }
    void RemoveInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(UISubmit, false);
        InputController.Instance.AddNavigateAction(tctrl.UINavigate, false);
    }

    public void ReturnFromOther()
    {
        AddInputEvents();
    }


    #region input事件

    void UISubmit(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        int index = tctrl.GetCurrentIndex() - 1;
        if (index < 0 || index >= nextChatIndexes.Length)
        {
            Debug.LogWarning("BranchPanelController > UISubmit() 超出选项范围");
            return;
        }
        ChatController.Instance.GoToChat(nextChatIndexes[index]);
        UIExit();
    }

    #endregion

    void ResetBranches()
    {
        foreach (var text in texts)
        {
            text.text = "";
            text.transform.parent.gameObject.SetActive(false);
        }
    }
    public void SetBranch(int index, string show_text, int next_index)
    {
        texts[index].transform.parent.gameObject.SetActive(true);
        texts[index].text = show_text;
        nextChatIndexes[index] = next_index;
    }

    public void UIShow()
    {
        gameObject.SetActive(true);
    }
    void UIExit()
    {
        gameObject.SetActive(false);
    }

}
