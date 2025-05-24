using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Defend
{
    public int antiKnockBack;

    public float antiNormal;
    public float antiWood;
    public float antiIce;
    public float antiFire;
    public float antiPoison;

    public Defend(float[] defendData)
    {
        antiKnockBack = (int)defendData[0];
        antiNormal = defendData[1];
        antiWood = defendData[2];
        antiIce = defendData[3];
        antiFire = defendData[4];
        antiPoison = defendData[5];
    }
}
