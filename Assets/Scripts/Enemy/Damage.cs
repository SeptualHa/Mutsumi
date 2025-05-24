using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Damage
{
    public float normalDamage;
    public float woodDamage;
    public float iceDamage;
    public float fireDamage;
    public float poisonDamage;

    public void SetDamage(float[] damageData)
    {
        normalDamage = damageData[0];
        woodDamage = damageData[1];
        iceDamage = damageData[2];
        fireDamage = damageData[3];
        poisonDamage = damageData[4];
    }
}
