using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPlayerPoiseController : UIStateBarController
{
    public static UIPlayerPoiseController Instance;
    protected override void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        base.Awake();
    }
}
