using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockFSM : FSM
{
    /* parameter */
    [SerializeField] private float normalG;
    [SerializeField] private float attackInterval;
    [SerializeField] private float collapsedTime;

    [SerializeField] private ExecuteArea executeAreaNormal;
    [SerializeField] protected ExecuteArea executeAreaCollapsed;
    private PhysicsCheck physicsCheck;

    [SerializeField] private e_EnemyStateType currentState;
    private Dictionary<e_EnemyStateType, IState> enemyStates = new Dictionary<e_EnemyStateType, IState>();

    private float attackIntervalCounter;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        physicsCheck = GetComponent<PhysicsCheck>();
        lifeController = GetComponent<LifeController>();

        enemyStates.Add(e_EnemyStateType.Idle, new EnemyIdleState(this));
        enemyStates.Add(e_EnemyStateType.Attack, new EnemyAttackState(this));
        enemyStates.Add(e_EnemyStateType.Collapsed, new EnemyCollapsedState(this));
        enemyStates.Add(e_EnemyStateType.Executed, new EnemyExecutedState(this));
    }

    private void OnEnable()
    {
        InitiateState();
    }

    private void FixedUpdate()
    {
        enemyStates[currentState].OnFixedUpdate();
    }

    void InitiateState()
    {
        currentState = e_EnemyStateType.Idle;
        enemyStates[currentState].OnEnter();
    }

    public void SwitchState(e_EnemyStateType state)
    {
        enemyStates[currentState].OnExit();
        currentState = state;
        enemyStates[currentState].OnEnter();
    }

    /* Idle */
    public void DoIdle()
    {
        if (hurt.IsKnocked) return;

        if (physicsCheck.IsOnGround) SetVelocityZero();
        else SetVelocityZero(true, false);

        if (physicsCheck.IsOnSlope && physicsCheck.IsOnGround)
        {
            rb.gravityScale = 0;
        }
        else
        {
            rb.gravityScale = normalG;
        }
    }
    public void SetExecuteNormalActive(bool active)
    {
        executeAreaNormal.gameObject.SetActive(active);
    }

    /* Attack */
    public bool CheckParried()
    {
        if (!hurt.IsParried) return false;
        hurt.IsParried = false;

        SwitchState(e_EnemyStateType.Collapsed);  // 是否为被弹反建立单独状态？
        return true;
    }
    public bool CheckAttackOver()
    {
        if (IsAnimationEnd())
        {
            SwitchState(e_EnemyStateType.Idle);
            return true;
        }
        return false;
    }

    /* Collapsed */
    public bool CheckCollapsedOver(ref float timer)
    {
        CustomTimer(ref timer, collapsedTime);
        if (timer >= collapsedTime)
        {
            SwitchState(e_EnemyStateType.Idle);
            return true;
        }
        return false;
    }
    public void RecoverPoiseFromCollapsed()
    {
        hurt.RecoverPoiseFromCollapsed();
    }
    public void SetExecuteCollapsedActive(bool active)
    {
        executeAreaCollapsed.gameObject.SetActive(active);
    }
    public void SetExecutedCollapsed(bool executed)
    {
        hurt.IsExecutedCollapsed = executed;
    }
    public void SetExecutedNormal(bool executed)
    {
        hurt.IsExecutedNormal = executed;
    }

    /* Executed */
    public void CheckExecutedAnimation()
    {
        if (hurt.IsExecutedNormal) PlayExecutedNormalAnimation();
        else PlayExecutedCollapsedAnimation();
        hurt.IsExecutedNormal = false;
        hurt.IsExecutedCollapsed = false;
    }
    public bool CheckExecutedOver()
    {
        if (IsAnimationEnd())
        {
            SwitchState(e_EnemyStateType.Idle);
            return true;
        }
        return false;
    }

    /* 检测攻击 */
    public bool CheckAttackInterval()
    {
        CustomTimer(ref attackIntervalCounter, attackInterval);

        if (attackIntervalCounter >= attackInterval && physicsCheck.IsOnGround)
        {
            attackIntervalCounter = 0;
            SwitchState(e_EnemyStateType.Attack);
            return true;
        }

        return false;
    }

    /* 检测受伤 */
    public void CheckHurt()
    {
        if (hurt.IsHurt)
        {
            hurt.IsHurt = false;
            PlayHurtAnimation();
        }
    }
    public void CheckKnockedBack(bool knocked = true)
    {
        if (hurt.DoKnocked)
        {
            hurt.DoKnocked = false;
            if (knocked || hurt.IsCollapsed || hurt.IsDefendCollapsed)
            {
                SetVelocityZero();
                rb.AddForce(hurt.GetKnockForce());
            }
            else
            {
                hurt.IsKnocked = false;
            }
            hurt.ResetKnockForce();
        }
    }
    public bool CheckCollapsed(bool collapsed = true)
    {
        if (!collapsed)
        {
            hurt.IsDefendCollapsed = false;
            hurt.IsCollapsed = false;
            return false;
        }

        if (hurt.IsDefendCollapsed)
        {
            hurt.IsDefendCollapsed = false;
            // 大崩
            //SwitchState(EEnemyStateType.DefendCollapsed);
            Debug.Log(name + "大崩");
            return true;
        }
        else if (hurt.IsCollapsed)
        {
            hurt.IsCollapsed = false;
            // 小崩
            SwitchState(e_EnemyStateType.Collapsed);
            return true;
        }
        return false;
    }

    /* 检测处决 */
    public bool CheckExecuted()
    {
        if (hurt.IsExecutedNormal || hurt.IsExecutedCollapsed)
        {
            SwitchState(e_EnemyStateType.Executed);
            return true;
        }
        return false;
    }


    /* 动画 */
    public void PlayIdleAnimation()
    {
        animator.Play("idle");
    }
    public void PlayAttackAnimation()
    {
        animator.Play("attack");
    }
    public void PlayDefendAnimation()
    {
        animator.Play("defend");
    }
    void PlayHurtAnimation()
    {
        animator.Play("hurt");
    }
    public void PlayCollapsedAnimation()
    {
        animator.Play("collapsed");
    }
    public void PlayExecutedNormalAnimation()
    {
        animator.Play("executed_1");
    }
    public void PlayExecutedCollapsedAnimation()
    {
        animator.Play("executed_2");
    }



}
