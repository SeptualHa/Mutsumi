using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class EnemyHit : Hit
{
    public UnityEvent ParriedEvent;

    public EnemyHit()
    {
        canHitCompanion = true;
        canHitEnemy = false;
        canHitEnvir = true;
    }
    public override void SetIsParriedTrue()
    {
        base.SetIsParriedTrue();

        ParriedEvent?.Invoke();
    }

}
