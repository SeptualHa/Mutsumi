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
    public Image HPFillDelay;

    public float HPIncreaseSpeed;
    public float HPReduceSpeed;
    public float HPDelayTime;

    Coroutine[] coroutines = new Coroutine[4];


    /* 更新最大血量、当前血量 */
    public void UpdateHPFrame(float currentHp,float maxHp)
    {
        float width = 10.0f / 9.0f * (maxHp - 50.0f) + 310.0f;
        HPFrame.sizeDelta = new Vector2(width, HPFrame.rect.height);
        UpdateHp(currentHp / maxHp);
    }

    /* 更新当前血量 */
    public void UpdateHp(float amount)
    {
        if (amount == HPFill.fillAmount && amount == HPFillDelay.fillAmount)
        {
            return;
        }

        foreach (var coroutine in coroutines)
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
        }

        if (amount < HPFill.fillAmount)
        {
            coroutines[0] = StartCoroutine(ReduceHealth(amount));
            return;
        }

        if (amount > HPFill.fillAmount)
        {
            coroutines[1] = StartCoroutine(IncreaseHealth(amount));
            return;
        }
    }

    IEnumerator ReduceHealth(float amount)
    {
        coroutines[2] = StartCoroutine(ReduceHealthImage(HPFill, amount));
        yield return new WaitForSeconds(HPDelayTime);
        coroutines[3] = StartCoroutine(ReduceHealthImage(HPFillDelay, amount));
    }

    IEnumerator ReduceHealthImage(Image image, float amount)
    {
        while (image.fillAmount > amount)
        {
            image.fillAmount -= HPReduceSpeed * Time.deltaTime;
            yield return null;
        }
        image.fillAmount = amount;
    }

    IEnumerator IncreaseHealth(float amount)
    {
        while (HPFill.fillAmount < amount)
        {
            HPFill.fillAmount += HPIncreaseSpeed * Time.deltaTime;
            HPFillDelay.fillAmount += HPIncreaseSpeed * Time.deltaTime;
            yield return null;
        }
        HPFill.fillAmount = amount;
        HPFillDelay.fillAmount = amount;
    }
}
