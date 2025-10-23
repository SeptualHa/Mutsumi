using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum e_FXType
{
    blood_blue_1, blood_blue_2, blood_blue_back_1, blood_blue_back_2,
    blood_red_1, blood_red_2,
    ground_smash
}
public class FXController : MonoBehaviour
{
    [Serializable]
    public class FXInfo
    {
        public e_FXType type;
        public ParticleSystem particleSystem;
    }

    [SerializeField] private List<FXInfo> FXList = new List<FXInfo>();

    public ParticleSystem this[e_FXType type]
    {
        get
        {
            foreach (var f in FXList)
            {
                if (f.type == type) return f.particleSystem;
            }
            Debug.LogError("找不到特效");
            return null;
        }
    }
    public ParticleSystem this[int index]
    {
        get
        {
            if (index >= 0 && index < FXList.Count)
            {
                return FXList[index].particleSystem;
            }
            Debug.LogError("找不到特效");
            return null;
        }
    }
}
