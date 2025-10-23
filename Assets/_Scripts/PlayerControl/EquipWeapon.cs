using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EquipWeapon : MonoBehaviour
{
    public static EquipWeapon Instance;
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

        InitiateData();
    }
    void InitiateData()
    {
        unlockWeapons = PlayerDataManager.Instance.ActivePlayerData.UnlockWeapons;

        foreach (var weapon in equipWeapons)
        {
            weapon.InitiateData();
        }
    }
    void SaveData()
    {
        PlayerDataManager.Instance.Save();
    }



    [SerializeField] private int currentWeaponIndex;  // 0:吉他mts | 1:剑 | 2:吉他mtm | 3:镰刀
    [SerializeField] private Weapon[] equipWeapons = new Weapon[4];

    /// <summary>
    /// 1-normal |
    /// 2-up |
    /// 3-down |
    /// 4-alt
    /// </summary>
    [SerializeField] private int attackType;
    [Space]
    [SerializeField] private Animator animator;
    [Space]
    [SerializeField] private float damageSum;
    [Space]
    [SerializeField] private Laser laserMoonlight;

    /* 玩家数据 */
    private int mtsIndex
    {
        get
        {
            return PlayerDataManager.Instance.ActivePlayerData.MtsIndex;
        }
        set
        {
            PlayerDataManager.Instance.ActivePlayerData.MtsIndex = value;
            SaveData();
        }
    }
    private int mtmIndex
    {
        get
        {
            return PlayerDataManager.Instance.ActivePlayerData.MtmIndex;
        }
        set
        {
            PlayerDataManager.Instance.ActivePlayerData.MtmIndex = value;
            SaveData();
        }
    }
    [SerializeField] private bool[] unlockWeapons;



    private void Start()
    {
        /* 初始化所有武器表数据 */
        InitiateWeaponsTableData();

        /* 初始化当前武器并更新UI */
        SwitchCurrentWeapon(PlayerDataManager.Instance.ActivePlayerData.IsMortis ? mtsIndex : mtmIndex + 2);
    }


    public void UpdateDamageSum()
    {
        damageSum = 0;
        foreach (var weapon in equipWeapons)
        {
            damageSum += weapon.GetBasicDamage();
        }
    }

    public void UpdateHasEnoughDust(int mode = 0) // 0:检测所有  1:检测hp  2:检测dust
    {
        equipWeapons[currentWeaponIndex].UpdateHasEnoughDust(mode);
    }

    void InitiateWeaponsTableData()
    {
        foreach (var weapon in equipWeapons)
        {
            weapon.InitiateTableData();
        }
    }
    void SwitchCurrentWeapon(int index)
    {
        currentWeaponIndex = index;
        UpdateHasEnoughDust();

        /* 更新UI */
        UIWeaponController.Instance.UpdateShowingWeapon(equipWeapons[currentWeaponIndex]);
    }

    public void SwitchWeapon()
    {
        if (PlayerController.Instance.IsMortis)
        {
            mtsIndex ^= 1;
            SwitchCurrentWeapon(mtsIndex);
        }
        else
        {
            mtmIndex ^= 1;
            SwitchCurrentWeapon(mtmIndex + 2);
        }

    }
    public void SwitchWeaponByChar()
    {
        SwitchCurrentWeapon(PlayerController.Instance.IsMortis ? mtsIndex : mtmIndex + 2);
    }

    public void ExitAltChar()
    {
        animator.Play("blank");
    }
    public void AltChar(bool toMts)
    {
        if (PlayerController.Instance.IsDying)
        {
            animator.Play("parry");
            return;
        }

        animator.Play(toMts ? "toMts" : "toMtm", 0, 0);
    }
    public void ExitAltCharAttack()
    {
        animator.Play("blank");
    }
    public void AltCharAttack(bool toMts)
    {
        animator.Play(toMts ? "toMts_atk" : "toMtm_atk", 0, 0);
    }
    public void ExitGuitarAttack()
    {
        animator.Play("blank");
    }
    public void GuitarAttack()
    {
        animator.Play("guitarAttack_1", 0, 0);
    }
    public bool CheckGuitarAttack(bool playing)
    {
        if (!playing &&
            (!InputController.Instance.AttackButtonPress || !InputController.Instance.AltCharButtonDown))
        {
            return false;
        }
        if (playing &&!InputController.Instance.AltCharButtonDown)
        {
            return false;
        }

        if (equipWeapons[currentWeaponIndex].UseAttack) return false;

        InputController.Instance.AltCharButtonDown = false;
        return true;
    }


    public void ExitAttackAnimation()
    {
        equipWeapons[currentWeaponIndex].ExitAttackAnimation();
    }

    public bool CheckAttackNormal(out bool enterSuperState)
    {
        enterSuperState = false;
        if (!InputController.Instance.AttackNormalButtonDown) return false;
        InputController.Instance.AttackNormalButtonDown = false;

        attackType = 1;
        if (!equipWeapons[currentWeaponIndex].CheckUnlockAttack(attackType)) return false;

        enterSuperState = equipWeapons[currentWeaponIndex].CheckEnterSuperState(0);

        return true;
    }
    public bool CheckAttackUp(out bool enterSuperState, bool air, bool isFloating = false)
    {
        enterSuperState = false;
        if (!InputController.Instance.AttackUpButtonDown) return false;
        InputController.Instance.AttackUpButtonDown = false;

        attackType = equipWeapons[currentWeaponIndex].CheckCanAttackGround(0) ? 2 : 1;
        if (!equipWeapons[currentWeaponIndex].CheckUnlockAttack(attackType) || !equipWeapons[currentWeaponIndex].CheckCanAttackConsume(attackType == 1 ? 0 : 1))
        {
            attackType = 1;
            if (!equipWeapons[currentWeaponIndex].CheckUnlockAttack(attackType)) return false;
        }

        //if (!equipWeapons[currentWeaponIndex].CheckCanAttackConsume(attackType == 1 ? 0 : 1)) return false;

        enterSuperState = equipWeapons[currentWeaponIndex].CheckEnterSuperState(attackType == 1 ? 0 : 1, 0);

        return true;
    }
    public bool CheckAttackDown(out bool enterSuperState, bool air, bool isFloating = false)
    {
        enterSuperState = false;
        if (!InputController.Instance.AttackDownButtonDown) return false;
        InputController.Instance.AttackDownButtonDown = false;

        attackType = equipWeapons[currentWeaponIndex].CheckCanAttackGround(1) ? 3 : 1;
        if (!equipWeapons[currentWeaponIndex].CheckUnlockAttack(attackType) || !equipWeapons[currentWeaponIndex].CheckCanAttackConsume(attackType == 1 ? 0 : 2))
        {
            attackType = 1;
            if (!equipWeapons[currentWeaponIndex].CheckUnlockAttack(attackType)) return false;
        }

        //if (!equipWeapons[currentWeaponIndex].CheckCanAttackConsume(attackType == 1 ? 0 : 2)) return false;

        enterSuperState = equipWeapons[currentWeaponIndex].CheckEnterSuperState(attackType == 1 ? 0 : 1, 1);

        return true;
    }
    public bool CheckSwitchWeapon()
    {
        if (!InputController.Instance.AltAttackButtonDown) return false;
        InputController.Instance.AltAttackButtonDown = false;

        int targetIndex;
        targetIndex = PlayerController.Instance.IsMortis ? mtsIndex ^ 1 : mtmIndex ^ 1 + 2;
        /* 未解锁武器 */
        if (!unlockWeapons[targetIndex]) return false;

        if (equipWeapons[targetIndex].UseAttack)
        {
            attackType = 4;
            return true;
        }
        else
        {
            SwitchWeapon();
            return false;
        }


    }
    public void Attack()
    {
        switch (attackType)
        {
            case 1: equipWeapons[currentWeaponIndex].AttackNormal(); break;
            case 2: equipWeapons[currentWeaponIndex].AttackUp(); break;
            case 3: equipWeapons[currentWeaponIndex].AttackDown(); break;
            case 4: equipWeapons[currentWeaponIndex].AttackAlt(); break;
            default: break;
        }
        attackType = 0;
    }


    public bool CheckExecuteEnemy()
    {
        if (!InputController.Instance.AttackNormalButtonDown) return false;
        InputController.Instance.AttackNormalButtonDown = false;

        return true;
    }
    public void ExitExecute()
    {
        equipWeapons[currentWeaponIndex].ExitExecute();
    }
    public void Execute()
    {
        animator.Play(PlayerController.Instance.IsMortis ? "execute_mts" : "execute_mtm");
    }
    public float GetExecutedDamage_1()
    {
        UIDustController.Instance.UpdateDust(PlayerController.Instance.ExecuteGetDust_1);
        UpdateDamageSum();
        return damageSum * PlayerController.Instance.ExecuteModifier_1;
    }
    public float GetExecutedDamage_2()
    {
        UIDustController.Instance.UpdateDust(PlayerController.Instance.ExecuteGetDust_2);
        return damageSum * PlayerController.Instance.ExecuteModifier_2;
    }


    public bool CheckSpecialAttack(bool air, bool isFloating = false)
    {
        if (!InputController.Instance.AttackSpecialPress) return false;
        return equipWeapons[currentWeaponIndex].CheckSAtkUsable(air, isFloating);
    }
    public void SpecialAttack()
    {
        equipWeapons[currentWeaponIndex].SpecialAttack();
    }
    public void ExitSpecialAttack()
    {
        equipWeapons[currentWeaponIndex].ExitSpecialAttack();
    }
    public bool OnSAtkFixedUpdate()
    {
        return equipWeapons[currentWeaponIndex].OnSAtkFixedUpdate();
    }
    public void SetSAtkCanReInputTrue()
    {
        equipWeapons[currentWeaponIndex].SetCanReInputTrue();
    }
    public void SetSAtkCanReadReInputsTrue()
    {
        equipWeapons[currentWeaponIndex].SetCanReadReInputsTrue();
    }
    public void SetSAtkOverTrue()
    {
        equipWeapons[currentWeaponIndex].SetAttackOverTrue();
    }


    public void PlayHurtAnimation()
    {
        equipWeapons[currentWeaponIndex].PlayHurtAnimation();
    }


    public void CreateLaser_1()
    {
        Vector2 start, end, direction;
        float time = 0;

        start = (Vector2)transform.position + Vector2.up * 12f + Vector2.right * 16f * (Random.value - 0.5f);

        /* 获取敌人位置 */
        Collider2D targetCol = Physics2D.OverlapCircle(transform.position, 11f, 1 << 19);
        if (targetCol != null)
        {
            direction = ((Vector2)targetCol.transform.position + Vector2.up * 1f - start);
        }
        else
        {
            direction = new Vector2(Random.value - 0.5f, -1);
        }
        end = start + direction * (-15f / direction.y);

        laserMoonlight.SetLaser(start, end, time);
        laserMoonlight.gameObject.SetActive(true);
    }

    public void ConsumeDust()
    {
        equipWeapons[currentWeaponIndex].ConsumeDust();
    }
}
