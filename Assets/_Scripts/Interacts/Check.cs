using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

public class Check : Interactable
{
    [SerializeField] private bool isSide;

    public Check()
    {
        type = e_InteractableType.Check;
        NextState = e_PlayerStateType.Interact;
        //OnAnimationRaiseEvent.AddListener(GetItem);
    }




    public override void OnInteractEnter()
    {
        base.OnInteractEnter();
        PlayerController.Instance.SetVelocityZero();
        PlayerController.Instance.PlayCheckAnimation(isSide);  // 播放人物动画

        /* 物品动画 */
    }

    public override void OnInteractExit()
    {
        base.OnInteractExit();
    }

    public override bool OnInteractFixedUpdate()
    {
        if (PlayerController.Instance.IsCheckAnimationEnd(isSide))
        {
            PlayerController.Instance.SwitchState(e_PlayerStateType.Default);
            return true;
        }
        return false;
    }
}
