using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum e_PlayerStateType
{
    Default = 0,
    Ground, Air, Float, Ladder, Zipline, Interact, Item, Magic, Wall, JumpWall, Rush, Collapsed,
    Guitar,
    AttackRelease, AttackSpecial, Execute, AltChar, AltCharAttack, XvAttack,
    Dead, WakeUp
}

public interface IState
{
    void OnEnter();
    void OnUpdate();
    void OnFixedUpdate();
    void OnExit();
}

public class PlayerDefaultState : IState
{
    PlayerController controller;
    public PlayerDefaultState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        // Float
        if (controller.CheckFloat()) return;
        // Interact
        // Ladder
        // Zipline


        // Ground
        if (controller.CheckLand()) return;
        // Air
        if (controller.CheckLeaveGround()) return;
    }

    public void OnExit()
    {
    }

    public void OnFixedUpdate()
    {
        // Ground
        if (controller.CheckLand()) return;
        // Air
        if (controller.CheckLeaveGround()) return;
    }

    public void OnUpdate()
    {
    }
}

public class PlayerGroundState : IState
{
    PlayerController controller;
    float lookVerticalCd = 0.5f;
    float lookVerticalCounter;
    public PlayerGroundState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.ResetCanJumpAir();
        controller.ResetCanRush();
        controller.SetGravity();
        if (!controller.inSuperState) controller.SetCanInteract(true);

        lookVerticalCounter = 0;
    }

    public void OnExit()
    {
        CameraFollowController.Instance.ResetOffset();
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        if (!controller.inSuperState)
        {
            if (controller.CheckHurtAll()) return;
        }

        // 上下看
        if (lookVerticalCounter <= lookVerticalCd)
        {
            lookVerticalCounter += Time.fixedDeltaTime;
        }
        else
        {
            controller.CheckLookVertical();
        }

        // 进行移动、转向
        if (!controller.inSuperState) controller.CheckFaceDirection();
        controller.CheckMoveNormal();
        // 进行跳跃
        if (controller.CheckJumpNormal()) return;
        // 进行冲刺
        if (!controller.inSuperState)
        {
            if (controller.CheckRush()) return;
        }

        // 进行互动
        if (controller.CheckInteract()) return;
        controller.CheckSwitchInteract();
        // 使用道具
        if (controller.CheckUseItem(false)) return;
        controller.CheckSwitchItem();
        // 魔法
        if (controller.CheckMagic(false)) return;
        // 弹奏
        if (controller.CheckPlayGuitar()) return;

        if (!controller.inSuperState)
        {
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
        }


        controller.SetGravity(); // 控制重力

        if (controller.CheckLeaveGround()) // 检测脚底
        {
            controller.ResetCoyoteTime();
            return;
        }
        // 动画
        controller.CheckMoveAnimation();

        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
    }

    public void OnUpdate() { }
}

public class PlayerAirState : IState
{
    PlayerController controller;
    public PlayerAirState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetGravity();

        //GameManager.Instance.SavePlayerPos();
    }

    public void OnExit() { }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间
        controller.CheckCanInteract(); // 能否互动

        // 受击
        if (!controller.inSuperState)
        {
            if (controller.CheckHurtAll()) return;
        }

        // 进行移动、转向
        if (!controller.inSuperState) controller.CheckFaceDirection();
        controller.CheckMoveNormal(true);
        // 土狼时间 或者 二段跳
        if (!controller.CheckCoyoteTime())
        {
            controller.CheckJumpAir();
        }
        // 进行普通跳跃
        controller.CheckJumpNormalPress();
        // 进行爬墙
        if (controller.CheckEnterWallSlide()) return;
        // 进行冲刺
        if (!controller.inSuperState)
        {
            if (controller.CheckRush()) return;
        }
        // 进行互动
        if (controller.CheckInteract()) return;
        // 使用道具
        if (controller.CheckUseItem(true)) return;
        controller.CheckSwitchItem();
        // 魔法
        if (controller.CheckMagic(true)) return;

        if (!controller.inSuperState)
        {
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
        }

        controller.SetGravity(); // 控制重力
        controller.CheckMaxVelocityVertical();

        if (controller.CheckLand()) return; // 检测脚底
        if (controller.CheckFloat(true)) return;  // 检测漂浮


        // 动画
        controller.CheckAirAnimation();

        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
    }

    public void OnUpdate()
    {
    }
}

