using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

public class Check : Interactable
{
    [SerializeField] private bool isSide;

    public Check()
    {
        NextState = EPlayerStateType.Interact;
        //OnAnimationRaiseEvent.AddListener(GetItem);
    }

    public override void DoOnInteract()
    {
        base.DoOnInteract();

        PlayerController.Instance.SetCurrentInteracting(this);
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
        TriggerCanInteract(true);
    }

    public override bool OnInteractFixedUpdate()
    {
        if (PlayerController.Instance.IsCheckAnimationEnd(isSide))
        {
            PlayerController.Instance.SwitchState(EPlayerStateType.Default);
            return true;
        }
        return false;
    }
}
