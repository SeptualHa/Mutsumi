using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicBurst : MonoBehaviour
{
    [SerializeField] private float lifeTime;
    [SerializeField] private float lifeTimeCounter;


    void Update()
    {
        lifeTimeCounter += Time.deltaTime;
        if (lifeTimeCounter >= lifeTime)
        {
            MusicBurstPool.Instance.Release(this);
        }
    }

    public void ResetLifeTime()
    {
        lifeTimeCounter = 0f;
    }

    public void SetHit(float basicDamage, float getDustOnHit)
    {
        GetComponent<PlayerHit>().SetDamageByLevel(basicDamage);
        GetComponent<PlayerHit>().SetGetDustOnHit(getDustOnHit);
    }
}
