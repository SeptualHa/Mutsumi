using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private Animator animator;
    bool doCheckLand;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        if(doCheckLand) CheckLandToTrigger();
    }

    void OnPre()
    {
        PlayerController.Instance.attackStep = 1;
    }
    void OnRelease()
    {
        PlayerController.Instance.attackStep = 2;
    }
    void OnPost()
    {
        PlayerController.Instance.attackStep = 3;
    }
    void OnAttackNormalEnd()
    {
        //StartResetCombo();
        EndAttack();
    }

    void SetVelocityX(float x)
    {
        PlayerController.Instance.SetAttackVelocityX(x);
    }
    void SetVelocityY(float y)
    {
        PlayerController.Instance.SetAttackVelocityY(y);
    }
    void SetGravity(float g)
    {
        PlayerController.Instance.SetAttackGravity(g);
    }
    void EndAttack()
    {
        PlayerController.Instance.SetAttackEndTrue();
    }

    void SetSAtkCanReInputTrue()
    {
        EquipWeapon.Instance.SetSAtkCanReInputTrue();
    }
    void SetSAtkCanReadReInputsTrue()
    {
        EquipWeapon.Instance.SetSAtkCanReadReInputsTrue();
    }
    void SetSAtkOverTrue()
    {
        EquipWeapon.Instance.SetSAtkOverTrue();
    }

    void ALtChar()
    {
        PlayerController.Instance.AltChar();
    }
    void AltWeapon()
    {
        EquipWeapon.Instance.SwitchWeapon();
    }
    void SetInvulnerable(float time)
    {
        PlayerController.Instance.SetInvulnerable(time);
    }

    void SetDoCheckLandTrue()
    {
        doCheckLand = true;
    }
    void SetDoCheckLandFalse()
    {
        doCheckLand = true;
    }
    private void CheckLandToTrigger()
    {
        if (PlayerController.Instance.IsOnGround())
        {
            animator.SetTrigger("land");
            doCheckLand = false;
        }
    }

    void CreateLaser_1()
    {
        EquipWeapon.Instance.CreateLaser_1();
    }
    void ConsumeDustWeapon()
    {
        EquipWeapon.Instance.ConsumeDust();
    }
}
