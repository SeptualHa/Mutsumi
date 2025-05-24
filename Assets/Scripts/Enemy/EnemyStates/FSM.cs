using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditorInternal.VersionControl.ListControl;

public class FSM : MonoBehaviour
{
    /* parameter */
    [SerializeField] private float normalG;
    [SerializeField] private float attackInterval;
    [SerializeField] private float collapsedTime;

    [SerializeField] private Hurt hurt;
    [SerializeField] private ExecuteArea executeAreaNormal;
    [SerializeField] private ExecuteArea executeAreaCollapsed;
    private Animator animator;
    private Rigidbody2D rb;
    private PhysicsCheck physicsCheck;
    private LifeController lifeController;

    [SerializeField] private EEnemyStateType currentState;
    private Dictionary<EEnemyStateType, IState> enemyStates = new Dictionary<EEnemyStateType, IState>();

    private float attackIntervalCounter;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        physicsCheck = GetComponent<PhysicsCheck>();
        lifeController = GetComponent<LifeController>();

        enemyStates.Add(EEnemyStateType.Idle, new EnemyIdleState(this));
        enemyStates.Add(EEnemyStateType.Attack, new EnemyAttackState(this));
        enemyStates.Add(EEnemyStateType.Collapsed, new EnemyCollapsedState(this));
        enemyStates.Add(EEnemyStateType.Executed, new EnemyExecutedState(this));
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
        currentState = EEnemyStateType.Idle;
        enemyStates[currentState].OnEnter();
    }

    public void SwitchState(EEnemyStateType state)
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

        SwitchState(EEnemyStateType.Collapsed);  // 是否为被弹反建立单独状态？
        return true;
    }
    public bool CheckAttackOver()
    {
        if (IsAnimationEnd())
        {
            SwitchState(EEnemyStateType.Idle);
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
            SwitchState(EEnemyStateType.Idle);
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
            SwitchState(EEnemyStateType.Idle);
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
            SwitchState(EEnemyStateType.Attack);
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
            SwitchState(EEnemyStateType.Collapsed);
            return true;
        }
        return false;
    }

    /* 检测处决 */
    public bool CheckExecuted()
    {
        if (hurt.IsExecutedNormal || hurt.IsExecutedCollapsed)
        {
            SwitchState(EEnemyStateType.Executed);
            return true;
        }
        return false;
    }
    public void SetExecutedNormal(bool executed)
    {
        hurt.IsExecutedNormal = executed;
    }
    public void SetExecutedCollapsed(bool executed)
    {
        hurt.IsExecutedCollapsed = executed;
    }

    /* 通用 */
    public void SetVelocityZero(bool setX = true, bool setY = true)
    {
        if (setX && setY) rb.velocity = Vector2.zero;
        else if (setX) rb.velocity = Vector2.up * rb.velocity.y;
        else if (setY) rb.velocity = Vector2.right * rb.velocity.x;
    }
    /* public void SetGravity()
     {
         if (physicsCheck.IsOnSlope)
         {
             rb.gravityScale = 0;
         }
         else
         {
             rb.gravityScale = normalG;
         }
     }*/

    public void SetInvulnerable(float time = 0)
    {
        hurt.SetInvulnerable(time);
    }
    public void SetInvulnerableFalse()
    {
        hurt.SetInvulnerableFalse();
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


    public bool IsPlayingAnimation(string name)
    {
        return animator.GetCurrentAnimatorStateInfo(0).IsName(name);
    }

    public bool IsAnimationEnd()
    {
        //Debug.Log("animation time : " + animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
    }
    public bool IsAnimationEnd(string name)
    {
        //Debug.Log("animation time : " + animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        return animator.GetCurrentAnimatorStateInfo(0).IsName(name) && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
    }

    /* 动画事件 */

    void GetDamageByNormalExecuted()
    {
        lifeController.GetDamageByExecute(EquipWeapon.Instance.GetNormalExecuteDamage());
    }
    void GetDamageByCollapsedExecuted()
    {
        lifeController.GetDamageByExecute(EquipWeapon.Instance.GetCollapsedExecuteDamage());
    }

    /* 工具方法 */
    void CustomTimer(ref float timer, float duration)
    {
        if (timer >= duration) return;
        timer += Time.deltaTime;
    }
    void CustomTimer(ref float timer, float duration, ref bool isOver)
    {
        if (isOver) return;

        timer += Time.deltaTime;
        if (timer >= duration)
        {
            isOver = true;
        }
    }
}
