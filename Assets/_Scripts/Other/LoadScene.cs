using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadScene : MonoBehaviour
{
    public int TargetSceneIndex = -1;
    public bool HasPlayer;
    public Vector3 TargetPosition;
    public int TargetFaceDirection = 0;
    public int cameraBorderIndex = 0;
    public int cameraFollowIndex = -1;
    public float waitTime = 0.2f;
    private float waitTimeCounter;
    public bool flag;

    private void OnEnable()
    {
        waitTimeCounter = 0;
        flag = false;
    }

    private void Update()
    {
        if (!flag && SharedTool.CustomTimer(ref waitTimeCounter, waitTime))
        {
            GoToScene();
            flag = true;
        }
    }


    public void GoToScene()
    {
        TransitionPanel.Instance.ShowTransition(0);

        if (TargetSceneIndex >= 0)
        {
            GameManager.Instance.SetTargetScene(TargetSceneIndex);
            if (HasPlayer)
            {
                GameManager.Instance.SetTargetPosition(TargetPosition);
                GameManager.Instance.SetTargetFaceDirection(TargetFaceDirection);
                GameManager.Instance.SetCameraBorderIndex(cameraBorderIndex);
                GameManager.Instance.SetCameraFollowIndex(cameraFollowIndex);
            }
        }

        GameManager.Instance.GoToSceneDelay();
    }
}
