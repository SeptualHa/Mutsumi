using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Hurt : MonoBehaviour
{
    [SerializeField] private LifeController lifeController;
    [Header("状态")]
    public bool IsParried;  // 受到弹反
    public bool IsExecutedNormal;  // 受到处决
    public bool IsExecutedCollapsed;  // 受到处决
    public bool IsHurt;  // 受到攻击
    public bool IsKnocked; // 被击退
    public bool DoKnocked; // 被击退
    public bool IsHeavyHurted; // 受到重击
    public bool IsDefendCollapsed; // 被破防
    public bool IsCollapsed; // 被击崩溃 // 这些状态用于状态机检测
    [Space]
    [SerializeField] protected List<Hit> currentHits = new List<Hit>();
    [SerializeField] private Vector2 knockForce;

    [Header("属性")]
    [SerializeField] private bool AutoInvulnerable;
    [SerializeField] private float hurtInvulnerableTime = 1f;  // 受伤后默认无敌时间
    [SerializeField] private float invulnerableTime;
    private float invulnerableTimeCounter;
    [SerializeField] private float knockTime = 0.2f;
    private float knockTimeCounter;
    [Tooltip("4同伴，2敌人，1环境")]
    [SerializeField] protected int hurtType;  // 4同伴，2敌人，1环境


    //private UnityEvent knockOverEvent = new UnityEvent();



    private void FixedUpdate()
    {
        CheckKnockTime();
        CheckHits();
    }

    void CheckHits()
    {
        foreach (Hit hit in currentHits)
        {
            if (!CheckHitCanHurt(hit)) continue;

            if (hit.isParried)
            {
                hit.isParried = false;
                continue;
            }
            IsHurt = true;
            lifeController.GetHurt(hit);
            SetHurtTimeScale();
        }

        if (IsHurt && AutoInvulnerable) SetInvulnerable(hurtInvulnerableTime);
        currentHits.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<Hit>()) return;

        AddHit(other.GetComponent<Hit>());
    }

    public void AddHit(Hit hit)
    {
        currentHits.Add(hit);
    }

    public virtual bool CheckHitCanHurt(Hit hit)
    {
        if ((hit.GetHitType() & hurtType) > 0)
        {
            return true;
        }
        else return false;
    }

    public void SetInvulnerable(float time = 0)
    {
        if (time > 0 && time < invulnerableTime - invulnerableTimeCounter) return;

        StopCoroutine("InvulnerableCountDown");
        gameObject.layer = 0;

        if (time == 0) return;

        invulnerableTime = time;
        invulnerableTimeCounter = 0;
        StartCoroutine("InvulnerableCountDown");
    }

    public virtual void SetInvulnerableFalse()
    {
        StopCoroutine("InvulnerableCountDown");
        gameObject.layer = 13;
    }


    public void SetKnockForce(Vector2 force)
    {
        IsKnocked = true;
        DoKnocked = true;
        knockForce += force;
    }
    public Vector2 GetKnockForce()
    {
        knockTimeCounter = 0;
        Vector2 force = knockForce;
        return force;
    }
    public void ResetKnockForce()
    {
        knockForce = Vector2.zero;
    }
    void CheckKnockTime()
    {
        if (IsKnocked && knockTimeCounter < knockTime)
        {
            knockTimeCounter += Time.fixedDeltaTime;
            if (knockTimeCounter >= knockTime)
            {
                IsKnocked = false;
                //knockOverEvent.Invoke();
            }
        }
    }
    /*public void ChangeKnockOverEventListener(UnityAction action, bool add)
    {
        if (add) knockOverEvent.AddListener(action);
        else knockOverEvent.RemoveListener(action);
    }*/

    public void RecoverPoiseFromCollapsed()
    {
        IsCollapsed = false;
        IsDefendCollapsed = false;
        IsExecutedCollapsed = false;
        IsHeavyHurted = false;
        lifeController.RecoverPoise();
    }

    public void SetIsParriedTrue()
    {
        IsParried = true;
    }

    IEnumerator InvulnerableCountDown()
    {
        while (invulnerableTimeCounter < invulnerableTime)
        {
            invulnerableTimeCounter += Time.deltaTime;
            yield return null;
        }
        SetInvulnerableFalse();
    }
    protected virtual void SetHurtTimeScale()
    {

    }
}