public class PlayerRushState : IState
{
    PlayerController controller;
    public PlayerRushState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetGravity(0);
        controller.ResetRushTimer();
        controller.SetCanInteract(false);
        controller.SetCoyoteTimeOver();

        // 受击
        if (!controller.inSuperState)
        {
            if (controller.CheckHurtAll()) return;
        }

        //转向
        controller.ResetRushDirection();
        if (!controller.CheckFromWall())
        {
            controller.CheckFaceDirection();
            controller.CheckRushDirection();
        }
        else controller.CheckRushDirection(true);

        controller.PlayRushAnimation();

        if (!controller.IsMortis)
        {
            controller.SetSlideCollision();
        }
        else
        {
            controller.SetInvulnerable();
        }

        //GameManager.Instance.SavePlayerPos();
    }

    public void OnExit()
    {
        controller.RescueReInput();
        controller.SetGravity();
        controller.SetVelocityZero();

        if (!controller.IsMortis)
        {
            controller.SetSlideCollision(false);
        }
        else
        {
            controller.SetInvulnerableFalse();
        }
    }

    public void OnFixedUpdate()
    {
        //controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        /*// 受击
        controller.CheckHurt();
        controller.CheckKnockedBack(false);
        if (controller.CheckCollapsed()) return;*/

        if (controller.CheckRushOver()) return;
        controller.Rush();
        // 切换道具
        controller.CheckSwitchItem();

        // 预输入
        controller.ReInputAltChar();
        controller.ReInputAttackNormal();
        controller.ReInputAttackUp();
        controller.ReInputAttackDown();
        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.RushButtonDown);
        //controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);
    }

    public void OnUpdate()
    {
    }
}


public class PlayerItemState : IState
{
    PlayerController controller;
    public PlayerItemState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        controller.SetCoyoteTimeOver();
        // controller.SetFreezePos();
        controller.ResetAttackGravity();
        controller.ResetAttackVelocity();
        controller.SetVelocityEnterAttack();

        controller.EnableSpriteRenderer(false);
        EquipItem.Instance.PlayItemAnimation();
    }

    public void OnExit()
    {
        controller.SetFreezePos(false);
        controller.EnableSpriteRenderer();
        EquipItem.Instance.EndItemAnimation();
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        if (controller.CheckHurtAll(false)) return;


        // 检查float速度
        controller.CheckVelocityAttackFloat();
        // 位移
        controller.SetGravityAttack();
        controller.SetVelocityAttack();

        // 动画结束
        if (controller.CheckUseItemEnd()) return;

        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.RushButtonDown);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.LastItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.NextItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.AltCharButtonDown);

        controller.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);
    }

    public void OnUpdate()
    {
    }
}

public class PlayerMagicState : IState
{
    PlayerController controller;
    public PlayerMagicState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        controller.SetCoyoteTimeOver();
        // controller.SetFreezePos();
        controller.ResetAttackGravity();
        controller.ResetAttackVelocity();
        controller.SetVelocityEnterAttack();

        controller.EnableSpriteRenderer(false);
        EquipMagic.Instance.PlayMagicAnimation(controller.IsOnGround());
    }

    public void OnExit()
    {
        controller.SetFreezePos(false);
        controller.EnableSpriteRenderer();
        EquipMagic.Instance.EndMagicAnimation();
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        if (controller.CheckHurtAll(false))
        {
            UIMagicDialogController.Instance.StopChanting();
            return;
        }


        // 检查float速度
        controller.CheckVelocityAttackFloat();
        // 位移
        controller.SetGravityAttack();
        controller.SetVelocityAttack();

        // 切换角色 | 获取关键道具后可切换，并加强魔法威力
        // …… todo

        // 检查结束
        if (controller.CheckMagicEnd()) return;

        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.RushButtonDown);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.LastItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.NextItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.AltCharButtonDown);

        controller.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);
    }

    public void OnUpdate()
    {
    }
}

