using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrainingDollFSM : FSM
{
    [Header("参数")]
    [SerializeField] private float collapsedTime;

    [Header("获取组件")]
    [HideInInspector]public EnemyExecuted executed;


    [Header("状态")]
    [SerializeField] private e_EnemyStateType currentState;
    private Dictionary<e_EnemyStateType, IState> enemyStates = new Dictionary<e_EnemyStateType, IState>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        lifeController = GetComponent<LifeController>();
        executed = GetComponent<EnemyExecuted>();

        enemyStates.Add(e_EnemyStateType.Idle, new TrainingDollIdleState(this));
        enemyStates.Add(e_EnemyStateType.HeavyHurted, new TrainingDollHeavyHurtedState(this));
        enemyStates.Add(e_EnemyStateType.Collapsed, new TrainingDollCollapsedState(this));
        enemyStates.Add(e_EnemyStateType.ExitCollapsed, new TrainingDollExitCollapsedState(this));
        enemyStates.Add(e_EnemyStateType.Executed, new TrainingDollExecutedState(this));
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

    #region 多处检测

    public void CheckHurt()
    {
        /* 检测受伤 */
        if (hurt.IsHurt)
        {
            hurt.IsHurt = false;
            PlayAnimation("hurt");
            fXController[e_FXType.blood_blue_1].Play();
        }
    }
    public void CheckKnockedBack(bool knocked = true)
    {
        knocked = false; // 不可击退
        /* 检测击退 */
        if (hurt.DoKnocked)
        {
            hurt.DoKnocked = false;
            if (knocked)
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
    public bool CheckHeavyHurted(bool breakCurr = true)
    {
        /* 检测重击 */
        if (hurt.IsHeavyHurted)
        {
            hurt.IsHeavyHurted = false;
            if (breakCurr)
            {
                SwitchState(e_EnemyStateType.HeavyHurted);
                return true;
            }
        }
        return false;
    }
    public bool CheckCollapsed(bool collapsed = true)
    {
        /* 检测破防 */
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
    public bool CheckAnimationEndToIdle()
    {
        /* 动画结束回到idle状态 */
        if (IsAnimationEnd())
        {
            SwitchState(e_EnemyStateType.Idle);
            return true;
        }
        return false;
    }
    #endregion


    //
    // Idle 
    public void SetVelocityAfterKnocked()
    {
        if (hurt.IsKnocked) return;

        SetVelocityZero(true, false);
    }

    //
    // Collapsed 
    public bool CheckCollapsedOver(ref float timer)
    {
        CustomTimer(ref timer, collapsedTime);
        if (timer >= collapsedTime)
        {
            SwitchState(e_EnemyStateType.ExitCollapsed);
            return true;
        }
        return false;
    }
    public void RecoverPoiseFromCollapsed()
    {
        Debug.Log("RecoverPoiseFromCollapsed");
        hurt.RecoverPoiseFromCollapsed();
    }

    public bool CheckExecuted()
    {
        /* 检测处决 */
        if (hurt.IsExecutedCollapsed)
        {
            SwitchState(e_EnemyStateType.Executed);
            return true;
        }
        return false;
    }


    void Anim_PlayBloodBlueBack_1()
    {
        fXController[e_FXType.blood_blue_back_1].Play();
    }
    void Anim_PlayBloodBlueBack_2()
    {
        fXController[e_FXType.blood_blue_back_2].Play();
    }

}
