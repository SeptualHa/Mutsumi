using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class Ladder : Interactable
{
    //[SerializeField] private Transform ladder;
    [SerializeField] private Transform topPoint;
    [SerializeField] private Transform bottomPoint;
    [SerializeField] private float top;
    [SerializeField] private float bottom;
    [SerializeField] private float centerX;
    public float CenterX
    {
        get { return centerX; }
    }
    public float Top
    {
        get { return top; }
    }
    public float Bottom
    {
        get { return bottom; }
    }

    public Ladder()
    {
        PressCanInteract = true;
        NextState = e_PlayerStateType.Interact;
    }

    private void Awake()
    {
        top = topPoint.position.y;
        bottom = bottomPoint.position.y;
        centerX = transform.position.x;
    }

    public override void DoOnInteract()
    {
        PlayerController.Instance.SetCurrentInteracting(this);
        PlayerController.Instance.SetCurrentLadder(this);
    }

    public bool OnLadderTop(float playerY)
    {
        return playerY >= top;
    }
    public bool OnLadderBottom(float playerY)
    {
        return playerY <= bottom;
    }

    public override void OnInteractEnter()
    {
        base.OnInteractEnter();
        PlayerController.Instance.GetLadderPosition();
        PlayerController.Instance.CheckMoveToLadderFaceDirection();
        PlayerController.Instance.SetGravity(0);
        PlayerController.Instance.SetPlayerLayerIgnore();
        PlayerController.Instance.SetVelocityZero();
        PlayerController.Instance.CheckMoveToLadderAnimation();
    }

    public override void OnInteractExit()
    {
        base .OnInteractExit();
    }

    public override bool OnInteractFixedUpdate()
    {
        PlayerController.Instance.MoveToLadder();
        if (PlayerController.Instance.IsAnimationEnd())
        {
            PlayerController.Instance.SwitchState(e_PlayerStateType.Ladder);
            return true;
        }
        return false;
    }
}
