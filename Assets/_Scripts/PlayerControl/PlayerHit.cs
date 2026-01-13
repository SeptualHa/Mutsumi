using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.UI;

public class PlayerHit : Hit
{
    [Header("ªÒ»°Dust")]
    [SerializeField] float getDustOnHit = 0.1f;
    [Header("ø®»‚")]
    [SerializeField] protected float timeScaleDuration = 0.1f;

    public PlayerHit()
    {
        canHitCompanion = false;
        canHitEnemy = true;
        canHitEnvir = true;
    }

    private void Awake()
    {
        OnHit.AddListener(GetDust);
    }

    public override void SetIsParriedTrue()
    {
        base.SetIsParriedTrue();
        // PlayerController.Instance.SetIsParriedTrue();
    }

    public void SetGetDustOnHit(float value)
    {
        getDustOnHit = value;
    }

    void GetDust(Collider2D col)
    {
        if(col.GetComponent<EnemyHurt>() != null)
        {
            UIDustController.Instance.UpdateDust(getDustOnHit);
        }
    }

    protected override void SetHitTimeScale()
    {
        GameManager.Instance.SetHitTimeScale(timeScaleDuration);
    }
}
