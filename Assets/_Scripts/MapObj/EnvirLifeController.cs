using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnvirLifeController : LifeController
{
    [Header("根据次数减少 hp")]
    [SerializeField] protected int maxTimes;
    [SerializeField] protected int curTimes;
    public UnityEvent OnDie;

    public override void ResetLifeState()
    {
        curTimes = 0;
    }
    public override void GetHurt(Hit hit)
    {
        Debug.Log(hit.gameObject.name);
        curTimes++;
        if(curTimes == maxTimes)
        {
            Die();
        }
    }

    protected override void Die()
    {
        base.Die();
        OnDie?.Invoke();
    }
}
