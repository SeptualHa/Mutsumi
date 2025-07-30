using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordSlash : PlayerSepcialAttack
{
    private void Awake()
    {
        weapon = GetComponent<Weapon>();
        usableOnGround = true;
        usableOnAir = false;

        SAtkStates.Add(1, new SAtkStartState1(this, 2, 2f, true));
        SAtkStates.Add(2, new SAtkReleaseState2(this, 3));
        SAtkStates.Add(3, new SAtkReleaseState1(this, 0));
    }

}
