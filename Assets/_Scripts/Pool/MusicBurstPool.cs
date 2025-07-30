using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/* ”√”⁄“Ù∑˚’®¡— */
public class MusicBurstPool : BasePool<MusicBurst>
{
    public static MusicBurstPool Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        Initialize();
    }

    [SerializeField] private float basicDamage;
    [SerializeField] private float getDustOnHit;

    protected override void OnGetPoolObj(MusicBurst obj)
    {
        obj.ResetLifeTime();
        obj.SetHit(basicDamage,getDustOnHit);
        base.OnGetPoolObj(obj);
    }

    public void SetBasicDamage(float basicDamage,float getDustOnHit)
    {
        this.basicDamage = basicDamage;
        this.getDustOnHit = getDustOnHit;
    }
}

