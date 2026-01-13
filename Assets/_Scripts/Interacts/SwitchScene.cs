using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchScene : Interactable
{
    public int targetSceneIndex;
    public Vector3 targetPos;
    public int targetFaceDirection = 0;
    public int cameraBorderIndex = 0;
    public int cameraFollowIndex = -1;

    //public float delayExitTime = 0.3f;
    //public float counter;
    //private bool loaded;

    private void Awake()
    {
        // DontDestroyOnLoad(gameObject);
    }

    public override void OnInteractEnter()
    {
        base.OnInteractEnter();
        PlayerController.Instance.SetVelocityZero();
        // 播放人物动画？

        TransitionPanel.Instance.ShowTransition(0);
        GameManager.Instance.SetTargetScene(targetSceneIndex);
        GameManager.Instance.SetTargetPosition(targetPos);
        GameManager.Instance.SetTargetFaceDirection(targetFaceDirection);
        GameManager.Instance.SetCameraBorderIndex(cameraBorderIndex);
        GameManager.Instance.SetCameraFollowIndex(cameraFollowIndex);
        GameManager.Instance.GoToSceneDelay();

        //counter = 0;
        //loaded = false;
    }

    public override void OnInteractExit()
    {
        base.OnInteractExit();

        //Destroy(gameObject);
    }

    public override bool OnInteractFixedUpdate()
    {
        /*
        if (GameManager.Instance.loaded)
        {
            Debug.LogWarning("loaded");
            // 移动玩家位置
            //PlayerController.Instance.transform.position = targetPos;
           // PlayerController.Instance.MoveNormal();  // 后面单独做玩家移动/动画
            //ui 
            //TransitionPanel.Instance.ExitTransition();
            // camera 
            //CameraController.Instance.GetNewBorder();

            loaded = true;
        }

        if (loaded) counter += Time.fixedDeltaTime;
        if (counter >= delayExitTime)
        {
            PlayerController.Instance.ForcedResetState();
            return true;
        }

        if (GameManager.Instance.loaded)
        {
            return true;
        }
        */
        return false;
    }
}
