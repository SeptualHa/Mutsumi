using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Windmill : PlayerSepcialAttack
{
    private void Awake()
    {
        weapon = GetComponent<Weapon>();
        usableOnGround = true;
        usableOnAir = false;

        SAtkStates.Add(1, new SAtkStartState1(this, 2, 0.5f, false));
        SAtkStates.Add(2, new SAtkReleaseState3(this, 3, 6f));
        SAtkStates.Add(3, new SAtkReleaseState1(this, 0));
    }

}
