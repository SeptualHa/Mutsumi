using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

public class Hit : MonoBehaviour
{
    /* buff controller */

    [Header("×´Ì¬")]
    public bool isParried;

    [Space]
    [Header("ÌØÐÔ")]
    public bool ignoreDefend;
    public bool canBeParied;
    [Header("»÷ÍË")]
    [SerializeField] private Vector2 knockBackForce;
    [SerializeField] private int knockBackLevel = 1;

    [Space]
    [Header("¶Á±í")]
    //ÈÍÐÔÉËº¦
    [SerializeField] private float poiseDamage;
    //ÉËº¦
    [SerializeField] private Damage damage;

    [Space]
    public UnityEvent OnHit;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnHit.Invoke();
    }

    public void SetDamage(float[] damageData)
    {
        damage.SetDamage(damageData);
    }
    public void SetPoiseDamage(float value)
    {
        poiseDamage = value;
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