public class PlayerInteractState : IState
{
    PlayerController controller;
    public PlayerInteractState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        UIInteractMark.Instance.HideEnterInteract();

        // 来自交互对象
        controller.CurrentInteracting.OnInteractEnter();
    }

    public void OnExit()
    {
        // 来自交互对象
        controller.CurrentInteracting.OnInteractExit();

        controller.ResetCurrentInteracting();
        UIInteractMark.Instance.ShowExitInteract();
    }

    public void OnFixedUpdate()
    {
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        if (controller.CheckHurtAll(false)) return;

        // 来自交互对象
        if (controller.CurrentInteracting.OnInteractFixedUpdate()) return;

        // 切换道具
        controller.CheckSwitchItem();
        // 魔法
        // controller.CheckMagic(true);


        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.RushButtonDown);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.AltCharButtonDown);

        controller.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);
    }

    public void OnUpdate() { }
}


public class PlayerLadderState : IState
{
    PlayerController controller;
    public PlayerLadderState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.ResetCanJumpAir();
        controller.ResetCanRush();
    }

    public void OnExit()
    {
        controller.SetGravity();
        controller.ResetLadderCanInteract();
        controller.ResetPlayerLayer();
        controller.ResetCurrentLadder();
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间
        controller.CheckCanInteract(); // 能否互动

        // 受击
        if (controller.CheckHurtAll(false)) return;

        // 进行跳跃
        if (controller.CheckJumpNormal()) return;
        // 进行冲刺
        if (controller.CheckRush()) return;
        // 进行互动
        if (controller.CheckInteract()) return;
        controller.CheckSwitchInteract();
        // 切换道具
        controller.CheckSwitchItem();
        // 武器
        if (controller.CheckXvAttck()) return;
        if (controller.CheckAttackNormal()) return;
        if (controller.CheckAttackUp()) return;
        if (controller.CheckAttackDown()) return;
        if (controller.CheckSpecialAttack()) return;
        if (controller.CheckSwitchWeapon()) return;

        //转向
        controller.CheckFaceDirection();
        // 在梯子上移动，并检测是否到达边界离开
        if (controller.CheckMoveLadder()) return;


        // 动画
        controller.CheckLadderAnimation();

        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.AltCharButtonDown);
    }

    public void OnUpdate() { }
}


public class PlayerZiplineState : IState
{
    PlayerController controller;
    public PlayerZiplineState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        controller.ResetCanJumpAir();
        controller.ResetCanRush();

        // 动画
        controller.PlayZipLineMoveAnimation();
    }

    public void OnExit()
    {
        controller.SetGravity();
        controller.ResetZiplineCanInteract();
        controller.ResetPlayerLayer();
        controller.ResetCurrentZipline();
    }

    public void OnFixedUpdate()
    {
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        if (controller.CheckHurtAll(false)) return;

        // 进行跳跃
        if (controller.CheckJumpNormal()) return;
        // 切换道具
        controller.CheckSwitchItem();

        // 在滑索上移动，并检测是否到达边界离开
        if (controller.CheckZiplineEdge()) return;
        controller.MoveZipline();

        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.RushButtonDown);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.AltCharButtonDown);

        controller.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);
    }

    public void OnUpdate() { }
}


public class PlayerFloatState : IState
{
    PlayerController controller;
    public PlayerFloatState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        if (!controller.inSuperState) controller.SetCanInteract(true);
        controller.SetFloatTrue();
        controller.SetGravity(0);
        controller.ResetCanJumpAir();
        controller.ResetCanRush();
        controller.ResetPlayerLayer(); // 与isfoating绑定
        controller.SetCoyoteTimeOver();

