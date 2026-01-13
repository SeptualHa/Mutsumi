using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BagSelect : MonoBehaviour, IPointerClickHandler
{
    public int showingType;  // 2物品，3护符，4魔法，5特殊物品
    [SerializeField] PlayerItem playerItem;
    [Space]
    public Image img_mask;
    public GameObject icon_equipped;
    public GameObject icon_new;
    [Header("Normal")]
    public Image img_item;
    public TMP_Text txt_count;

    [Header("Magic")]
    public Image img_bg;
    public TMP_Text txt_magic;
    public Color color1, color2;

    /* 鼠标点击 */
    [SerializeField] float downTime = 999;


    public void SetSelect(PlayerItem pItem,int type)
    {
        if (pItem == null || pItem.Id == 0)
        {
            gameObject.SetActive(false);
            return;
        }
        playerItem = pItem;
        showingType = type;

        switch (showingType)
        {
            case 2:
            case 3:
            case 5: SetItemSelect(); break;
            case 4: SetMagicSelect(); break;
            default: gameObject.SetActive(false); return;
        }
        gameObject.SetActive(true);
    }

    void SetItemSelect()
    {
        if (playerItem == null || playerItem.Id == 0)
        {
            gameObject.SetActive(false);
            return;
        }

        //Debug.Log(TableManager.Instance.ItemTable.GetData(playerItem.Id).Image);
        img_item.sprite = Resources.Load<Sprite>("Art/Item/" + TableManager.tables.TbItem.Get(playerItem.Id).Image);
        txt_count.text = playerItem.Count.ToString();
        img_item.gameObject.SetActive(true);
        img_mask.gameObject.SetActive(false);
        icon_new.SetActive(playerItem.NewGet);

        switch (showingType)
        {
            case 2:
                icon_equipped.SetActive(EquipItem.Instance.IncludeItem(playerItem.Id) > -1);
                break;
            case 3:
                icon_equipped.SetActive(EquipCharm.Instance.IncludeItem(playerItem.Id) > -1);
                break;
            default: break;
        }

        img_mask.gameObject.SetActive(playerItem.Count == 0);
    }
    void SetMagicSelect()
    {
        if (playerItem == null || playerItem.Id == 0)
        {
            gameObject.SetActive(false);
            return;
        }

        string name = TableManager.tables.TbItem.Get(playerItem.Id).Name;
        if (txt_magic == null) Debug.Log("txt_magic == null");
        txt_magic.text = name.Length > 13 ? name.Substring(0, 12) + "..." : name;
        img_bg.color = playerItem.Id % 1000 <= 900 ? color1 : color2;
        img_bg.gameObject.SetActive(true);
        img_mask.gameObject.SetActive(false);
        icon_new.SetActive(playerItem.NewGet);

        icon_equipped.SetActive(EquipMagic.Instance.IncludeItem(playerItem.Id) > -1);

        img_mask.gameObject.SetActive(playerItem.Count == 0);
    }

    public void OnSelected(bool isOn)
    {
        if (!isOn) return;
        PnlBag.Instance.UpdateRight(playerItem);

        /* y < -899.9719 ，设置 scrl */
    }
    public void SetItemNewFalse()
    {
        playerItem.NewGet = false;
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
            Debug.Log("BagSelect > OnDoubleClick");
            downTime = 999;
        }
        else downTime = 0;
    }
}
