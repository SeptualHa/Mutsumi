using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPlayerHpController : UIStateBarController
{
    public static UIPlayerHpController Instance;
    protected override void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        base.Awake();
    }

    /* 初始化显示长度、bar进度 */
    public override void InitiateBar(float currentReal, float currentFloat, float maxValue)
    {
        float width = 10.0f / 9.0f * (maxValue - 50.0f) + 310.0f;
        FrameRect.sizeDelta = new Vector2(width, FrameRect.rect.height);
        RealFill.fillAmount = currentReal / maxValue;
        FloatFill.fillAmount = currentFloat / maxValue;
    }
}
