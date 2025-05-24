using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public enum EEnemyStateType
{
    Idle, Attack, Collapsed, Executed
}

public class EnemyIdleState : IState
{
    protected FSM fsm;
    public EnemyIdleState(FSM fsm)
    {
        this.fsm = fsm;
    }
    public void OnEnter()
    {
        fsm.PlayIdleAnimation();

        fsm.SetExecuteNormalActive(true);
    }

    public void OnExit()
    {
        fsm.SetExecuteNormalActive(false);
    }

    public void OnFixedUpdate()
    {
        fsm.CheckHurt();
        fsm.CheckKnockedBack();
        if (fsm.CheckCollapsed()) return;
        if(fsm.CheckExecuted()) return;

        fsm.DoIdle();
        if (fsm.CheckAttackInterval()) return;
    }

    public void OnUpdate() { }
}

public class EnemyAttackState : IState
{
    protected FSM fsm;
    public EnemyAttackState(FSM fsm)
    {
        this.fsm = fsm;
    }
    public void OnEnter()
    {
        fsm.SetVelocityZero();
        fsm.PlayAttackAnimation();
    }

    public void OnExit() { }

    public void OnFixedUpdate()
    {
        fsm.CheckHurt();
        fsm.CheckKnockedBack();
        if (fsm.CheckCollapsed()) return;
        if (fsm.CheckParried()) return;
        if (fsm.CheckExecuted()) return;

        fsm.DoIdle();
        if (fsm.CheckAttackOver()) return;
    }

    public void OnUpdate() { }
}

public class EnemyCollapsedState : IState
{
    protected FSM fsm;
    float timeCounter;

    public EnemyCollapsedState(FSM fsm)
    {
        this.fsm = fsm;
    }
    public void OnEnter()
    {
        timeCounter = 0;
        fsm.PlayCollapsedAnimation();
        fsm.SetExecuteCollapsedActive(true);
    }
    public void OnExit()
    {
        fsm.RecoverPoiseFromCollapsed();  // ª÷∏¥»Õ–‘
        fsm.SetExecuteCollapsedActive(false);
    }

    public void OnFixedUpdate()
    {
        if (fsm.CheckExecuted()) return;
        fsm.CheckHurt();
        fsm.CheckKnockedBack(false);
        if (fsm.CheckCollapsed(false)) return;

        fsm.DoIdle();
        if (fsm.CheckCollapsedOver(ref timeCounter)) return;
    }

    public void OnUpdate() { }
}
public class EnemyExecutedState : IState
{
    protected FSM fsm;

    public EnemyExecutedState(FSM fsm)
    {
        this.fsm = fsm;
    }
    public void OnEnter()
    {
        fsm.SetVelocityZero();
        fsm.SetInvulnerable();
        fsm.CheckExecutedAnimation();
    }
    public void OnExit()
    {
        fsm.SetInvulnerableFalse();
        fsm.RecoverPoiseFromCollapsed();  // ª÷∏¥»Õ–‘
    }

    public void OnFixedUpdate()
    {
        if (fsm.CheckExecuted()) return;
        fsm.CheckHurt();
        fsm.CheckKnockedBack(false);
        if (fsm.CheckCollapsed(false)) return;

        if (fsm.CheckExecutedOver()) return;
    }

    public void OnUpdate() { }
}
