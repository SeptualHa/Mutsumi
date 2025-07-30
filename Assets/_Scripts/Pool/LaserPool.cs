using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserPool : BasePool<Laser>
{
    public static LaserPool Instance;

    private void Awake()
    {
        Instance = this;

        Initialize();
    }

    public void Get(Vector2 start,Vector2 end,float time)
    {
        var poolObj = pool.Get();
        poolObj.SetLaser(start,end,time);
    }

    protected override void OnGetPoolObj(Laser obj)
    {
        base.OnGetPoolObj(obj);
    }

}
