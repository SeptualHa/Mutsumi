using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchPos : Interactable
{
    public Vector3 targetPos;
    public Collider2D targetCameraBorder;
    public Transform targetCameraFollow;

    [SerializeField] private float delay;
    private float counter;


    public override void OnInteractEnter()
    {
        base.OnInteractEnter();
        PlayerController.Instance.SetVelocityZero();
        // 播放人物动画？

        TransitionPanel.Instance.ShowTransition(0);

        counter = 0;
    }

    public override void OnInteractExit()
    {
        base.OnInteractExit();
        TriggerCanInteract(true);
    }

    public override bool OnInteractFixedUpdate()
    {
        if (SharedTool.CustomTimer(ref counter, delay))
        {
            // 移动玩家位置
            PlayerController.Instance.transform.position = targetPos;
            //PlayerController.Instance.MoveNormal();  // 后面单独做玩家移动/动画

            //ui 
            TransitionPanel.Instance.ExitTransition();
            // camera 
            CameraController.Instance.SwitchBorder(targetCameraBorder, 0);
            CameraFollowController.Instance.SetCameraFollow(targetCameraFollow, true);

            PlayerController.Instance.SwitchState(e_PlayerStateType.Default);
            return true;
        }

        return false;
    }

}
