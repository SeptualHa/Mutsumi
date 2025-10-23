using System;
using System.Collections.Generic;
using UnityEngine;

public enum e_FlyItemType
{
    shock_wave,falling_ball
}

[CreateAssetMenu(fileName = "FlyItemSO", menuName = "Mutsumi/FlyItemSO")]
public class FlyItemSO : ScriptableObject
{
    [Serializable]
    public class FlyItemType
    {
        public e_FlyItemType type;
        public FlyItem prefab;
    }

    public List<FlyItemType> flyItemTypes;

    public FlyItem this[e_FlyItemType type]
    {
        get
        {
            foreach (var fi in flyItemTypes)
            {
                if (fi.type == type)
                {
                    return fi.prefab;
                }
            }
            return null;
        }
    }
}

