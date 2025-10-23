using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

public class Hit : MonoBehaviour
{
    /* buff controller */

    [Header("◊¥Ã¨")]
    public bool isParried;

    [Space]
    [Header(" Ù–‘")]
    public bool ignoreDefend;
    public bool canBeParied;
    [Header("ª˜ÕÀ")]
    [SerializeField] private Vector2 knockBackForce;
    [SerializeField] private int knockBackLevel = 1;
    [SerializeField] protected bool canHitCompanion;
    [SerializeField] protected bool canHitEnemy;
    [SerializeField] protected bool canHitEnvir;

    [Space]
    [Header("…À∫¶")]
    //»Õ–‘…À∫¶
    [SerializeField] private float poiseDamage;
    //…À∫¶
    [SerializeField] private float[] damageComposition = new float[6];
    [SerializeField] private Damage damage;

    [Space]
    public UnityEvent<Collider2D> OnHit;

    private void OnEnable()
    {
        isParried = false;
    }

    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.GetComponent<Hurt>()) return;
        CheckCanHit(collision);
    }

    public bool CheckCanHit(Collider2D collision)
    {
        Hurt hurt = collision.GetComponent<Hurt>();
        if (!hurt) return false;

        if (hurt.CheckHitCanHurt(this))
        {
            Debug.Log($"OnHit.Invoke()  {name} > {collision.name}");
            OnHit.Invoke(collision);
            return true;
        }
        return false;
    }

    public void SetDamageByLevel(float basicDamage)
    {
        float[] damages = new float[6];
        for (int i = 0; i < 6; i++)
        {
            damages[i] = basicDamage * damageComposition[i];
        }
        damage.SetDamage(damages);
    }

    public int GetHitType()
    {
        int type = 0b000;
        if (canHitCompanion)
        {
            type |= 0b100;
        }
        if (canHitEnemy)
        {
            type |= 0b010;
        }
        if (canHitEnvir)
        {
            type |= 0b001;
        }
        return type;
    }
    public Damage GetDamage()
    {
        return damage;
    }
    public float GetPoiseDamage()
    {
        return poiseDamage;
    }
    public Vector2 GetKnockBackForce()
    {
        return knockBackForce;
    }
    public int GetKnockBackLevel()
    {
        return knockBackLevel;
    }
    public virtual void SetIsParriedTrue()
    {
        isParried = true;
    }
}
