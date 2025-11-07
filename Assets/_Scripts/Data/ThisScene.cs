using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThisScene : MonoBehaviour
{
    public int ThisSceneIndex;
    public bool Show;


    private void Start()
    {
        GameManager.Instance.SceneIndex = ThisSceneIndex;

        /* ui */
        if (Show) TransitionPanel.Instance.ExitTransition();

        if (PlayerController.Instance != null)
        {
            /* player */
            PlayerController.Instance.transform.position = GameManager.Instance.TargetPosition;
            PlayerController.Instance.SetVelocityZero();
            PlayerController.Instance.ForcedResetState();
            /* camera */
            CameraController.Instance.GetNewBorder();
            CameraFollowController.Instance.ResetCameraFollow(true);
            //CameraController.Instance.SetCameraPos(GameManager.Instance.TargetPosition);
        }

    }

}
