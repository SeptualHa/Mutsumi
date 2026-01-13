using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum e_PlayerSuperStateType
{
    Default,
    Attack, AltChar
}


public class PlayerDefaultSuperState : IState
{
    PlayerController controller;
    public PlayerDefaultSuperState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter() { }

    public void OnExit() { }

    public void OnFixedUpdate() { }

    public void OnUpdate() { }
}

public class PlayerAttackSuperState : IState
{
    PlayerController controller;
    public PlayerAttackSuperState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetInSuperState(true);
        controller.SetCanInteract(false);
        controller.SetAttackEndTrue(false);

        controller.EnableSpriteRenderer(false);
        EquipWeapon.Instance.Attack();
    }

    public void OnExit()
    {
        controller.SetInSuperState(false);
        controller.SetCanInteract(true);
        controller.ClearReInputs();
        controller.EnableSpriteRenderer();
        EquipWeapon.Instance.ExitAttackAnimation();
    }

    public void OnFixedUpdate()
    {
        // 受击
        if (controller.CheckHurtAll(false)) return;

        /* 分为三部分 */
        switch (controller.attackStep)
        {
            case 1:
                // 进行转向
                controller.CheckFaceDirection();
                // 进行冲刺
                if (controller.CheckRush()) return;
                // 进行切换角色
                if (controller.CheckAltChar()) return;
                if (controller.CheckAltCharAttack()) return;
                // 忽略按键
                controller.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
                controller.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
                controller.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
                controller.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);
                break;
            case 2:
                // 预输入
                controller.ReInputRush();
                controller.ReInputAltChar();
                controller.ReInputAttackNormal();
                controller.ReInputAttackUp();
                controller.ReInputAttackDown();
                controller.ReInputAltAttack();
                // 忽略按键 
                break;
            case 3:
                EquipWeapon.Instance.StartAttackInterval();
                // 进行转向
                controller.CheckFaceDirection();
                controller.RescueReInput();
                if (controller.CheckSuperAttackOver()) return;
                // 进行冲刺
                if (controller.CheckRush()) return;
                // 进行切换角色
                if (controller.CheckXvAttck()) return;
                if (controller.CheckAltChar()) return;
                if (controller.CheckAltCharAttack()) return;
                // 武器
                if (controller.CheckExecuteEnemy()) return;
                if (controller.CheckAttackNormal()) return;
                if (controller.CheckAttackUp()) return;
                if (controller.CheckAttackDown()) return;
                if (controller.CheckSpecialAttack()) return;
                if (controller.CheckSwitchWeapon()) return;
                break;
            default: break;
        }


        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
    }

    public void OnUpdate() { }
}



public class PlayerAltCharSuperState : IState
{
    PlayerController controller;
    public PlayerAltCharSuperState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetInSuperState(true);
        controller.SetCanInteract(false);
        controller.SetAttackEndTrue(false);
        //controller.SetInvulnerable();

        controller.EnableSpriteRenderer(false);
        EquipWeapon.Instance.AltChar(!controller.IsMortis);
    }

    public void OnExit()
    {
        controller.SetInSuperState(false);
        controller.SetCanInteract(true);
        //controller.SetInvulnerableFalse();

        controller.ClearReInputs();
        controller.EnableSpriteRenderer();
        EquipWeapon.Instance.ExitAltChar();
    }

    public void OnFixedUpdate()
    {
        // 受击
        if (controller.CheckHurtAll(false)) return;

        // 进行转向
        controller.CheckFaceDirection();

        /* 分为三部分 */
        switch (controller.attackStep)
        {
            case 1:
                // 忽略按键
                controller.IgnoreInput(ref InputController.Instance.RushButtonDown);
                controller.IgnoreInput(ref InputController.Instance.AltCharButtonDown);
                controller.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
                controller.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
                controller.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
                controller.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);
                break;
            case 2:
                // 预输入
                controller.ReInputRush();
                controller.ReInputAltChar();
                controller.ReInputAttackNormal();
                controller.ReInputAttackUp();
                controller.ReInputAttackDown();
                controller.ReInputAltAttack();
                // 忽略按键 
                break;
            case 3:
                controller.RescueReInput();
                if (controller.CheckSuperAttackOver()) return;
                // 进行冲刺
                if (controller.CheckRush()) return;
                // 进行切换角色
                if (controller.CheckAltChar()) return;
                // 武器
                if (controller.CheckXvAttck()) return;
                if (controller.CheckExecuteEnemy()) return;
                if (controller.CheckAttackNormal()) return;
                if (controller.CheckAttackUp()) return;
                if (controller.CheckAttackDown()) return;
                if (controller.CheckSpecialAttack()) return;
                if (controller.CheckSwitchWeapon()) return;
                break;
            default: break;
        }


        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
    }

    public void OnUpdate() { }
}

