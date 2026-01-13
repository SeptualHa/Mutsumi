using BehaviorDesigner.Runtime.Tasks.Unity.Math;
using cfg;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class ThisScene : MonoBehaviour
{
    public static ThisScene Instance;

    public int ThisSceneIndex;
    public bool Show;
    public bool initiated;

    [Space]
    public Light2D GlobalLight;
    private float originIntensity;
    [SerializeField] private float resetLightT = 0.1f;
    public Collider2D[] CameraBorders;
    public Transform[] CameraFollows;
    public UnityEvent[] SceneEvents;

    private void Awake()
    {
        Instance = this;

        ThisSceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (GlobalLight != null) originIntensity = GlobalLight.intensity;
    }
    void SaveData()
    {
        GameManager.Instance.TrySaveData(true);
    }

    private void Start()
    {
        GameManager.Instance.SceneIndex = ThisSceneIndex;
        if (NPCManager.Instance) NPCManager.Instance.CheckSceneNPCs();

        /* ui */
        if (Show)
        {
            TransitionPanel.Instance.ExitTransition();

            if (PlayerController.Instance != null)
            {
                /* 屏蔽死亡等UI */
                UpperPanelController.Instance.ExitAllPanels();

                ResetPlayerAndCamera();

                PlayerController.Instance.ForcedResetStateFromInteract();

                //SaveData();
            }
        }
    }

    public void ResetPlayerAndCamera()
    {
        Debug.Log(">>>>>> ResetPlayerAndCamera");
        /* player */
        PlayerController.Instance.transform.position = GameManager.Instance.TargetPosition;
        PlayerController.Instance.SetFaceDirection(GameManager.Instance.TargetFaceDirection);
        PlayerController.Instance.SetVelocityZero();
        initiated = true;

        /* camera */
        if (CameraBorders == null)
        {
            //SaveData();
            return;
        }
        int border = GameManager.Instance.CameraBorderIndex;
        int follow = GameManager.Instance.CameraFollowIndex;

        if (border < CameraBorders.Length) CameraController.Instance.SwitchBorder(CameraBorders[border], 0);

        if (CameraFollows == null || follow == -1 || follow >= CameraFollows.Length)
        {
            CameraFollowController.Instance.ResetCameraFollow(true);
        }
        else CameraFollowController.Instance.SetCameraFollow(CameraFollows[follow], true);

        SaveData();
    }

    /* 用于非传送时的相机切换 */
    public void SetCameraBorder(int i)
    {
        if(i < CameraBorders.Length && GameManager.Instance.CameraBorderIndex != i)
        {
            GameManager.Instance.SetCameraBorderIndex(i);
            CameraController.Instance.SwitchBorder(CameraBorders[i]);
        }
    }
    /* 用于非传送时的相机切换 */
    public void SetCameraFollow(int i)
    {
        if (i < CameraFollows.Length && GameManager.Instance.CameraFollowIndex != i)
        {
            GameManager.Instance.SetCameraFollowIndex(i);
            if (CameraFollows == null || i == -1 || i >= CameraFollows.Length)
            {
                CameraFollowController.Instance.ResetCameraFollow(false);
            }
            else CameraFollowController.Instance.SetCameraFollow(CameraFollows[i], false);
        }
    }



    public void SetLight(float intensity = 0)
    {
        if (GlobalLight != null)
        {
            StopCoroutine(IEResetLight());
            GlobalLight.intensity = intensity;
        }
    }
    public void ResetLight()
    {
        if (GlobalLight != null) StartCoroutine(IEResetLight());
    }
    IEnumerator IEResetLight()
    {
        while (GlobalLight.intensity != originIntensity)
        {
            GlobalLight.intensity += resetLightT;
            if (GlobalLight.intensity > originIntensity) GlobalLight.intensity = originIntensity;
            yield return null;
        }
    }

    public void RaiseEvent(int index)
    {
        SceneEvents[index].Invoke();
    }
}