        // 动画，如果漂浮有区分idle/move，将此函数放到update
        controller.CheckFloatAnimation();
    }

    public void OnExit()
    {
        controller.ResetPlayerLayer(); // 与isfoating绑定
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间
        // controller.CheckCanInteract(); // 能否互动

        // 受击
        if (!controller.inSuperState)
        {
            if (controller.CheckHurtAll()) return;
        }

        // 进行移动、转向
        if (!controller.inSuperState) controller.CheckFaceDirection();
        controller.CheckMoveFloat();
        // 二段跳
        if (controller.CheckJumpAir()) return;
        // 进行冲刺
        if (!controller.inSuperState)
        {
            if (controller.CheckRush()) return;
        }
        // 进行互动
        if (controller.CheckInteract()) return;
        controller.CheckSwitchInteract();
        // 使用道具
        if (controller.CheckUseItem(false)) return;
        controller.CheckSwitchItem();
        // 魔法
        if (controller.CheckMagic(false)) return;
        // 弹奏
        if (controller.CheckPlayGuitar()) return;

        if (!controller.inSuperState)
        {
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
        }

        // 动画
        //controller.CheckFloatAnimation();

        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
    }

    public void OnUpdate() { }
}


public class PlayerCollapsedState : IState
{
    PlayerController controller;
    public PlayerCollapsedState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        controller.SetCoyoteTimeOver();

        controller.SetGravityCollapsed();

        /* 面向攻击方向？ */

        controller.PlayCollapsedAnimation();
    }

    public void OnExit()
    {
        controller.RescueReInput();
        controller.RecoverPoiseFromCollapsed();  // 恢复韧性
    }

    public void OnFixedUpdate()
    {
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        if (controller.CheckCollapsedOver()) return;
        controller.CheckCollapsedVelocity();
        // 受击
        if (controller.CheckHurtAll(false, false)) return;

        // 切换道具
        controller.CheckSwitchItem();

        // 预输入
        controller.ReInputRush();
        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.RushButtonDown);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.AltCharButtonDown);

        controller.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);
    }

    public void OnUpdate() { }
}


public class PlayerWallState : IState
{
    PlayerController controller;
    public PlayerWallState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.ResetCanJumpAir();
        controller.ResetCanRush();
        controller.SetCanInteract(false);
        controller.SetCoyoteTimeOver();

        controller.PlayWallSlideAnimation();
    }

    public void OnExit()
    {
        controller.ResetCoyoteTime();
    }

    public void OnFixedUpdate()
    {
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        if (controller.CheckHurtAll(false)) return;

        // 反向跳跃
        if (controller.CheckJumpFromWall()) return;
        // 反向冲刺
        if (controller.CheckRush())
        {
            controller.ReverseFaceDirection();
            return;
        }
        // 自然离开
        if (controller.CheckExitWallSlide()) return;
        // 切换道具
        controller.CheckSwitchItem();
        // 进行切换角色
        if (controller.CheckXvAttck()) return;
        if (controller.CheckAltChar()) return;
        if (controller.CheckAltCharAttack()) return;
        // 武器
        if (controller.CheckAttackNormal()) return;
        if (controller.CheckAttackUp()) return;
        if (controller.CheckAttackDown()) return;
        if (controller.CheckSpecialAttack())
        {
            controller.ReverseFaceDirection();
            return;
        }
        if (controller.CheckSwitchWeapon())
        {
            controller.ReverseFaceDirection();
            return;
        }

        controller.WallSlide();

        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
    }

    public void OnUpdate()
    {
    }
}

public class PlayerJumpWallState : IState
{
    PlayerController controller;
    public PlayerJumpWallState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetGravity();
        controller.PlayJumpNormalAnimation();
    }

    public void OnExit() { }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        // 受击
        if (controller.CheckHurtAll()) return;

        // 进行普通跳跃
        controller.CheckJumpNormalPress();
        // 水平移动
        controller.JumpWallHorizontal();
        // 计时
        if (controller.CheckExitJumpWall()) return;
        // 切换道具 + 使用
        if (controller.CheckUseItem(false)) return;
        controller.CheckSwitchItem();
        // 魔法
        if (controller.CheckMagic(true)) return;
        // 进行切换角色
        if (controller.CheckXvAttck()) return;
        if (controller.CheckAltChar()) return;
        if (controller.CheckAltCharAttack()) return;
        // 武器
        if (controller.CheckAttackNormal()) return;
        if (controller.CheckAttackUp()) return;
        if (controller.CheckAttackDown()) return;
        if (controller.CheckSpecialAttack()) return;
        if (controller.CheckSwitchWeapon()) return;

        // 动画
        controller.CheckAirAnimation();

        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.RushButtonDown);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        //controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
    }

    public void OnUpdate()
    {
    }
}


