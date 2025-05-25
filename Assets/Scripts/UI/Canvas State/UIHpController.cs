using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHpController : MonoBehaviour
{
    public static UIHpController Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        HPFrame = GetComponent<RectTransform>();
    }

    private RectTransform HPFrame;
    public Image HPFill;
    public Image FloatHPFill;

    public float HPIncreaseSpeed;
    public float HPReduceSpeed;
    public float HPDelayTime;

    Coroutine[] coroutines = new Coroutine[4];
    Coroutine coroutineHp;
    Coroutine coroutineFloatHp;


    /* 更新最大血量、当前血量 */
    public void UpdateHPFrame(float currentHp,float currentFloatHp, float maxHp)
    {
        float width = 10.0f / 9.0f * (maxHp - 50.0f) + 310.0f;
        HPFrame.sizeDelta = new Vector2(width, HPFrame.rect.height);
        UpdateHp(currentHp / maxHp);
        UpdateFloatHp(currentFloatHp / maxHp,currentFloatHp < currentHp);
    }

    /* 更新当前血量 */
    public void UpdateFloatHp(float amount,bool lessThanHp)
    {
        if (coroutineFloatHp != null)
        {
            StopCoroutine(coroutineFloatHp);
        }

        if(!lessThanHp && amount < FloatHPFill.fillAmount)
        {
            FloatHPFill.fillAmount = amount;
            return;
        }

        if (amount < FloatHPFill.fillAmount)
        {
            coroutineFloatHp = StartCoroutine(ReduceFloatHp(amount));
            return;
        }

        if (amount > FloatHPFill.fillAmount)
        {
            coroutineFloatHp = StartCoroutine(IncreaseFloatHp(amount));
            return;
        }
    }

    public void UpdateHp(float amount)
    {
        if (amount == HPFill.fillAmount && amount == FloatHPFill.fillAmount)
        {
            return;
        }

        if (coroutineHp != null)
        {
            StopCoroutine(coroutineHp);
        }

        if (amount < HPFill.fillAmount)
        {
            HPFill.fillAmount = amount;
            return;
        }

        if (amount > HPFill.fillAmount)
        {
            coroutineHp = StartCoroutine(IncreaseHp(amount));
            return;
        }
    }

    IEnumerator IncreaseHp(float amount)
    {
        while (HPFill.fillAmount < amount)
        {
            HPFill.fillAmount += HPIncreaseSpeed * Time.deltaTime;
            yield return null;
        }
        HPFill.fillAmount = amount;
    }
    IEnumerator ReduceFloatHp(float amount)
    {
        while (FloatHPFill.fillAmount > amount)
        {
            FloatHPFill.fillAmount -= HPReduceSpeed * Time.deltaTime;
            yield return null;
        }
        FloatHPFill.fillAmount = amount;
    }

    IEnumerator IncreaseFloatHp(float amount)
    {
        while (FloatHPFill.fillAmount < amount)
        {
            FloatHPFill.fillAmount += HPIncreaseSpeed * Time.deltaTime;
            yield return null;
        }
        FloatHPFill.fillAmount = amount;
    }
}
