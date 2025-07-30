using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyKnifePool : BasePool<FlyKnife>
{
    public static FlyKnifePool Instance;

    private void Awake()
    {
        Instance = this;

        Initialize();
    }

    public void Get(int typeIndex)
    {
        var poolObj = pool.Get();
        poolObj.SetFlyKnifeType((e_FlyKnifeType)typeIndex);
    }

}
