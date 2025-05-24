using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHit : Hit
{
    public override void SetIsParriedTrue()
    {
        base.SetIsParriedTrue();
        // PlayerController.Instance.SetIsParriedTrue();
    }
}
