using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeController : MonoBehaviour
{
    [SerializeField] protected Hurt hurt;
    [Header("属性")]
    [SerializeField] protected float maxHp;
    [SerializeField] private float maxPoise;
    [SerializeField] private float maxDefendPoise;  // 不需要
    [SerializeField] private int antiKnockBack;  // 5个等级：1，2，3，4，5

    [Space]
    [SerializeField] private float poiseRecoverSpeed;
    [SerializeField] private float defendPoiseRecoverSpeed;

    /* 减伤，属性 + 防御中 */
    [Header("手动防御")]
    [SerializeField] private bool getDefend;
    [SerializeField] private Defend defend;

    [Header("当前属性")]
    [SerializeField] protected float currentHp;
    [SerializeField] private float currentPoise;
    [SerializeField] private float currentDefendPoise;

    protected virtual void Awake()
    {
    }
    protected virtual void OnEnable()
    {
        ResetLifeState();
    }

    private void FixedUpdate()
    {
        AutoRecoverPoise();
    }

    public virtual void ResetLifeState()
    {
        currentHp = maxHp;
        currentPoise = maxPoise;
        currentDefendPoise = maxDefendPoise;
    }

    public virtual void GetHurt(Hit hit)
    {
        bool defendSuccess = CheckDefendSuccess(hit);
        // 血
        CheckHpByHit(hit.GetDamage(), defendSuccess);

        // 韧性
        CheckPoiseByHit(hit);

        // 击退
        CheckKnockBackByHit(hit, defendSuccess);
    }

    public void GetDamageByExecute(float damage)
    {
        UpdateHp(damage * -1);
    }

    protected virtual void CheckHpByHit(Damage damage, bool success)
    {
        if (damage.earthDamage > 0)
        {
            float dmg = damage.earthDamage * CheckAntiEarth(success);
            if (dmg != 0) UpdateHp(dmg * -1);
        }
        if (damage.waterDamage > 0)
        {
            float dmg = damage.waterDamage * CheckAntiWater(success);
            if (dmg != 0) UpdateHp(dmg * -1);
        }
        if (damage.fireDamage > 0)
        {
            float dmg = damage.fireDamage * CheckAntiFire(success);
            if (dmg != 0) UpdateHp(dmg * -1);
        }
        if (damage.airDamage > 0)
        {
            Debug.Log($"{gameObject.name} > get air damage");
            float dmg = damage.airDamage * CheckAntiAir(success);
            Debug.Log($"{gameObject.name} > air dmg = {dmg}");
            if (dmg != 0) UpdateHp(dmg * -1);
        }
        if (damage.bloodDamage > 0)
        {
            float dmg = damage.bloodDamage * CheckAntiBlood(success);
            if (dmg != 0) UpdateHp(dmg * -1);
        }
        if (damage.moonlightDamage > 0)
        {
            float dmg = damage.moonlightDamage * CheckAntiMoonlight(success);
            if (dmg != 0) UpdateHp(dmg * -1);
        }
    }

    void CheckPoiseByHit(Hit hit)
    {
        if (currentDefendPoise > 0)
        {
            UpdateDefendPoise(hit.GetPoiseDamage() * -1);
        }
        else
        {
            UpdatePoise(hit.GetPoiseDamage() * -1);
        }
    }

    void CheckKnockBackByHit(Hit hit, bool success)
    {
        /* 需要加上抗击退 */
        float antiK = CheckAntiKnockBack(success);
        float hitK = hit.GetKnockBackLevel();

        /* 防击退强度足够 */
        if (antiK >= hitK) return;

        /* 防击退强度不足 */
        float coef = 5 - (hitK - antiK);
        Vector2 force = hit.GetKnockBackForce() / coef;
        hurt.SetKnockForce(Vector2.right * force.x * (hit.transform.position.x < transform.position.x ? 1 : -1)
            + Vector2.up * force.y);
    }

    void AutoRecoverPoise()
    {
        if (currentPoise < maxPoise)
        {
            UpdatePoise(poiseRecoverSpeed * Time.fixedDeltaTime);
        }
        if (currentDefendPoise < maxDefendPoise)
        {
            UpdateDefendPoise(defendPoiseRecoverSpeed * Time.fixedDeltaTime);
        }
    }

    public void RecoverPoise()
    {
        currentDefendPoise = maxDefendPoise;
        currentPoise = maxPoise;
    }

    public void AddDefend(Defend defend)
    {
        getDefend = true;
        this.defend = defend;
    }
    public void RemoveDefend()
    {
        getDefend = false;
        defend = null;
    }
    bool CheckDefendSuccess(Hit hit)
    {
        if (!getDefend) return false;
        if (hit.ignoreDefend) return false;
        if (!IsForward(hit.transform.position.x)) return false;

        /* 防御成功 */
        return true;

    }

    protected float CheckAntiEarth(bool success)
    {
        int anti = success ? defend.antiEarth : 2;
        return AntiToFloat(anti);
    }
    protected float CheckAntiWater(bool success)
    {
        int anti = success ? defend.antiWater : 2;
        return AntiToFloat(anti);
    }
    protected float CheckAntiFire(bool success)
    {
        int anti = success ? defend.antiFire : 2;
        return AntiToFloat(anti);
    }
    protected float CheckAntiAir(bool success)
    {
        int anti = success ? defend.antiAir : 2;
        return AntiToFloat(anti);
    }
    protected float CheckAntiBlood(bool success)
    {
        int anti = success ? defend.antiBlood : 2;
        return AntiToFloat(anti);
    }
    protected float CheckAntiMoonlight(bool success)
    {
        int anti = success ? defend.antiMoonlight : 2;
        return AntiToFloat(anti);
    }
    float AntiToFloat(int anti)
    {
        switch (anti)
        {
            case 0: return 1.75f;
            case 1: return 1.25f;
            case 2: return 1f;
            case 3: return 0.75f;
            case 5: return 0.25f;
            case 99: return 0f;
            default: return 0.25f;
        }
    }

    float CheckAntiKnockBack(bool success)
    {
        return success ? antiKnockBack + defend.antiKnockBack : antiKnockBack;
    }
    bool IsForward(float posX)
    {
        return (transform.localScale.x > 0 && posX < transform.position.x) || (transform.localScale.x < 0 && posX > transform.position.x);
    }


    protected virtual void UpdateHp(float deltaHp)
    {
        currentHp += deltaHp;
        currentHp = currentHp > maxHp ? maxHp : currentHp < 0 ? 0 : currentHp;

        if (currentHp == 0)
        {
            // 似了
            hurt.IsDead = true;
            Die();
        }
    }
    protected virtual void Die() { }

    void UpdateDefendPoise(float deltaDefendPoise)
    {
        currentDefendPoise += deltaDefendPoise;
        currentDefendPoise = currentDefendPoise > maxDefendPoise ? maxDefendPoise : currentDefendPoise < 0 ? 0 : currentDefendPoise;

        if (currentDefendPoise == 0)
        {
            // 防御姿态崩溃，大崩
            hurt.IsDefendCollapsed = true;
        }
    }

    void UpdatePoise(float deltaPoise)
    {
        currentPoise += deltaPoise;
        currentPoise = currentPoise > maxPoise ? maxPoise : currentPoise < 0 ? 0 : currentPoise;

        if (currentPoise == 0)
        {
            // 打断当前动作，小崩
            hurt.IsCollapsed = true;
        }
    }

}
