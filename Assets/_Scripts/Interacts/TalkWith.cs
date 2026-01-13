using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public enum e_PlayerMoveType
{
    None, Walk, BlackTransition
}

public class TalkWith : Interactable
{
    public int chat;

    [Space]
    [Header("面朝方向")]
    public bool needPlayerFace = true;

    [Space]
    [Header("移动到特定点位")]
    [SerializeField] private bool playerMoveFinished = true;
    public bool needPlayerMove = true;
    public e_PlayerMoveType playerMoveType = e_PlayerMoveType.Walk;
    public Transform playerPoint;
    [Tooltip("只对BlackTransition有效")]
    public float delayTime = 0.3f;



    public TalkWith()
    {
        type = e_InteractableType.Talk;
        NextState = e_PlayerStateType.Interact;
        //OnAnimationRaiseEvent.AddListener(GetItem);
    }
    public override void DoOnInteract()
    {
        base.DoOnInteract();
    }

    public override void OnInteractEnter()
    {
        base.OnInteractEnter();
        PlayerController.Instance.SetVelocityZero();

        if (!needPlayerMove || PlayerController.Instance.PlayerCloseTo(playerPoint.position, 0.1f))
        {
            /* 已经在互动点，或者不需要移动 */
            StartChat();
        }
        else
        {
            playerMoveFinished = false;
            CheckPlayerMoveType();
        }
    }

    public override void OnInteractExit()
    {
        base.OnInteractExit();
    }

    public override bool OnInteractFixedUpdate()
    {
        if (!playerMoveFinished)
        {
            if (playerMoveType == e_PlayerMoveType.Walk)
            {
                Walk();
            }
        }
        else if (!ChatController.Instance.isPlaying)
        {
            /* 已经移动至互动点，且互动结束 */
            PlayerController.Instance.SwitchState(e_PlayerStateType.Default);
            return true;
        }

        return false;
    }

    void StartChat()
    {
        playerMoveFinished = true;
        if (needPlayerFace) PlayerController.Instance.FaceTo(transform.position);
        //PlayerController.Instance.PlayIdleAnimation();
        ChatController.Instance.StartChat(chat);
    }

    void CheckPlayerMoveType()
    {
        switch (playerMoveType)
        {
            case e_PlayerMoveType.None:
                {
                    /* 直接设置玩家位置 */
                    PlayerController.Instance.transform.position = playerPoint.position;
                    StartChat();
                    break;
                }
            case e_PlayerMoveType.Walk:
                {
                    /* 角色开始前往讲话位置、播放角色动画 */
                    PlayerController.Instance.FaceTo(playerPoint.position);
                    PlayerController.Instance.PlayMoveAnimation();
                    break;
                }
            case e_PlayerMoveType.BlackTransition:
                {
                    TransitionPanel.Instance.ShowTransition(0);
                    StartCoroutine(IEDelaySetPlayerPos());
                    break;
                }
            default: break;
        }
    }

    void Walk()
    {
        /* 玩家移动到互动点 */
        if (PlayerController.Instance.MoveTo(playerPoint.position))
        {
            /* 到达互动点 */
            StartChat();
        }
    }

    IEnumerator IEDelaySetPlayerPos()
    {
        yield return new WaitForSeconds(delayTime);
        /* 直接设置玩家位置 */
        PlayerController.Instance.transform.position = playerPoint.position;
        TransitionPanel.Instance.ExitTransition();
        StartChat();
    }


}
