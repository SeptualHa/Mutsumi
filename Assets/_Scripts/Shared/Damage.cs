using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Damage
{
    public float earthDamage;
    public float waterDamage;
    public float fireDamage;
    public float airDamage;
    public float bloodDamage;
    public float moonlightDamage;

    public void SetDamage(float[] damageData)
    {
        earthDamage = damageData[0];
        waterDamage = damageData[1];
        fireDamage = damageData[2];
        airDamage = damageData[3];
        bloodDamage = damageData[4];
        moonlightDamage = damageData[5];
    }
}
