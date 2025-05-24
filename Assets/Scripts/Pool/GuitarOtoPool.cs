using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/* 用于展示音符 */
public class GuitarOtoPool : BasePool<GuitarOto>
{
    public static GuitarOtoPool Instance;
    public GuitarEffect guitarEffect;

    private void Awake()
    {
        Instance = this;

        Initialize();
    }

    public void Get(EGuitarOtoType type)
    {
        var poolObj = pool.Get();
        poolObj.SetOtoType(guitarEffect.mainClips[(int)type], guitarEffect.lingerClips[(int)type]);
    }

    protected override void OnGetPoolObj(GuitarOto obj)
    {
        base.OnGetPoolObj(obj);
    }

}