public class PlayerAttackState : IState
{
    PlayerController controller;
    bool recoiled;
    public PlayerAttackState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        controller.SetCoyoteTimeOver();
        controller.SetAttackEndTrue(false);
        controller.SetVelocityEnterAttack();

        controller.EnableSpriteRenderer(false);
        EquipWeapon.Instance.Attack();

        recoiled = false;
    }

    public void OnExit()
    {
        //controller.SetGravity();
        controller.ResetAttackGravity();
        controller.ResetAttackVelocity();
        controller.ClearReInputs();
        controller.EnableSpriteRenderer();
        EquipWeapon.Instance.ExitAttackAnimation();
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        if (controller.CheckHurtAll()) return;
        // 切换道具
        controller.CheckSwitchItem();


        if (controller.GetCanNotMove()) recoiled = true;

        if (!recoiled)
        {
            // 检查float速度
            controller.CheckVelocityAttackFloat();
            // 攻击位移
            controller.SetGravityAttack();
            controller.SetVelocityAttack();
        }

        // 进行普通跳跃
        controller.CheckJumpNormalPress();

        /* 分为三部分 */
        switch (controller.attackStep)
        {
            case 1:
                // 进行转向
                controller.CheckFaceDirection();
                // 进行跳跃
                if (controller.CheckJumpNormalOrAir()) return;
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
                controller.ReInputJump();
                controller.ReInputRush();
                controller.ReInputAltChar();
                controller.ReInputAttackNormal();
                controller.ReInputAttackUp();
                controller.ReInputAttackDown();
                controller.ReInputAltAttack();
                // 忽略按键 
                //controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
                break;
            case 3:
                EquipWeapon.Instance.StartAttackInterval();
                controller.RescueReInput();
                // 进行跳跃
                if (controller.CheckJumpNormalOrAir()) return;
                // 进行冲刺
                if (controller.CheckRush()) return;
                // 进行切换角色
                if (controller.CheckXvAttck()) return;
                if (controller.CheckAltChar()) return;
                if (controller.CheckAltCharAttack()) return;
                // 武器
                if (controller.CheckAttackNormal()) return;
                if (controller.CheckAttackUp()) return;
                if (controller.CheckAttackDown()) return;
                if (controller.CheckSpecialAttack()) return;
                if (controller.CheckSwitchWeapon()) return;
                if (controller.CheckAttackOver()) return;
                break;
            default: break;
        }

        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
    }

    public void OnUpdate() { }
}


public class PlayerAltCharState : IState
{
    PlayerController controller;
    bool recoiled;
    public PlayerAltCharState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        controller.SetCoyoteTimeOver();
        controller.SetAttackEndTrue(false);
        controller.SetVelocityEnterAttack();
        controller.SetAltInvulnerable();
        // 进行转向
        controller.CheckFaceDirection();

        controller.EnableSpriteRenderer(false);
        EquipWeapon.Instance.AltChar(!controller.IsMortis);
        //controller.ResetAltCharAttack();

