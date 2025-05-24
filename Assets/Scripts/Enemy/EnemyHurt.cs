using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class EnemyHurt : Hurt
{
    public override void SetInvulnerableFalse()
    {
        StopCoroutine("InvulnerableCountDown");
        gameObject.layer = 15;
    }
}
