using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIStateBarController : MonoBehaviour
{
    protected virtual void Awake()
    {
        FrameRect = GetComponent<RectTransform>();
    }

    protected RectTransform FrameRect;
    public Image RealFill;
    public Image FloatFill;
    public GameObject RealMask;

    public float IncreaseSpeed;
    public float ReduceSpeed;
    //public float HPDelayTime;

    Coroutine coroutineReal;
    Coroutine coroutineFloat;


    /* 初始化 */
    public virtual void InitiateBar(float value)
    {
        RealFill.fillAmount = value;
    }
    public virtual void InitiateBar(float currentReal, float currentFloat, float maxValue)
    {
        RealFill.fillAmount = currentReal / maxValue;
        FloatFill.fillAmount = currentFloat / maxValue;
        RealMask.SetActive(currentFloat > 0);
    }

    /* 更新当前血量 */
    public void UpdateFloatBar(float amount, bool lessThanHp = true)
    {
        if (coroutineFloat != null)
        {
            StopCoroutine(coroutineFloat);
        }

        /*if (!lessThanHp && amount < FloatFill.fillAmount)
        {
            FloatFill.fillAmount = amount;
            return;
        }*/

        if (amount < FloatFill.fillAmount)
        {
            if (ReduceSpeed > 0) coroutineFloat = StartCoroutine(ReduceFloat(amount));
            else FloatFill.fillAmount = amount;

            if (amount == 0) RealMask.SetActive(false);

            return;
        }

        if (amount > FloatFill.fillAmount)
        {
            if (IncreaseSpeed > 0) coroutineFloat = StartCoroutine(IncreaseFloat(amount));
            else FloatFill.fillAmount = amount;
            return;
        }
    }

    public void UpdateRealBar(float amount)
    {
        if (amount == RealFill.fillAmount && (FloatFill && amount == FloatFill.fillAmount))
        {
            return;
        }

        if (coroutineReal != null)
        {
            StopCoroutine(coroutineReal);
        }

        if (amount < RealFill.fillAmount)
        {
            if (ReduceSpeed > 0) coroutineReal = StartCoroutine(ReduceReal(amount));
            else RealFill.fillAmount = amount;
            return;
        }

        if (amount > RealFill.fillAmount)
        {
            if (IncreaseSpeed > 0) coroutineReal = StartCoroutine(IncreaseReal(amount));
            else RealFill.fillAmount = amount;
            return;
        }
    }

    IEnumerator ReduceReal(float amount)
    {
        while (RealFill.fillAmount > amount)
        {
            RealFill.fillAmount -= ReduceSpeed * Time.deltaTime;
            yield return null;
        }
        RealFill.fillAmount = amount;
    }
    IEnumerator IncreaseReal(float amount)
    {
        while (RealFill.fillAmount < amount)
        {
            RealFill.fillAmount += IncreaseSpeed * Time.deltaTime;
            yield return null;
        }
        RealFill.fillAmount = amount;
    }
    IEnumerator ReduceFloat(float amount)
    {
        while (FloatFill.fillAmount > amount)
        {
            FloatFill.fillAmount -= ReduceSpeed * Time.deltaTime;
            yield return null;
        }
        FloatFill.fillAmount = amount;
    }

    IEnumerator IncreaseFloat(float amount)
    {
        while (FloatFill.fillAmount < amount)
        {
            FloatFill.fillAmount += IncreaseSpeed * Time.deltaTime;
            yield return null;
        }
        FloatFill.fillAmount = amount;
    }
}
