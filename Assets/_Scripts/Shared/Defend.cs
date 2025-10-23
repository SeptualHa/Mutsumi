using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Defend
{
    public int antiKnockBack;

    public int antiEarth;
    public int antiWater;
    public int antiFire;
    public int antiAir;
    public int antiBlood;
    public int antiMoonlight;

    public Defend(int[] defendData)
    {
        antiKnockBack = defendData[0];
        antiEarth = defendData[1];
        antiWater = defendData[2];
        antiFire = defendData[3];
        antiAir = defendData[4];
        antiBlood = defendData[5];
        antiMoonlight = defendData[6];
    }
}
