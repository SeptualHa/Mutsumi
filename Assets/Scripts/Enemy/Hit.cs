using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

public class Hit : MonoBehaviour
{
    /* buff controller */

    [Header("◊¥Ã¨")]
    public bool isParried;

    [Space]
    [Header("Ãÿ–‘")]
    public bool ignoreDefend;
    public bool canBeParied;
    [Header("ª˜ÕÀ")]
    [SerializeField] private Vector2 knockBackForce;
    [SerializeField] private int knockBackLevel = 1;

    [Space]
    [Header("…À∫¶")]
    //»Õ–‘…À∫¶
    [SerializeField] private float poiseDamage;
    //…À∫¶
    [SerializeField] private float[] damageComposition = new float[6];
    [SerializeField] private Damage damage;

    [Space]
    public UnityEvent OnHit;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnHit.Invoke();
    }

    public void SetDamageByLevel(float basicDamage)
    {
        float[] damages = new float[6];
        for(int i = 0; i < 6; i++)
        {
            damages[i] = basicDamage * damageComposition[i];
        }
        damage.SetDamage(damages);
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
