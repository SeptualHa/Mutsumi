using GDT;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("玩家数据")]
    [SerializeField] private bool[] unlockWeaponSkills;

    [Header("消耗")]
    [SerializeField] private int[] consumeDust;
    [Space]
    [SerializeField] private bool upUsable;
    [SerializeField] private bool downUsable;
    [SerializeField] private bool specialUsable;

    [Header("读表")]
    [SerializeField] private int weaponId;
    [SerializeField] private int weaponLevel = 1;
    [SerializeField] private float basicDamage;
    [SerializeField] private float getDustOnHit = 0.1f;  // todo
    [SerializeField] private bool useAttack;  // 是否使用通用攻击逻辑
    [SerializeField] private int attackNormalCombo;
    [SerializeField] PlayerSepcialAttack specialAttack;
    private DRWeapon drWeapon;
    private DRWeaponLevel drWeaponLevel;

    [SerializeField] private PlayerHit[] playerHits;

    [Header("其他物件")]
    [SerializeField] private Animator charAnimator;

    [SerializeField] private float attackNormalComboTime = 0.5f; // 固定

    private int attackNormalCounter;
    private Coroutine resetComboCountDown;

    public bool UseAttack
    {
        get { return useAttack; }
    }

    /* 
    private void Awake()
    {
        //weaponAnimator = GetComponent<Animator>();
    }*/

    private void Start()
    {
        //InitiateTableData();  放在 EquipWeapon Start()
    }
    public void InitiateData()
    {
        switch (weaponId)
        {
            case 2001: unlockWeaponSkills = PlayerDataManager.Instance.ActivePlayerData.UnlockWeaponSkills_2001; break;
            case 2002: unlockWeaponSkills = PlayerDataManager.Instance.ActivePlayerData.UnlockWeaponSkills_2002; break;
            case 2004: unlockWeaponSkills = PlayerDataManager.Instance.ActivePlayerData.UnlockWeaponSkills_2004; break;
            default: break;
        }
    }

    public void InitiateTableData()
    {
        drWeapon = TableManager.Instance.WeaponTable.GetData(weaponId);
        drWeaponLevel = TableManager.Instance.WeaponLevelTable.GetData(weaponId * 10 + weaponLevel);
        useAttack = drWeapon.UseAttack;
        SetHitsData();

        // 普通攻击连击次数
        attackNormalCombo = drWeapon.NormalAnimationIndex.Length;

        /*
        // 特殊攻击模组加载
        gameObject.AddComponent(Type.GetType(drWeapon.SAtkName));
        specialAttack = GetComponent<PlayerSepcialAttack>();
        // 伤害和伤害构成
        InitiateDamage();
        */
    }
    void SetHitsData()
    {
        basicDamage = drWeaponLevel.Damage;

        if (!useAttack)
        {
            MusicBurstPool.Instance.SetBasicDamage(basicDamage, getDustOnHit);
            return;
        }

        foreach (var hit in playerHits)
        {
            hit.SetDamageByLevel(basicDamage);
            hit.SetGetDustOnHit(getDustOnHit);
        }
    }

    /*
    void InitiateDamage()
    {
        drWeaponLevel = TableManager.Instance.WeaponLevelTable.GetData(weaponId * 10 + weaponLevel);
        basicDamage = drWeaponLevel.Damage;
        for (int i = 0; i < normalHits.Length; i++)
        {
            normalHits[i].SetDamage(CreateDamage(basicDamage * drWeapon.NormalHPDamage[i],drWeapon.NormalComposition));
        }
        upHit.SetDamage(CreateDamage(basicDamage * drWeapon.UpHPDamage, drWeapon.UpComposition));
        downHit.SetDamage(CreateDamage(basicDamage * drWeapon.DownHPDamage, drWeapon.DownComposition));
        for (int i = 0; i < specialHits.Length; i++)
        {
            specialHits[i].SetDamage(CreateDamage(basicDamage * drWeapon.SpecialHPDamage[i], drWeapon.SpecialComposition));
        }
        for (int i = 0; i < altHits.Length; i++)
        {
            altHits[i].SetDamage(CreateDamage(basicDamage * drWeapon.AltHPDamage[i], drWeapon.AltComposition));

    }
    float[] CreateDamage(float basic, float[] composition)
    {
        float[] damages = new float[6];
        for (int i = 0; i < composition.Length; i++)
        {
            damages[i] = basic * composition[i];
        }
        return damages;
    }
    */




    public void UpdateHasEnoughDust(int mode = 0) // 0:检测所有  1:检测hp  2:检测dust
    {
        if (!useAttack) { return; }

        /* 上攻击 */
        if (unlockWeaponSkills[0])
        {
            if (drWeapon.UpUseCost[0] == 999)
            {
                // 检测 hp 
                if (mode != 2) upUsable = PlayerLifeController.Instance.HpMoreThan(drWeapon.UpUseCost[1]);
            }
            else
            {
                // 检测 dust
                if (mode != 1) upUsable = UIDustController.Instance.DustMoreThan(drWeapon.UpUseCost[1]);
            }
        }

        /* 下攻击 */
        if (unlockWeaponSkills[1])
        {
            if (drWeapon.DownUseCost[0] == 999)
            {
                //检测 hp 
                if (mode != 2) downUsable = PlayerLifeController.Instance.HpMoreThan(drWeapon.DownUseCost[1]);
            }
            else
            {
                // 检测 dust
                if (mode != 1) downUsable = UIDustController.Instance.DustMoreThan(drWeapon.DownUseCost[1]);
            }
        }

        /* 特殊攻击 */
        if (unlockWeaponSkills[2])
        {
            if (drWeapon.SpecialUseCost[0] == 999)
            {
                //检测 hp 
                if (mode != 2) specialUsable = PlayerLifeController.Instance.HpMoreThan(drWeapon.SpecialUseCost[1]);
            }
            else
            {
                // 检测 dust
                if (mode != 1) specialUsable = UIDustController.Instance.DustMoreThan(drWeapon.SpecialUseCost[1]);
            }
        }

        /* 更新UI mask */
        UIWeaponController.Instance.UpdateSkillsUsables(upUsable, downUsable, specialUsable);
    }



    /// <summary>
    /// 1-normal |
    /// 2-up |
    /// 3-down |
    /// 4-alt
    /// </summary>
    public bool CheckUnlockAttack(int attackType)  // normal, up, down, alt
    {
        switch (attackType)
        {
            case 1: return useAttack;
            case 2: return useAttack && unlockWeaponSkills[0];
            case 3: return useAttack && unlockWeaponSkills[1];
            case 4: return true;
            default: return false;
        }
    }
    public bool CheckUnlockAttackDown()
    {
        return unlockWeaponSkills[1];
    }

    public bool CheckUnlockAttackSpecial()
    {
        return unlockWeaponSkills[2];
    }



    public bool CheckEnterSuperState(int type, int index = 0)
    {
        if (type == 0)
        {
            return drWeapon.NormalSuperState[attackNormalCounter] == 1;
        }
        else if (type == 1)
        {
            return drWeapon.OtherSuperState[index] == 1;
        }

        return false;
    }
    public bool CheckCanAttackGround(int index) // 判断空中或地面
    {
        if (index >= drWeapon.OtherAir.Length) return false;

        int otherAir = drWeapon.OtherAir[index];
        if (otherAir == 0) return true;
        if (otherAir == 1 && PlayerController.Instance.CanAttackGround()) return true;
        if (otherAir == 2 && PlayerController.Instance.CanAttackAir()) return true;
        return false;
    }

    /// <summary>
    /// 0-no |
    /// 1-up |
    /// 2-down |
    /// 3-special
    /// </summary>
    public bool CheckCanAttackConsume(int type) // 判断消耗是否足够
    {
        switch (type)
        {
            case 0: return true;
            case 1: return upUsable;
            case 2: return downUsable;
            case 3: return specialUsable;
            default: return false;
        }
    }


    public void ExitAttackAnimation()
    {
        charAnimator.Play("blank");
        //weaponAnimator.Play("blank");
        if (attackNormalCounter > 0) StartResetCombo();
    }
    public void AttackNormal()
    {
        if (resetComboCountDown != null) StopCoroutine(resetComboCountDown);

        int normalAir = drWeapon.NormalAir[attackNormalCounter];
        if ((normalAir == 1 && !PlayerController.Instance.CanAttackGround()) || (normalAir == 2 && !PlayerController.Instance.CanAttackAir()))
        {
            attackNormalCounter = 1;
        }
        else attackNormalCounter++;

        PlayerController.Instance.EnableSpriteRenderer(false);
        charAnimator.Play("normal_" + drWeapon.NormalAnimationIndex[attackNormalCounter - 1]);
        //weaponAnimator.Play("normal_" + attackNormalCounter);
        if (attackNormalCounter == attackNormalCombo) attackNormalCounter = 0;
    }
    public void AttackUp()
    {
        consumeDust = drWeapon.UpUseCost;

        //PlayerController.Instance.EnableSpriteRenderer(false);
        charAnimator.Play("up_" + drWeapon.UpAnimationIndex, 0, 0);
        //weaponAnimator.Play("up", 0, 0);
    }
    public void AttackDown()
    {
        consumeDust = drWeapon.DownUseCost;

        //PlayerController.Instance.EnableSpriteRenderer(false);
        charAnimator.Play("down_" + drWeapon.DownAnimationIndex, 0, 0);
        //weaponAnimator.Play("down", 0, 0);
    }
    public void AttackAlt()
    {
        //PlayerController.Instance.EnableSpriteRenderer(false);
        charAnimator.Play("alt_" + drWeapon.AltAnimationIndex, 0, 0);
        //weaponAnimator.Play("down", 0, 0);
    }

    public void StartResetCombo()
    {
        resetComboCountDown = StartCoroutine(ResetComboCountDown());
    }

    IEnumerator ResetComboCountDown()
    {
        yield return new WaitForSeconds(attackNormalComboTime);
        attackNormalCounter = 0;
    }


    public void ExitExecute()
    {
        charAnimator.Play("blank");
        //weaponAnimator.Play("blank");
    }
    public float GetBasicDamage()
    {
        return basicDamage;
    }


    public void ExitSpecialAttack()
    {
        charAnimator.Play("blank");
        //weaponAnimator.Play("blank");
    }
    public void SpecialAttack()
    {
        consumeDust = drWeapon.SpecialUseCost;

        specialAttack.SwitchState(1);
    }
    public bool CheckSAtkUsable(bool air, bool isFloating = false)
    {
        if (!useAttack || !unlockWeaponSkills[2]) return false;
        if (isFloating) return true;
        if (!air && specialAttack.usableOnGround) return true;
        if (air && specialAttack.usableOnAir) return true;
        return false;
    }
    public bool OnSAtkFixedUpdate()
    {
        return specialAttack.OnFixedUpdate();
    }
    public void PlayerSAtkAnimation(int step)
    {
        charAnimator.Play("special_" + drWeapon.SpecialAnimationIndex + "_" + step, 0, 0);
        //weaponAnimator.Play("special_" + step, 0, 0);
    }
    public void SetAnimatorValue(float value)
    {
        charAnimator.SetFloat("value", value);
        //weaponAnimator.SetFloat("value", value);
    }
    public void SetCanReInputTrue()
    {
        specialAttack.SetCanReInputTrue();
    }
    public void SetCanReadReInputsTrue()
    {
        specialAttack.SetCanReadReInputsTrue();
    }
    public void SetAttackOverTrue()
    {
        specialAttack.SetAttackOverTrue();
    }


    public void PlayHurtAnimation()
    {
        charAnimator.Play("hurt");
    }

    public void ConsumeDust()
    {
        if (consumeDust[0] == 999)
        {
            /* 减少血量 */
            PlayerLifeController.Instance.UpdateAnyHpByCost(consumeDust[1] * -1);
        }
        else
        {
            /* 减少Dust */
            UIDustController.Instance.UpdateDust(consumeDust[1] * -1);
        }
    }


    /* state UI */
    public void GetWeaponInfo(out string img, out int[] costs, out bool[] isHpCost, out bool[] unlocks)
    {
        img = "aaa";
        costs = new int[3];
        isHpCost = new bool[3];
        unlocks = unlockWeaponSkills;

        if (!useAttack) return;

        costs[0] = drWeapon.UpUseCost[1];
        costs[1] = drWeapon.DownUseCost[1];
        costs[2] = drWeapon.SpecialUseCost[1];
        isHpCost[0] = drWeapon.UpUseCost[0] == 999;
        isHpCost[1] = drWeapon.DownUseCost[0] == 999;
        isHpCost[2] = drWeapon.SpecialUseCost[0] == 999;
    }
}
