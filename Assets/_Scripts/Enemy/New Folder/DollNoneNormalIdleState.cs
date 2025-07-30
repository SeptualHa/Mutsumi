using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DollNoneNormalIdleState : IState
{
    DollNoneNormalFSM fsm;
    public DollNoneNormalIdleState(DollNoneNormalFSM fsm)
    {
        this.fsm = fsm;
    }
    public void OnEnter()
    {
        fsm.PlayAnimation("idle");
    }

    public void OnExit()
    {
    }

    public void OnFixedUpdate()
    {
        fsm.CheckHurt();
        fsm.CheckKnockedBack();
        if (fsm.CheckCollapsed())
        {
            fsm.CheckHeavyHurted(false);
            return;
        }
        if (fsm.CheckHeavyHurted()) return;

        fsm.SetVelocityAfterKnocked();
    }

    public void OnUpdate() { }
}

public class DollNoneNormalHeavyHurtedState : IState
{
    TrainingDollFSM fsm;
    public DollNoneNormalHeavyHurtedState(TrainingDollFSM fsm)
    {
        this.fsm = fsm;
    }
    public void OnEnter()
    {
        fsm.PlayAnimation("heavyHurted", 0, 0);
    }

    public void OnExit()
    {
    }

    public void OnFixedUpdate()
    {
        fsm.CheckHurt();
        fsm.CheckKnockedBack();
        if (fsm.CheckCollapsed())
        {
            fsm.CheckHeavyHurted(false);
            return;
        }
        if (fsm.CheckHeavyHurted()) return;

        fsm.SetVelocityAfterKnocked();
        if (fsm.CheckAnimationEndToIdle()) return;
    }

    public void OnUpdate() { }
}
public class DollNoneNormalCollapsedState : IState
{
    DollNoneNormalFSM fsm;
    float timeCounter;
    public DollNoneNormalCollapsedState(DollNoneNormalFSM fsm)
    {
        this.fsm = fsm;
    }
    public void OnEnter()
    {
        timeCounter = 0;
        fsm.PlayAnimation("collapsed");
        fsm.executed.SetExecuteCollapsedActive(true);
    }

    public void OnExit()
    {
        fsm.RecoverPoiseFromCollapsed();  // ª÷∏¥»Õ–‘
        fsm.executed.SetExecuteCollapsedActive(false);
    }

    public void OnFixedUpdate()
    {
        if (fsm.CheckExecuted()) return;
        fsm.CheckHurt();
        fsm.CheckKnockedBack(false);
        fsm.CheckHeavyHurted(false);
        fsm.CheckCollapsed(false);

        fsm.SetVelocityAfterKnocked();
        if (fsm.CheckCollapsedOver(ref timeCounter)) return;
    }

    public void OnUpdate() { }
}

public class DollNoneNormalExecutedState : IState
{
    DollNoneNormalFSM fsm;
    public DollNoneNormalExecutedState(DollNoneNormalFSM fsm)
    {
        this.fsm = fsm;
    }
    public void OnEnter()
    {
        fsm.PlayAnimation("executed");
        fsm.executed.SetExecutedCollapsed(false);
        fsm.SetInvulnerable();
    }

    public void OnExit()
    {
        fsm.SetInvulnerableFalse();
        fsm.RecoverPoiseFromCollapsed();  // ª÷∏¥»Õ–‘
    }

    public void OnFixedUpdate()
    {
        fsm.CheckHurt();
        fsm.CheckKnockedBack(false);
        fsm.CheckHeavyHurted(false);
        fsm.CheckCollapsed(false);

        if (fsm.CheckAnimationEndToIdle()) return;
    }

    public void OnUpdate() { }
}
