using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EquipWeapon : MonoBehaviour
{
    public static EquipWeapon Instance;
    [SerializeField] private int currentWeaponIndex;  // 0£º¼ªËû£¬1£º½£
    [SerializeField] private Weapon[] equipWeapons = new Weapon[2];

    [SerializeField] private int attackType;
    [Space]
    [SerializeField] private Animator animator;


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
    }

    public void SwitchWeapon()
    {
        /* ¼ì²âÌõ¼þ */

        currentWeaponIndex ^= 1;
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

        animator.Play(toMts ? "toMts" : "toMtm");
    }

    public void ExitAttackAnimation()
    {
        equipWeapons[currentWeaponIndex].ExitAttackAnimation();
    }

    public bool CheckAttackNormal()
    {
        if (!InputController.Instance.AttackNormalButtonDown) return false;
        InputController.Instance.AttackNormalButtonDown = false;

        attackType = 1;
        return true;
    }
    public bool CheckAttackUp()
    {
        if (!InputController.Instance.AttackUpButtonDown) return false;
        InputController.Instance.AttackUpButtonDown = false;

        attackType = 2;
        return true;
    }
    public bool CheckAttackDown(bool air, bool isFloating = false)
    {
        if (!InputController.Instance.AttackDownButtonDown) return false;
        InputController.Instance.AttackDownButtonDown = false;

        attackType = currentWeaponIndex == 0 || air || isFloating ? 3 : 1;
        return true;
    }
    public bool CheckAltAttack()
    {
        if (!InputController.Instance.AltAttackButtonDown) return false;
        InputController.Instance.AltAttackButtonDown = false;

        attackType = 4;
        return true;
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
    public bool IsCurrentWeapon_0()
    {
        return currentWeaponIndex == 0;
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
        equipWeapons[currentWeaponIndex].Execute();
    }
    public float GetNormalExecuteDamage()
    {
        return equipWeapons[currentWeaponIndex].GetNormalExecuteDamage();
    }
    public float GetCollapsedExecuteDamage()
    {
        return equipWeapons[currentWeaponIndex].GetCollapsedExecuteDamage();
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
}
