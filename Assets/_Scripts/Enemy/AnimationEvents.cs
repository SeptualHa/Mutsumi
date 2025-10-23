using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEvents : MonoBehaviour
{
    public FXController fXCcontroller;
    public LifeController lifeController;

    void PlayFX(int index)
    {
        fXCcontroller[index].Play();
    }


    void Anim_GetExecutedDamage_1()
    {
        lifeController.GetDamageByExecute(EquipWeapon.Instance.GetExecutedDamage_1());
    }
    void Anim_GetExecutedDamage_2()
    {
        lifeController.GetDamageByExecute(EquipWeapon.Instance.GetExecutedDamage_2());
    }

}
