using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIItemController : MonoBehaviour
{
    public static UIItemController Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        showCanvasGroup = GetComponent<ShowCanvasGroup>();
    }

    public TMP_Text txt_name;
    public Image img_currentItem;
    public TMP_Text txt_currentCount;

    public Image img_nextItem;
    public GameObject nextItem;
    public Image img_lastItem;
    public GameObject lastItem;

    private ShowCanvasGroup showCanvasGroup;

    private void OnEnable()
    {
        CheckShowUI();
    }

    public void UpdateItems()
    {
        string name, count, path;
        string next, last;

        if(EquipItem.Instance.GetCurrentItem(out name, out count, out path))
        {
            txt_name.text = name;
            txt_currentCount.text = count;
            img_currentItem.sprite = Resources.Load<Sprite>("Art/Item/" + path);
            img_currentItem.gameObject.SetActive(true);
        }
        else
        {
            txt_name.text = "";
            txt_currentCount.text = "";
            img_currentItem.gameObject.SetActive(false);
        }

        if (EquipItem.Instance.GetNextItem(out next, out last))
        {
            nextItem.SetActive(true);
            lastItem.SetActive(true);
            img_nextItem.sprite = Resources.Load<Sprite>("Art/Item/" + next);
            img_lastItem.sprite = Resources.Load<Sprite>("Art/Item/" + last);
        }
        else
        {
            nextItem.SetActive(false);
            lastItem.SetActive(false);
        }
    }

    public void UpdateCurrentItemCount(string count)
    {
        txt_currentCount.text = count;
    }


    public void CheckShowUI()
    {
        if (PlayerDataManager.Instance.ActivePlayerData.UnlockEquip)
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
