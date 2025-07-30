using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum ESlotType
{
    Charm, Item, Magic
}
public class EquipSlot : MonoBehaviour, IPointerClickHandler
{
    public ESlotType SlotType;
    [SerializeField] PlayerItem playerItem;

    public Image img_mask;
    [Header("Charm/Item")]
    public Image img_item;
    public TMP_Text txt_count;

    [Header("Magic")]
    public Image img_bg;
    public TMP_Text txt_magic;
    public Color color1, color2;

    /* 鼠标点击 */
    [SerializeField] float downTime = 999;


    public void SetSlot(PlayerItem pItem)
    {
        playerItem = pItem;

        switch ((int)SlotType)
        {
            case 0: SetCharmSlot(); break;
            case 1: SetItemSlot(); break;
            case 2: SetMagicSlot(); break;
            default: break;
        }
    }
    void SetCharmSlot()
    {
        if (playerItem == null || playerItem.Id == 0)
        {
            img_item.gameObject.SetActive(false);
            img_mask.gameObject.SetActive(true);
        }
        else
        {
            img_item.sprite = Resources.Load<Sprite>("Art/Item/" + TableManager.Instance.ItemTable.GetData(playerItem.Id).Image);
            img_item.gameObject.SetActive(true);
            img_mask.gameObject.SetActive(false);
        }
    }
    void SetItemSlot()
    {
        if (playerItem == null || playerItem.Id == 0)
        {
            img_item.gameObject.SetActive(false);
            txt_count.text = "";
            img_mask.gameObject.SetActive(true);
        }
        else
        {
            //Debug.Log(TableManager.Instance.ItemTable.GetData(playerItem.Id).Image);
            img_item.sprite = Resources.Load<Sprite>("Art/Item/" + TableManager.Instance.ItemTable.GetData(playerItem.Id).Image);
            txt_count.text = playerItem.Count.ToString();
            img_item.gameObject.SetActive(true);
            img_mask.gameObject.SetActive(false);
        }
    }
    void SetMagicSlot()
    {
        if (playerItem == null || playerItem.Id == 0)
        {
            txt_magic.text = "";
            img_bg.gameObject.SetActive(false);
            img_mask.gameObject.SetActive(true);
        }
        else
        {
            string name = TableManager.Instance.ItemTable.GetData(playerItem.Id).Name;
            txt_magic.text = name.Length > 13 ? name.Substring(0, 12) + "..." : name;
            img_bg.color = playerItem.Id % 1000 <= 900 ? color1 : color2;
            img_bg.gameObject.SetActive(true);
            img_mask.gameObject.SetActive(false);
        }
    }

    public void OnSelected(bool isOn)
    {
        if (!isOn) return;
        PnlEquip.Instance.UpdateRight(playerItem);
    }

    /* 鼠标点击 */
    private void Update()
    {
        if (downTime < 1) downTime += Time.unscaledDeltaTime;
    }
    public void OnPointerClick(PointerEventData eventData)
    {

        if (downTime < 0.4f)
        {
            Debug.Log("EquipSlot > OnDoubleClick");
            PnlEquip.Instance.OnSubmit();
            downTime = 999;
        }
        else downTime = 0;
    }
}
