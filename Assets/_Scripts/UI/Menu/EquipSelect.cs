using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipSelect : MonoBehaviour, IPointerClickHandler
{
    public int showingType;  // 2物品，3护符，4魔法
    [SerializeField] int currentIndex;
    public bool isCur;
    [SerializeField] PlayerItem playerItem;
    [Space]
    public Image img_mask;
    public GameObject icon_equipped;
    public GameObject icon_equippedCur;
    public GameObject icon_new;
    [Header("Charm/Item")]
    public Image img_item;
    public TMP_Text txt_count;

    [Header("Magic")]
    public Image img_bg;
    public TMP_Text txt_magic;
    public Color color1, color2;

    /* 鼠标点击 */
    [SerializeField] float downTime = 999;


    public void SetSelect(PlayerItem pItem, int type, int index)
    {
        if (pItem == null || pItem.Id == 0)
        {
            gameObject.SetActive(false);
            return;
        }
        playerItem = pItem;
        showingType = type;
        currentIndex = index;

        switch (showingType)
        {
            case 2:
            case 3: SetItemSelect(); break;
            case 4: SetMagicSelect(); break;
            default: gameObject.SetActive(false); return;
        }
        gameObject.SetActive(true);

        //if (isCur) GetComponent<Toggle>().Select();
    }
    /* void SetCharmSelect()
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
     }*/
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

        bool include;
        switch (showingType)
        {
            case 2:
                include = EquipItem.Instance.IncludeItem(playerItem.Id) > -1;
                icon_equipped.SetActive(include);
                if (include) isCur = EquipItem.Instance.IsItemAtIndex(playerItem.Id, currentIndex);
                else isCur = false;
                icon_equippedCur.SetActive(isCur);
                break;
            case 3:
                include = EquipCharm.Instance.IncludeItem(playerItem.Id) > -1;
                icon_equipped.SetActive(include);
                if (include) isCur = EquipCharm.Instance.IsItemAtIndex(playerItem.Id, currentIndex);
                else isCur = false;
                icon_equippedCur.SetActive(isCur);
                break;
            case 4:
                include = EquipMagic.Instance.IncludeItem(playerItem.Id) > -1;
                icon_equipped.SetActive(include);
                if (include) isCur = EquipMagic.Instance.IsItemAtIndex(playerItem.Id, currentIndex);
                else isCur = false;
                icon_equippedCur.SetActive(isCur);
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

        bool include;
        include = EquipMagic.Instance.IncludeItem(playerItem.Id) > -1;
        icon_equipped.SetActive(include);
        if (include) isCur = EquipMagic.Instance.IsItemAtIndex(playerItem.Id, currentIndex);
        else isCur = false;
        icon_equippedCur.SetActive(isCur);

        img_mask.gameObject.SetActive(playerItem.Count == 0);
    }

    public void OnSelected(bool isOn)
    {
        if (!isOn) return;
        PnlEquip.Instance.UpdateRight(playerItem);
        PnlEquip.Instance.equipBag.playerItem = playerItem;
        //Debug.LogWarning("OnSelected");
        //Debug.LogWarning("playerItem = " + playerItem.Id);
        //Debug.LogWarning("EquipBag.Instance.playerItem = " + PnlEquip.Instance.equipBag.name);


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
            Debug.Log("EquipSelect > OnDoubleClick");
            //EquipBag.Instance.OnSubmit();
            PnlEquip.Instance.equipBag.OnSubmit();
            downTime = 999;
        }
        else downTime = 0;
    }
}
