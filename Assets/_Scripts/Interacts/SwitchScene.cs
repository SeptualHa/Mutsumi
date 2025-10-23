using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchScene : Interactable
{
    public int targetSceneIndex;
    public Vector3 targetPos;

    public float delayExitTime = 0.3f;
    public float counter;
    private bool loaded;

    private void Awake()
    {
       // DontDestroyOnLoad(gameObject);
    }

    public override void OnInteractEnter()
    {
        base.OnInteractEnter();
        //PlayerController.Instance.SetVelocityZero();
        // 播放人物动画？

        TransitionPanel.Instance.ShowTransition(0);
        GameManager.Instance.GoToSceneDelay(targetSceneIndex, 0.5f);

        counter = 0;
        loaded = false;
    }

    public override void OnInteractExit()
    {
        base.OnInteractExit();

        //Destroy(gameObject);
    }

    public override bool OnInteractFixedUpdate()
    {
        if (GameManager.Instance.loaded)
        {
            /* 移动玩家位置 */
            PlayerController.Instance.transform.position = targetPos;
            PlayerController.Instance.MoveNormal();
            /* ui */
            TransitionPanel.Instance.ExitTransition();
            /* camera */
            CameraController.Instance.GetNewBorder();

            loaded = true;
        }

        if (loaded) counter += Time.fixedDeltaTime;
        if (counter >= delayExitTime)
        {
            PlayerController.Instance.ForcedResetState();
            return true;
        }
        return false;
    }
}