        recoiled = false;
    }

    public void OnExit()
    {
        controller.ResetAttackGravity();
        controller.ResetAttackVelocity();
        controller.ClearReInputs();
        controller.EnableSpriteRenderer();
        EquipWeapon.Instance.ExitAltChar();
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        if (controller.CheckHurtAll()) return;
        // 切换道具
        controller.CheckSwitchItem();

        if (controller.GetCanNotMove()) recoiled = true;

        if (!recoiled)
        {
            // 检查float速度
            controller.CheckVelocityAttackFloat();
            // 攻击位移
            controller.SetGravityAttack();
            controller.SetVelocityAttack();
        }

        // 进行普通跳跃
        controller.CheckJumpNormalPress();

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
                if (controller.CheckAltChar()) return;
                // 预输入
                controller.ReInputRush();
                //controller.ReInputAltChar();
                controller.ReInputAttackNormal();
                controller.ReInputAttackUp();
                controller.ReInputAttackDown();
                controller.ReInputAltAttack();
                // 忽略按键 
                controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
                break;
            case 3:
                controller.RescueReInput();
                // 进行跳跃
                if (controller.CheckJumpNormalOrAir()) return;
                // 进行冲刺
                if (controller.CheckRush()) return;
                // 进行切换角色
                if (controller.CheckXvAttck()) return;
                if (controller.CheckAltChar()) return;
                if (controller.CheckAltCharAttack()) return;
                // 武器
                if (controller.CheckAttackNormal()) return;
                if (controller.CheckAttackUp()) return;
                if (controller.CheckAttackDown()) return;
                if (controller.CheckSpecialAttack()) return;
                if (controller.CheckSwitchWeapon()) return;
                if (controller.CheckAttackOver()) return;
                break;
            default: break;
        }


        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
    }

    public void OnUpdate() { }
}

public class PlayerAltCharAttackState : IState
{
    PlayerController controller;
    public PlayerAltCharAttackState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        controller.SetCoyoteTimeOver();
        controller.SetAttackEndTrue(false);
        controller.SetVelocityEnterAttack();

        controller.SetInvulnerable();

        // 进行转向
        controller.CheckFaceDirection();

        controller.EnableSpriteRenderer(false);
        EquipWeapon.Instance.AltCharAttack(!controller.IsMortis);
    }

    public void OnExit()
    {
        controller.SetInvulnerableFalse();
        controller.ResetAttackGravity();
        controller.ResetAttackVelocity();

        controller.ClearReInputs();
        controller.EnableSpriteRenderer();
        EquipWeapon.Instance.ExitAltCharAttack();
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd

        // 受击
        if (controller.CheckHurtAll()) return;
        // 切换道具
        controller.CheckSwitchItem();

        // 检查float速度
        controller.CheckVelocityAttackFloat();
        // 攻击位移
        controller.SetGravityAttack();
        controller.SetVelocityAttack();
        // 进行普通跳跃
        controller.CheckJumpNormalPress();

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
                //controller.ReInputAltChar();
                controller.ReInputAttackNormal();
                controller.ReInputAttackUp();
                controller.ReInputAttackDown();
                controller.ReInputAltAttack();
                // 忽略按键 
                controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
                break;
            case 3:
                controller.RescueReInput();
                // 进行跳跃
                if (controller.CheckJumpNormalOrAir()) return;
                // 进行冲刺
                if (controller.CheckRush()) return;
                // 进行切换角色
                if (controller.CheckXvAttck()) return;
                if (controller.CheckAltChar()) return;
                //if (controller.CheckAltCharAttack()) return;
                // 武器
                if (controller.CheckAttackNormal()) return;
                if (controller.CheckAttackUp()) return;
                if (controller.CheckAttackDown()) return;
                if (controller.CheckSpecialAttack()) return;
                if (controller.CheckSwitchWeapon()) return;
                if (controller.CheckAttackOver()) return;
                break;
            default: break;
        }


        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
    }

    public void OnUpdate() { }
}

public class XvAttackState : IState
{
    PlayerController controller;
    public XvAttackState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        controller.SetCoyoteTimeOver();
        controller.SetAttackEndTrue(false);
        controller.SetVelocityEnterAttack();

