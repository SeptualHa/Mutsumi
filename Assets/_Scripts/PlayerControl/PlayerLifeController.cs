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

        InitiateData();
        //ResetLifeState();
    }
    void InitiateData()
    {
        maxHp = PlayerDataManager.Instance.ActivePlayerData.MaxHp;
    }
    void SaveData(bool cold = false)
    {
        if (cold)
        {
            /* ÅÐ¶ÏÀäÈ´Ê±¼ä */
            return;
        }

        PlayerDataManager.Instance.ActivePlayerData.MaxHp = maxHp;
        PlayerDataManager.Instance.Save();
    }

    protected override float CurrentHp
    {
        get
        {
            return PlayerDataManager.Instance.ActivePlayerData.CurrentHp;
        }
        set
        {
            PlayerDataManager.Instance.ActivePlayerData.CurrentHp = value;
        }
    }

    protected float currentFloatHp
    {
        get
        {
            return PlayerDataManager.Instance.ActivePlayerData.CurrentFloatHp;
        }
        set
        {
            PlayerDataManager.Instance.ActivePlayerData.CurrentFloatHp = value;
        }
    }


    private void Start()
    {
        UIPlayerHpController.Instance.InitiateBar(CurrentHp, currentFloatHp, maxHp);
    }
    protected override void OnEnable()
    {
        currentPoise = maxPoise;
    }
    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        UIPlayerPoiseController.Instance.UpdateRealBar(1 - currentPoise / maxPoise);
    }
    public override void ResetLifeState()
    {
        /* base.ResetLifeState();
         currentFloatHp = currentHp;
        */

        currentFloatHp = maxHp;
        CurrentHp = maxHp;
        currentPoise = maxPoise;
        IsDead = false; 
        PlayerController.Instance.ExitDying();
        UIPlayerHpController.Instance.InitiateBar(CurrentHp, currentFloatHp, maxHp);
    }

    protected override void CheckHpByHit(Damage damage, bool success)
    {
        if (damage.earthDamage > 0)
        {
            float earthDamage = damage.earthDamage * CheckAntiEarth(success);
            if (earthDamage == 0) { }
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
        if (damage.bloodDamage > 0)
        {
            float bloodDamage = damage.bloodDamage * CheckAntiBlood(success);
            if (bloodDamage != 0) UpdateHp(bloodDamage * -1);
        }
        if (damage.moonlightDamage > 0)
        {
            float moonlightDamage = damage.moonlightDamage * CheckAntiMoonlight(success);
            if (moonlightDamage != 0) UpdateHp(moonlightDamage * -1);
        }
    }

    void UpdateFloatHp(float deltaHp, bool reduceLimit = false, bool recoverLimit = false)
    {
        if (Mathf.Abs(deltaHp) < 1) deltaHp *= maxHp;

        currentFloatHp += deltaHp;
        currentFloatHp = currentFloatHp > maxHp ? maxHp : currentFloatHp < 0 ? 0 : currentFloatHp;

        /* Hp
        if (currentFloatHp > currentHp)
        {
            if (recoverLimit) currentFloatHp = currentHp;
            else
            {
                UpdateHp(currentFloatHp - currentHp);
            }
        }
        */

        if (currentFloatHp == 0)
        {
            if (PlayerController.Instance.IsCounter)
            {
                /* ·´»÷×´Ì¬ */
                currentFloatHp = 1f;
                /* ¼ÇÂ¼ deltaHp */

            }
            else if (reduceLimit)
            {
                currentFloatHp = 1f;
            }
            else
            {
                if (!IsDead) PlayerController.Instance.EnterDying();
            }
        }
        else if (PlayerController.Instance.IsDying)
        {
            PlayerController.Instance.ExitDying();
        }
        //Debug.Log($"UpdateFloatHp > {currentFloatHp}, {currentHp}");

        /* UI */
        UIPlayerHpController.Instance.UpdateFloatBar(currentFloatHp / maxHp, currentFloatHp < CurrentHp);

        EquipMagic.Instance.UpdateHasEnoughDust(1);
        EquipWeapon.Instance.UpdateHasEnoughDust(1);

        SaveData(true);
    }

    protected override void UpdateHp(float deltaHp)
    {
        if (Mathf.Abs(deltaHp) < 1) deltaHp *= maxHp;

        CurrentHp += deltaHp;
        CurrentHp = CurrentHp > maxHp ? maxHp : CurrentHp < 0 ? 0 : CurrentHp;

        /* Ó°Ïì FloatHp */
        if (CurrentHp < currentFloatHp)
        {
            UpdateFloatHp(CurrentHp - currentFloatHp);
        }

        if (CurrentHp == 0)
        {
            // ËÆÁË
            IsDead = true;
            base.Die();
        }
        //Debug.Log($"UpdateHp > {currentFloatHp}, {currentHp}");

        /* UI */
        UIPlayerHpController.Instance.UpdateRealBar(CurrentHp / maxHp);

        EquipMagic.Instance.UpdateHasEnoughDust(1);
        EquipWeapon.Instance.UpdateHasEnoughDust(1);

        SaveData(true);
    }

    public void UpdateAnyHpByCost(float delta)
    {
        if (PlayerController.Instance.IsDying) UpdateHp(delta);
        else UpdateFloatHp(delta, true);
    }

    public void UpdateFloatHpByEffect(float deltaHp, bool reduceLimit = false, bool recoverLimit = false)
    {
        if (PlayerController.Instance.IsDying) return;
        UpdateFloatHp(deltaHp, reduceLimit, recoverLimit);
    }


    public bool HpMoreThan(int cost)
    {
        return PlayerController.Instance.IsDying ? CurrentHp / maxHp * 100 >= cost : currentFloatHp / maxHp * 100 >= cost;
    }
}
