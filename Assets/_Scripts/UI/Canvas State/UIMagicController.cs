using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIMagicController : MonoBehaviour
{
    public static UIMagicController Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        showCanvasGroup = GetComponent<ShowCanvasGroup>();
    }

    public Image[] img_bgs;
    public Image[] img_masks;
    public TMP_Text[] txt_magics;
    public Image[] img_costBgs;
    public TMP_Text[] txt_costs;
    public Color magic1, magic2, cost1, cost2;

    private ShowCanvasGroup showCanvasGroup;

    private void OnEnable()
    {
        CheckShowUI();
    }

    public void UpdateMagics()
    {
        string[] names;
        bool[] isSpMagic;
        int[] costs;
        bool[] isHpCost;
        EquipMagic.Instance.GetMagicsInfo(out names, out isSpMagic, out costs, out isHpCost);
        for (int i = 0; i < img_bgs.Length; i++)
        {
            if (names[i] == null)
            {
                Debug.Log($"UpdateMagics index {i} no magic.");
                img_bgs[i].gameObject.SetActive(false);
                img_costBgs[i].gameObject.SetActive(false);
                txt_magics[i].gameObject.SetActive(false);
                img_masks[i].gameObject.SetActive(true);
                continue;
            }

            img_bgs[i].color = isSpMagic[i] ? magic2 : magic1;
            txt_magics[i].text = names[i].Length > 5 ? names[i].Substring(0, 4) + "..." : names[i];
            img_costBgs[i].color = isHpCost[i] ? cost2 : cost1;
            txt_costs[i].text = isHpCost[i] ? costs[i] + "%" : costs[i].ToString();

            img_bgs[i].gameObject.SetActive(true);
            img_costBgs[i].gameObject.SetActive(true);
            txt_magics[i].gameObject.SetActive(true);
            img_masks[i].gameObject.SetActive(false);
        }
    }

    public void UpdateMagicsHasEnoughDust(bool[] hasEnoughDust)
    {
        for(int i = 0; i < img_masks.Length; i++)
        {
            img_masks[i].gameObject.SetActive(!hasEnoughDust[i]);
        }
    }

    public void CheckShowUI()
    {
        if (PlayerDataManager.Instance.ActivePlayerData.UnlockMagic)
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
