using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyItemInfo
{
    public Vector2 direction;
    public Vector2 position; 
    public Vector2 scale;
    public Vector2 speed;

    public float time;
    public float basicDamage;

    public FlyItemInfo()
    {
        direction = Vector2.right;
        position = Vector2.zero;
        scale = Vector2.one;
        speed = Vector2.zero;
        time = 2f;
        basicDamage = 0;
    }
}
