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

    [SerializeField] protected float currentFloatHp;

    private void Start()
    {
        UIHpController.Instance.UpdateHPFrame(currentHp, currentFloatHp, maxHp);
    }

    public override void ResetLifeState()
    {
        base.ResetLifeState();
        currentFloatHp = currentHp;
    }

    protected override void CheckHpByHit(Damage damage, bool success)
    {
        if (damage.earthDamage > 0)
        {
            float earthDamage = damage.earthDamage * CheckAntiEarth(success);
            if(earthDamage == 0) { }
            else if (PlayerController.Instance.IsDying) UpdateHp(earthDamage * -1);
            else UpdateFloatHp(earthDamage * -1);
        }
        if (damage.waterDamage > 0)
        {
            float waterDamage = damage.waterDamage * CheckAntiWater(success);
            if (waterDamage == 0) { }
            else if (PlayerController.Instance.IsDying) UpdateHp(waterDamage * -1);
            else UpdateFloatHp(waterDamage * -1);
        }
        if (damage.fireDamage > 0)
        {
            float fireDamage = damage.fireDamage * CheckAntiFire(success);
            if (fireDamage == 0) { }
            else if (PlayerController.Instance.IsDying) UpdateHp(fireDamage * -1);
            else UpdateFloatHp(fireDamage * -1);
        }
        if (damage.airDamage > 0)
        {
            float airDamage = damage.airDamage * CheckAntiAir(success);
            if (airDamage == 0) { }
            else if (PlayerController.Instance.IsDying) UpdateHp(airDamage * -1);
            else UpdateFloatHp(airDamage * -1);
        }
        if(damage.bloodDamage > 0)
        {
            float bloodDamage = damage.bloodDamage * CheckAntiBlood(success);
            if(bloodDamage != 0) UpdateHp(bloodDamage * -1);
        }
        if (damage.moonlightDamage > 0)
        {
            float moonlightDamage = damage.moonlightDamage * CheckAntiMoonlight(success);
            if (moonlightDamage != 0) UpdateHp(moonlightDamage * -1);
        }
    }

    void UpdateFloatHp(float deltaHp, bool reduceLimit = false, bool recoverLimit = false)
    {
        currentFloatHp += deltaHp;
        currentFloatHp = currentFloatHp > maxHp ? maxHp : currentFloatHp < 0 ? 0 : currentFloatHp;

        if (currentFloatHp > currentHp)
        {
            if (recoverLimit) currentFloatHp = currentHp;
            else
            {
                UpdateHp(currentFloatHp - currentHp);
            }
        }

        if (currentFloatHp == 0)
        {
            if (PlayerController.Instance.IsCounter)
            {
                currentFloatHp = 1f;
                /* ¼ÇÂ¼ deltaHp */

            }
            else if (reduceLimit)
            {
                currentFloatHp = 1f;
            }
            else
            {
                if (!hurt.IsDead) PlayerController.Instance.EnterDying();
            }
        }
        else if (PlayerController.Instance.IsDying)
        {
            PlayerController.Instance.ExitDying();
        }
        //Debug.Log($"UpdateFloatHp > {currentFloatHp}, {currentHp}");

        /* UI */
        UIHpController.Instance.UpdateFloatHp(currentFloatHp / maxHp, currentFloatHp < currentHp);
    }

    protected override void UpdateHp(float deltaHp)
    {
        currentHp += deltaHp;
        currentHp = currentHp > maxHp ? maxHp : currentHp < 0 ? 0 : currentHp;

        if (currentHp < currentFloatHp)
        {
            UpdateFloatHp(currentHp - currentFloatHp);
        }

        if (currentHp == 0)
        {
            // ËÆÁË
            hurt.IsDead = true;
            Die();
        }
        //Debug.Log($"UpdateHp > {currentFloatHp}, {currentHp}");

        /* UI */
        UIHpController.Instance.UpdateHp(currentHp / maxHp);

        EquipMagic.Instance.UpdateHasEnoughDust(1);
    }

    public void UpdateFloatHpByEffect(float deltaHp, bool reduceLimit = false, bool recoverLimit = false)
    {
        if (PlayerController.Instance.IsDying) return;
        UpdateFloatHp(deltaHp, reduceLimit, recoverLimit);
    }


    public bool HpMoreThan(int cost)
    {
        return currentFloatHp / maxHp * 100 >= cost;
    }
}
