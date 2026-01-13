using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPlayerHpController : UIStateBarController
{
    public static UIPlayerHpController Instance;

    public ShowCanvasGroup showCanvasGroup;

    protected override void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        base.Awake();
    }

    private void OnEnable()
    {
        CheckShowUI();
    }

    /* 初始化显示长度、bar进度 */
    public override void InitiateBar(float currentReal, float currentFloat, float maxValue)
    {
        float width = 10.0f / 9.0f * (maxValue - 50.0f) + 310.0f;
        FrameRect.sizeDelta = new Vector2(width, FrameRect.rect.height);
        RealFill.fillAmount = currentReal / maxValue;
        FloatFill.fillAmount = currentFloat / maxValue;
        RealMask.SetActive(currentFloat > 0);
    }


    public void CheckShowUI()
    {
        if (PlayerDataManager.Instance.ActivePlayerData.UnlockMts)
        {
            ShowUI();
        }
        else
        {
            HideUI();
        }
    }
    void ShowUI()
    {
        showCanvasGroup.Show();
    }
    void HideUI()
    {
        showCanvasGroup.Hide();
    }
}
