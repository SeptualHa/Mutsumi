using GDT;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("读表")]
    [SerializeField] private int weaponId;
    [SerializeField] private int weaponLevel = 1;
    [SerializeField] private float basicDamage;
    [SerializeField] private int attackNormalCombo;
    [SerializeField] PlayerSepcialAttack specialAttack;
    private DRWeapon drWeapon;
    private DRWeaponLevel drWeaponLevel;

    [Header("其他物件")]
    [SerializeField] private Animator charAnimator;

    [SerializeField] private float attackNormalComboTime = 0.5f; // 固定

    private int attackNormalCounter;
    private Coroutine resetComboCountDown;

    /* 
    private void Awake()
    {
        //weaponAnimator = GetComponent<Animator>();
    }*/

    private void Start()
    {
        InitiateWeaponData();
    }

    void InitiateWeaponData()
    {
        drWeapon = TableManager.Instance.WeaponTable.GetData(weaponId);

        // 普通攻击连击次数
        attackNormalCombo = drWeapon.NormalAnimationIndex.Length;
        // 特殊攻击模组加载
        gameObject.AddComponent(Type.GetType(drWeapon.SAtkName));
        specialAttack = GetComponent<PlayerSepcialAttack>();
        // 伤害
        InitiateDamage();
    }

    void InitiateDamage()
    {
        drWeaponLevel = TableManager.Instance.WeaponLevelTable.GetData(weaponId * 10 + weaponLevel);
        basicDamage = drWeaponLevel.Damage;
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
        attackNormalCounter++;
        PlayerController.Instance.EnableSpriteRenderer(false);
        charAnimator.Play("normal_" + drWeapon.NormalAnimationIndex[attackNormalCounter - 1]);
        //weaponAnimator.Play("normal_" + attackNormalCounter);
        if (attackNormalCounter == attackNormalCombo) attackNormalCounter = 0;
    }
    public void AttackUp()
    {
        //PlayerController.Instance.EnableSpriteRenderer(false);
        charAnimator.Play("up_" + drWeapon.UpAnimationIndex, 0, 0);
        //weaponAnimator.Play("up", 0, 0);
    }
    public void AttackDown()
    {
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
    public void Execute()
    {
        charAnimator.Play("execute_" + drWeapon.ExecuteAnimationIndex, 0, 0);
        //weaponAnimator.Play("execute", 0, 0);
    }
    public float GetNormalExecuteDamage()
    {
        return basicDamage * drWeapon.ExecuteNormalMultiplier;
    }
    public float GetCollapsedExecuteDamage()
    {
        return basicDamage * drWeapon.ExecuteCollapsedMultiplier;
    }


    public void ExitSpecialAttack()
    {
        charAnimator.Play("blank");
        //weaponAnimator.Play("blank");
    }
    public void SpecialAttack()
    {
        specialAttack.SwitchState(1);
    }
    public bool CheckSAtkUsable(bool air, bool isFloating = false)
    {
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
}
