using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public enum e_FlyKnifeType
{
    Normal, Wood, Ice, Fire, Poison
}

public class FlyKnife : MonoBehaviour
{
    [SerializeField] private e_FlyKnifeType type;
    [SerializeField] private float speed;
    [SerializeField] private float[] speeds = new float[5];
    [SerializeField] private float[] normalDamage = new float[5];
    [SerializeField] private float[] woodDamage = new float[5];
    [SerializeField] private float[] iceDamage = new float[5];
    [SerializeField] private float[] fireDamage = new float[5];
    [SerializeField] private float[] poisonDamage = new float[5];

    private Rigidbody2D rb;
    private Animator animator;
    [SerializeField] private Hit hit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

    }
    private void OnEnable()
    {
        transform.position = PlayerController.Instance.FlyItemStartPoint.position;
        transform.localScale = PlayerController.Instance.transform.localScale;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.name);
        FlyKnifePool.Instance.Release(this);
        //FlyItemManager.Instance.DestroyObjLater(gameObject);
    }

    public void SetFlyKnifeType(e_FlyKnifeType type)
    {
        this.type = type;
        InitiateType();
        SetSpeed();
    }
    void SetSpeed()
    {
        rb.velocity = Vector2.left * transform.localScale.x * speed * Time.fixedDeltaTime;
    }

    void InitiateType()
    {
        speed = speeds[(int)type];
        animator.SetInteger("type", (int)type);

        /* ÐèÒªÐÞ¸Ä */
        //hit.SetDamage(GetTypeDamage());
    }

    float[] GetTypeDamage()
    {
        switch ((int)type)
        {
            case 0: return normalDamage;
            case 1: return woodDamage;
            case 2: return iceDamage;
            case 3: return fireDamage;
            case 4: return poisonDamage;
            default:return new float[5];
        }
    }


}
