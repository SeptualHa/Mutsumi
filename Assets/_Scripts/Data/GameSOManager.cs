using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GameSOManager : MonoBehaviour
{
    public static GameSOManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    public InteractableSO interactablSO;
    public FlyItemSO flyItemSO;
    public HitEffectSO hitEffectSO;

}


