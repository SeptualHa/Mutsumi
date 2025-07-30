using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHurt : Hurt
{
    public PlayerHurt()
    {
        hurtType = 4;
    }
    public override void SetInvulnerableFalse()
    {
        StopCoroutine("InvulnerableCountDown");
        gameObject.layer = 13;
    }
}
