using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class UIDustController : MonoBehaviour
{
    public static UIDustController Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        InitiateDust();
    }
    void SaveData(bool cold = false)
    {
        if (cold)
        {
            /* 判断冷却时间 */
            return;
        }

        GameManager.Instance.TrySaveData();
    }

    /* 参数 */
    float maxDust
    {
        get
        {
            return PlayerDataManager.Instance.ActivePlayerData.MaxDust;
        }
        set
        {
            PlayerDataManager.Instance.ActivePlayerData.MaxDust = value;
            SaveData();
        }
    }
    float initDust
    {
        get
        {
            return PlayerDataManager.Instance.ActivePlayerData.InitDust;
        }
        set
        {
            PlayerDataManager.Instance.ActivePlayerData.InitDust = value;
            SaveData();
        }
    }
    float currentDust
    {
        get
        {
            return PlayerDataManager.Instance.ActivePlayerData.CurrentDust;
        }
        set
        {
            PlayerDataManager.Instance.ActivePlayerData.CurrentDust = value;
            SaveData(true);
        }
    }

    public Slider slider;
    public ChildrenAlign splits;

    [SerializeField] private float updateAnimTime;
    [SerializeField] private float updateRefreshTime;



    public void InitiateDust()
    {
        if (currentDust < initDust) currentDust = initDust;
        slider.value = currentDust / maxDust;
        UpdateSplits();

        /* 影响技能、魔法的使用 */
        //EquipMagic.Instance.UpdateHasEnoughDust(2); // 在 EquipMagic Start() 调用
    }

    public void ResetDust()
    {
        //Debug.Log($"1 currentDust = {currentDust}, initDust = {initDust}");
        if (currentDust < initDust) UpdateDustTo(initDust);
        //Debug.Log($"2 currentDust = {currentDust}, initDust = {initDust}");
    }

    public void UpdateDust(float value)
    {
        if (value == 0) return;
        currentDust += value;
        currentDust = currentDust < 0 ? 0 : currentDust > maxDust ? maxDust : currentDust;

        slider.value = currentDust / maxDust;

        /* 影响技能、魔法的使用 */
        EquipMagic.Instance.UpdateHasEnoughDust(2);
        EquipWeapon.Instance.UpdateHasEnoughDust(2);

    }
    public void UpdateDustTo(float value)
    {
        if (value == currentDust) return;
        UpdateDust(value - currentDust);
    }
    void UpdateSplits()
    {
        splits.UpdateChildrenAlign((int)maxDust + 1);
    }

    public bool DustMoreThan(int cost)
    {
        return currentDust >= cost;
    }
}
