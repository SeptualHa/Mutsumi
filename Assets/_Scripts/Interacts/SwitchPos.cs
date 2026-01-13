using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchPos : Interactable
{
    public Vector3 targetPos;
    public int targetFaceDirection = 0;
    public int cameraBorderIndex = 0;
    public int cameraFollowIndex = -1;

    [SerializeField] private float delay;
    private float counter;


    public override void OnInteractEnter()
    {
        base.OnInteractEnter();
        PlayerController.Instance.SetVelocityZero();
        // 播放人物动画？

        GameManager.Instance.SetTargetPosition(targetPos);
        GameManager.Instance.SetTargetFaceDirection(targetFaceDirection);
        GameManager.Instance.SetCameraBorderIndex(cameraBorderIndex);
        GameManager.Instance.SetCameraFollowIndex(cameraFollowIndex);

        TransitionPanel.Instance.ShowTransition(0);

        counter = 0;
    }

    public override void OnInteractExit()
    {
        base.OnInteractExit();
    }

    public override bool OnInteractFixedUpdate()
    {
        if (SharedTool.CustomTimer(ref counter, delay))
        {
            // 移动玩家位置
            //PlayerController.Instance.transform.position = targetPos;

            //ui 
            TransitionPanel.Instance.ExitTransition();

            // player & camera
            ThisScene.Instance.ResetPlayerAndCamera();
            //PlayerController.Instance.MoveNormal();  // 后面单独做玩家移动/动画
            PlayerController.Instance.SwitchState(e_PlayerStateType.Default);
            return true;
        }

        return false;
    }

}
