using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainingDollIdleState : IState
{
    TrainingDollFSM fsm;
    public TrainingDollIdleState(TrainingDollFSM fsm)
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

public class TrainingDollHeavyHurtedState : IState
{
    TrainingDollFSM fsm;
    public TrainingDollHeavyHurtedState(TrainingDollFSM fsm)
    {
        this.fsm = fsm;
    }
    public void OnEnter()
    {
        fsm.PlayAnimation("heavyHurted",0,0);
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
public class TrainingDollCollapsedState : IState
{
    TrainingDollFSM fsm;
    float timeCounter;
    public TrainingDollCollapsedState(TrainingDollFSM fsm)
    {
        this.fsm = fsm;
    }
    public void OnEnter()
    {
        timeCounter = 0;
        fsm.PlayAnimation("collapsedEnter");
        // fsm.executed.SetExecuteCollapsedActive(true); 放到动画事件
    }

    public void OnExit()
    {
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
public class TrainingDollExitCollapsedState : IState
{
    TrainingDollFSM fsm;
    public TrainingDollExitCollapsedState(TrainingDollFSM fsm)
    {
        this.fsm = fsm;
    }
    public void OnEnter()
    {
        fsm.PlayAnimation("collapsedExit");
        fsm.RecoverPoiseFromCollapsed();  // 恢复韧性
    }

    public void OnExit()
    {
    }

    public void OnFixedUpdate()
    {
        fsm.CheckHurt();
        fsm.CheckKnockedBack(false);
        fsm.CheckHeavyHurted(false);
        fsm.CheckCollapsed(false);

        fsm.SetVelocityAfterKnocked();
        if (fsm.CheckAnimationEndToIdle()) return;
    }

    public void OnUpdate() { }
}

public class TrainingDollExecutedState : IState
{
    TrainingDollFSM fsm;
    public TrainingDollExecutedState(TrainingDollFSM fsm)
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
        fsm.RecoverPoiseFromCollapsed();  // 恢复韧性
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