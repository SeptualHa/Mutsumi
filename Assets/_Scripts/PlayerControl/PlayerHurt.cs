using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHurt : Hurt
{
    public PlayerHurt()
    {
        hurtType = 4;
    }
    protected override void SetHurtTimeScale()
    {
        //GameManager.Instance.SetHurtTimeScale();
    }
}
