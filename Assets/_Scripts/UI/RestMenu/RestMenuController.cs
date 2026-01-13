using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RestMenuController : MonoBehaviour
{
    public static RestMenuController Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        animator = GetComponent<Animator>();
        togglesController = GetComponent<TogglesController>();

        gameObject.SetActive(false);
    }

    private Animator animator;
    private TogglesController togglesController;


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
        //SetTimeScale(1f);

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
        InputController.Instance.AddCancelAction(UICancel);
        InputController.Instance.AddSubmitAction(togglesController.OnSubmit);
        InputController.Instance.AddNavigateAction(togglesController.UINavigate);
    }
    void RemoveInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddEscapeAction(UIExit, false);
        InputController.Instance.AddCancelAction(UICancel, false);
        InputController.Instance.AddSubmitAction(togglesController.OnSubmit, false);
        InputController.Instance.AddNavigateAction(togglesController.UINavigate, false);
    }

    public void ReturnFromOther()
    {
        AddInputEvents();
    }


    #region input事件

    void UIExit(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        NormalExit();
    }
    void UICancel(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        NormalExit();
    }


    #endregion



    public void UIShow()
    {
        gameObject.SetActive(true);
    }
    public void NormalExit()
    {
        Debug.Log("RestMenuController > NormalExit()");
        SetTimeScale(1f);
        PlayerExitRest();
        animator.Play("exit");
    }
    public void SetSelfFalse()
    {
        gameObject.SetActive(false);
    }
    void PlayerExitRest()
    {
        PlayerController.Instance.PlayExitRestAnimation();
    }

    public void Rest()
    {
        Debug.Log("RestMenuController > Rest()");

        /* 重置玩家状态 */
        PlayerController.Instance.ResetOnRest();

        /* 手动重置敌人状态 */
        //

        /* 设置玩家最近休息点 */
        GameManager.Instance.SaveRestPoint(PlayerController.Instance.transform.position);

        /* 存储数据 */
        GameManager.Instance.TrySaveData(true);
    }
    public void OpenTeleportPanel()
    {
        Debug.Log("RestMenuController > OpenTeleportPanel()");
    }


    /* show 播放完毕，以及exit开始时调用 */
    void SetTimeScale(float value)
    {
        Time.timeScale = value;
    }
}
