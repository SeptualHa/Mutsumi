using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PnlSetting : MonoBehaviour
{
    public static PnlSetting Instance;
    private TogglesController togglesController;


    private void Awake()
    {
        Instance = this;
        togglesController = GetComponent<TogglesController>();
    }

    private void OnEnable()
    {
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
        InputController.Instance.AddSubmitAction(togglesController.OnSubmit);
        InputController.Instance.AddCancelAction(UICancel);
        InputController.Instance.AddNavigateAction(togglesController.UINavigate);
    }
    void RemoveInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(togglesController.OnSubmit, false);
        InputController.Instance.AddCancelAction(UICancel, false);
        InputController.Instance.AddNavigateAction(togglesController.UINavigate, false);
    }

    public void ReturnFromOther()
    {
        AddInputEvents();
        togglesController.ActivateController();
    }


    #region input事件

    void UICancel(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        UIMenuController.Instance.UIExit();
    }


    #endregion


    public void BackToHomePage()
    {
        GameManager.Instance.BackToHomePage();
    }

    public void QuitGame()
    {
        GameManager.Instance.QuitGame();
    }

}
