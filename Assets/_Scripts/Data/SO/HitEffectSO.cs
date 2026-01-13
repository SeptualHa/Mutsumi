using System;
using System.Collections.Generic;
using UnityEngine;

public enum e_HitType
{
    normal
}

[CreateAssetMenu(fileName = "HitEffectSO", menuName = "Mutsumi/HitEffectSO")]
public class HitEffectSO : ScriptableObject
{
    [Serializable]
    public class HitEffect
    {
        public e_HitType type;
        public ParticleSystem prefab;
    }

    public List<HitEffect> hitEffects;

    public ParticleSystem this[e_HitType type]
    {
        get
        {
            foreach (var fi in hitEffects)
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