        controller.EnableSpriteRenderer(false);
        EquipWeapon.Instance.XvAttack();
    }

    public void OnExit()
    {
        controller.ResetAttackGravity();
        controller.ResetAttackVelocity();
        controller.ClearReInputs();
        controller.EnableSpriteRenderer();
        EquipWeapon.Instance.ExitGuitarAttack();
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        if (controller.CheckHurtAll()) return;
        // 切换道具
        controller.CheckSwitchItem();

        // 检查float速度
        controller.CheckVelocityAttackFloat();
        // 攻击位移
        controller.SetGravityAttack();
        controller.SetVelocityAttack();
        // 进行普通跳跃
        controller.CheckJumpNormalPress();

        /* 分为三部分 */
        switch (controller.attackStep)
        {
            case 1:
                // 进行转向
                controller.CheckFaceDirection();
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
                //controller.ReInputAltChar();
                controller.ReInputAttackNormal();
                controller.ReInputAttackUp();
                controller.ReInputAttackDown();
                controller.ReInputAltAttack();
                // 忽略按键 
                controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
                break;
            case 3:
                controller.RescueReInput();
                // 进行跳跃
                if (controller.CheckJumpNormalOrAir()) return;
                // 进行冲刺
                if (controller.CheckRush()) return;
                // 进行切换角色
                if (controller.CheckXvAttck()) return;
                if (controller.CheckAltChar()) return;
                //if (controller.CheckAltCharAttack()) return;
                // 武器
                if (controller.CheckAttackNormal()) return;
                if (controller.CheckAttackUp()) return;
                if (controller.CheckAttackDown()) return;
                if (controller.CheckSpecialAttack()) return;
                if (controller.CheckSwitchWeapon()) return;
                if (controller.CheckAttackOver()) return;
                break;
            default: break;
        }


        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
    }

    public void OnUpdate() { }
}
public class PlayerAttackSpecialState : IState
{
    PlayerController controller;
    public PlayerAttackSpecialState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        controller.SetCoyoteTimeOver();
        controller.SetAttackEndTrue(false);
        controller.SetVelocityEnterAttack();
        //转向
        if (!controller.CheckFromWall()) controller.CheckFaceDirection();

        controller.EnableSpriteRenderer(false);
        EquipWeapon.Instance.SpecialAttack();
    }

    public void OnExit()
    {
        //controller.SetGravity();
        controller.ResetAttackGravity();
        controller.ResetAttackVelocity();
        controller.ClearReInputs();
        controller.EnableSpriteRenderer();
        EquipWeapon.Instance.ExitSpecialAttack();
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        // if (controller.CheckHurtAll()) return;

        // 切换道具
        controller.CheckSwitchItem();

        // 检查float速度
        controller.CheckVelocityAttackFloat();
        // 攻击位移
        controller.SetGravityAttack();
        controller.SetVelocityAttack();
        // 进行普通跳跃
        controller.CheckJumpNormalPress();

        /* special attack */
        if (EquipWeapon.Instance.OnSAtkFixedUpdate())
        {
            controller.CheckSpecialAttackNextState();
            return;
        }

        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.RushButtonDown);
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AltCharButtonDown);
    }

    public void OnUpdate() { }
}


public class PlayerExecuteState : IState
{
    PlayerController controller;
    public PlayerExecuteState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        controller.SetCoyoteTimeOver();
        controller.SetAttackEndTrue(false);
        controller.SetVelocityEnterAttack();
        controller.SetInvulnerable();

        controller.EnableSpriteRenderer(false);
        EquipWeapon.Instance.Execute();
    }

    public void OnExit()
    {
        controller.SetInvulnerableFalse();
        controller.ResetAttackGravity();
        controller.ResetAttackVelocity();

        controller.EnableSpriteRenderer();
        EquipWeapon.Instance.ExitExecute();
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        /* // 受击
         controller.CheckHurt();
         controller.CheckKnockedBack(false);
         if (controller.CheckCollapsed(false)) return;*/

        // 切换道具
        controller.CheckSwitchItem();

        // 检查float速度
        controller.CheckVelocityAttackFloat();
        // 攻击位移
        controller.SetGravityAttack();
        controller.SetVelocityAttack();

        if (controller.CheckAttackOver()) return;


        // 忽略按键
        controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.RushButtonDown);
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);
        controller.IgnoreInput(ref InputController.Instance.GuitarButtonDown);
        controller.IgnoreInput(ref InputController.Instance.MusicBursts);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AltCharButtonDown);

        controller.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);
    }

    public void OnUpdate() { }
}


