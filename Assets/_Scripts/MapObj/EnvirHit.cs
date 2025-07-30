using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnvirHit : Hit
{
    public EnvirHit()
    {
        canHitCompanion = true;
        canHitEnemy = true;
        canHitEnvir = true;
    }
}
