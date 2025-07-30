using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zipline : Interactable
{
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private bool faceRight;

    public Zipline()
    {
        NextState = e_PlayerStateType.Interact;
    }

    private void Awake()
    {
        faceRight = startPoint.position.x < endPoint.position.x ? true : false;
    }

    public override void DoOnInteract()
    {
        PlayerController.Instance.SetCurrentInteracting(this);
        PlayerController.Instance.SetCurrentZipline(this);
    }

    public int GetDirection()
    {
        return faceRight ? 1 : -1;
    }
    public Vector2 GetStartPos()
    {
        return startPoint.position;
    }
    public Vector2 GetEndPos()
    {
        return endPoint.position;
    }

    public bool OnZiplineEnd(float playerX)
    {
        if (faceRight)
        {
            return playerX >= endPoint.position.x;
        }
        else
        {
            return playerX <= endPoint.position.x;
        }
    }

    public override void OnInteractEnter()
    {
        base.OnInteractEnter();
        PlayerController.Instance.SetGravity(0);
        PlayerController.Instance.SetPlayerLayerIgnore();
        PlayerController.Instance.SetVelocityZero();
        PlayerController.Instance.CheckMoveToZiplineFaceDirection();
        PlayerController.Instance.PlayGetOnZiplineAnimation();
    }

    public override void OnInteractExit()
    {
        base.OnInteractExit();
    }

    public override bool OnInteractFixedUpdate()
    {
        PlayerController.Instance.MoveToZipline();
        if (PlayerController.Instance.IsAnimationEnd())
        {
            PlayerController.Instance.SwitchState(e_PlayerStateType.Zipline);
            return true;
        }
        return false;
    }
}
