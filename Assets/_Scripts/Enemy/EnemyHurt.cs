using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class EnemyHurt : Hurt
{
    public EnemyHurt()
    {
        hurtType = 2;
    }
    public override void SetInvulnerableFalse()
    {
        StopCoroutine("InvulnerableCountDown");
        gameObject.layer = 13;
    }
}
