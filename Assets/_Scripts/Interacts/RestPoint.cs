using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

public class RestPoint : Interactable
{
    public RestPoint()
    {
        type = e_InteractableType.Rest;
        NextState = e_PlayerStateType.Interact;
        OnAnimationRaiseEvent.AddListener(Rest);
    }

    void Rest()
    {
        /* 打开休息面板 */
        Debug.Log("RestPoint > Rest() >>> Open Rest Panel");
        RestMenuController.Instance.UIShow();
    }



    public override void OnInteractEnter()
    {
        base.OnInteractEnter();
        PlayerController.Instance.SetVelocityZero();
        PlayerController.Instance.PlayEnterRestAnimation();  // 播放人物动画

        /* 物品动画 */
    }

    public override void OnInteractExit()
    {
        base.OnInteractExit();
    }

    public override bool OnInteractFixedUpdate()
    {
        /* 起身动画播放完毕 */
        if (PlayerController.Instance.IsAnimationEnd("exitRest"))
        {
            PlayerController.Instance.SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }

}
