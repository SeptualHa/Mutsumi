using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomePanelController : MonoBehaviour
{
    public static HomePanelController Instance;

    private TogglesController togglesController;

    private void Awake()
    {
        Instance = this;
        togglesController = GetComponent<TogglesController>();
    }


    private void OnEnable()
    {
        if (!InputController.Instance) return;

        /* 禁用角色输入 */
        InputController.Instance.SwitchUIInput();

        /* 输入事件*/
        AddInputEvents();
    }

    private void OnDisable()
    {
        if (!InputController.Instance) return;

        /* 启用角色输入 */
        InputController.Instance.SwitchCharInput();

        /* 输入事件*/
        RemoveInputEvents();
    }
    void AddInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(togglesController.OnSubmit);
        InputController.Instance.AddNavigateAction(togglesController.UINavigate);
    }
    void RemoveInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(togglesController.OnSubmit, false);
        InputController.Instance.AddNavigateAction(togglesController.UINavigate, false);
    }

    public void ReturnFromOther()
    {
        AddInputEvents();
        togglesController.ActivateController();
    }


    #region input事件

    /* 输入事件 */


    #endregion


    public void OpenSavedGamePanel()
    {
        RemoveInputEvents();
        togglesController.InactivateController();
        /* 打开游戏存档窗口 */
        SavedGamePanelController.Instance.UIOpen();

    }

    public void QuitGame()
    {
        GameManager.Instance.QuitGame();
    }

}
