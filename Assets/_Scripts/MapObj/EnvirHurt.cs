using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnvirHurt : Hurt
{
    [Header("可攻击的环境物体")]
    [Tooltip("需要下砸")]
    [SerializeField] protected bool onlyGetQuake;
    [Tooltip("需要重击")]
    [SerializeField] protected bool onlyGetStrike;
    [Space]
    [SerializeField] protected bool canGetPlayerHit;
    [SerializeField] protected bool canGetEnemyHit;
    [SerializeField] protected bool canGetEnvirHit;
    public Animator stateAnimator;
    public UnityEvent OnHurt;

    public EnvirHurt()
    {
        hurtType = 1;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.GetComponent<Hit>()) return;

        if (CheckQuakeOrStrike(other)) return;

        bool flag = false;
        if (canGetPlayerHit && other.GetComponent<PlayerHit>()) flag = true;
        else if (canGetEnemyHit && other.GetComponent<EnemyHit>()) flag = true;
        else if (canGetEnvirHit && other.GetComponent<EnvirHurt>()) flag = true;

        if (flag)
        {
            AddHit(other.GetComponent<Hit>());
            OnHurt.Invoke();
        }
    }

    public override bool CheckHitCanHurt(Hit hit)
    {
        if (onlyGetQuake)
        {
            if (hit.CompareTag("Quake"))
            {
                return true;
            }
            return false;
        }
        else if (onlyGetStrike)
        {
            if (hit.CompareTag("Strike"))
            {
                return true;
            }
            return false;
        }

        if ((hit.GetHitType() & hurtType) > 0)
        {
            if(hit is PlayerHit && canGetPlayerHit)
            {
                return true;
            }
            else if(hit is EnemyHit && canGetEnemyHit)
            {
                return true;
            }
            else if(hit is EnvirHit && canGetEnvirHit)
            {
                return true;
            }
            return false;
        }
        else return false;
    }

    public void TriggerAnimatorHurt()
    {
        if (stateAnimator != null)
        {
            stateAnimator.SetTrigger("hurt");
        }
    }

    bool CheckQuakeOrStrike(Collider2D other)
    {
        if (onlyGetQuake)
        {
            if (other.CompareTag("Quake"))
            {
                OnHurt.Invoke();
            }
            return true;
        }
        else if (onlyGetStrike)
        {
            if (other.CompareTag("Strike"))
            {
                OnHurt.Invoke();
            }
            return true;
        }
        return false;
    }
}