public class PlayerGuitarState : IState
{
    PlayerController controller;
    bool playEndAnimation;
    public PlayerGuitarState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCoyoteTimeOver();
        controller.SetVelocityZero();
        controller.SetCanInteract(false);
        controller.SetGravity();

        controller.EnableSpriteRenderer(false);
        GuitarOto.Instance.PlayGuitarAnimation();

        playEndAnimation = false;
    }

    public void OnExit()
    {
        GuitarOto.Instance.ExitGuitar(playEndAnimation);
        UIMagicDialogController.Instance.StopChanting();
    }

    public void OnFixedUpdate()
    {
        controller.CheckClearIgnorePlatforms(); // 检测清空忽略平台
        controller.CheckRushCD(); // 冲刺cd
        controller.CheckCanAltCharAttack(); // 切换反击时间

        // 受击
        if (controller.CheckHurtAll(false)) return;
        controller.SetVelocityZero();

        // 进行跳跃
        if (controller.CheckJumpNormal()) return;
        // 进行冲刺
        if (!controller.inSuperState)
        {
            if (controller.CheckRush()) return;
        }

        // 弹奏
        // GuitarOto.Instance.CheckPlayOto();

        // 切换道具
        controller.CheckSwitchItem();
        // 魔法
        //controller.CheckMagic(true,true);

        if (controller.CheckXvAttck(true)) return;
        if (controller.CheckPlayGuitarOver(ref playEndAnimation)) return;

        // 忽略按键
        //controller.IgnoreInput(ref InputController.Instance.JumpButtonDown);
        //controller.IgnoreInput(ref InputController.Instance.RushButtonDown);
        controller.IgnoreInput(ref InputController.Instance.InteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.SwitchInteractButtonDown);
        controller.IgnoreInput(ref InputController.Instance.UseItemButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AltCharButtonDown);

        controller.IgnoreInput(ref InputController.Instance.MagicButtonDowns);  // 不能使用魔法
        //controller.IgnoreInput(ref InputController.Instance.AttackNormalButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackUpButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AttackDownButtonDown);
        controller.IgnoreInput(ref InputController.Instance.AltAttackButtonDown);
    }

    public void OnUpdate()
    {
        GuitarOto.Instance.CheckPlayOto();
        GuitarOto.Instance.CheckBreakMusic();
        GuitarOto.Instance.CheckBurstMusic();
    }
}



public class PlayerDeadState : IState
{
    PlayerController controller;
    public PlayerDeadState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);
        //controller.SetCoyoteTimeOver();

        controller.SetGravity(0);
        controller.SetVelocityZero();

        controller.SetInvulnerable();

        controller.PlayDeadAnimation();

        /* 禁用输入 */
        InputController.Instance.InactivateInput();
        GameManager.Instance.OnDead();
    }

    public void OnExit()
    {
    }

    public void OnFixedUpdate()
    {
        //controller.CheckDeadVelocity();
        /* 检测复活 */
        if (controller.CheckDeadOver()) return;
    }

    public void OnUpdate() { }
}
public class PlayerWakeUpState : IState
{
    PlayerController controller;
    public PlayerWakeUpState(PlayerController controller)
    {
        this.controller = controller;
    }

    public void OnEnter()
    {
        controller.SetCanInteract(false);

        controller.SetGravity();
        controller.SetVelocityZero();

        controller.PlayWakeUpAnimation();

        /* 强制切换mtm */
        controller.AltChar(1);
    }

    public void OnExit()
    {
        controller.SetInvulnerableFalse();

        /* 启用角色输入 */
        InputController.Instance.SwitchCharInput();
    }

    public void OnFixedUpdate()
    {
        /* 检测动画结束 */
        if (controller.CheckAnimationEndToDefault("wake_up")) return;
    }

    public void OnUpdate() { }
}