using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLifeController : LifeController
{
    public static PlayerLifeController Instance;

    protected override void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        ResetLifeState();
    }

    private void Start()
    {
        UIHpController.Instance.UpdateHPFrame(currentHp, maxHp);
    }

    protected override void UpdateHp(float deltaHp)
    {
        base.UpdateHp(deltaHp);

        /* ----------- */
        /* mts保护机制 */


        UIHpController.Instance.UpdateHp(currentHp / maxHp);

        EquipMagic.Instance.UpdateHasEnoughDust(1);
    }

    public bool HpMoreThan(int cost)
    {
        return currentHp / maxHp * 100 >= cost;
    }
}
