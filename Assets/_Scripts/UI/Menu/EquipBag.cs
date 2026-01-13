using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EquipBag : MonoBehaviour
{
    /*
     public static EquipBag Instance;
     private void Awake()
     {
         if (Instance == null)
         {
             Instance = this;
         }
     }
    */

    [SerializeField] int showingType; // 2物品，3护符，4魔法
    [SerializeField] int currentIndex;
    public PlayerItem playerItem;

    public TMP_Text txt_title;
    public GameObject scrl_normal;
    public GameObject scrl_magic;
    public Transform ctt_normal;
    public Transform ctt_magic;
    public GameObject prefeb_normal;
    public GameObject prefeb_magic;
    [Space]
    public GameObject msg_blank;

    private void OnEnable()
    {
        //playerItem = null;
        AddInputEvents();
    }
    private void OnDisable()
    {
        RemoveInputEvents();
    }
    void AddInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(UISubmit);
        InputController.Instance.AddCancelAction(UICancel);
    }
    void RemoveInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddSubmitAction(UISubmit, false);
        InputController.Instance.AddCancelAction(UICancel, false);
    }

    #region input事件

    void UISubmit(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnSubmit();
    }
    public void OnSubmit()
    {
        if (playerItem == null || playerItem.Id == 0) return;

        switch (showingType)
        {
            case 2: EquipItem.Instance.EquipItemToIndex(playerItem, currentIndex); break;
            case 3: EquipCharm.Instance.EquipItemToIndex(playerItem, currentIndex); break;
            case 4: EquipMagic.Instance.EquipItemToIndex(playerItem, currentIndex); break;
            default: break;
        }

        gameObject.SetActive(false);
        PnlEquip.Instance.ReturnFromOther();
    }
    void UICancel(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        gameObject.SetActive(false);
        PnlEquip.Instance.ReturnFromOther();
    }

    #endregion

    public void SetEquipBag(int type, int index)
    {
        showingType = type;
        currentIndex = index;
        txt_title.text = PnlEquip.Instance.GetTypeName(type);
        UpdateShowingItem();
    }

    void UpdateShowingItem()
    {
        scrl_normal.SetActive(showingType != 4);
        scrl_magic.SetActive(showingType == 4);

        List<PlayerItem> itemList = BagManager.Instance.GetItemList(showingType);
        EquipSelect[] selectList = showingType != 4 ? ctt_normal.GetComponentsInChildren<EquipSelect>(true) : ctt_magic.GetComponentsInChildren<EquipSelect>(true);
        //Debug.Log("1 selectList.Length = " + selectList.Length);

        int i;
        for (i = 0; i < itemList.Count; i++)
        {
            /* 已有创建好的 EquipSelect */
            if (i < selectList.Length)
            {
                selectList[i].SetSelect(itemList[i], showingType, currentIndex);
            }
            /* item 数量偏多，创建新的 EquipSelect */
            else
            {
                EquipSelect newSelect = showingType != 4 ? Instantiate(prefeb_normal, ctt_normal).GetComponent<EquipSelect>() : Instantiate(prefeb_magic, ctt_magic).GetComponent<EquipSelect>();
                newSelect.SetSelect(itemList[i], showingType, currentIndex);
                newSelect.GetComponent<Toggle>().group = GetComponent<ToggleGroup>();
            }
        }

        /* item 数量偏少，不显示多余的 EquipSelect */
        while (i < selectList.Length)
        {
            selectList[i].SetSelect(null, showingType, currentIndex);
            i++;
        }


        /* set navigation */
        if (showingType != 4) SetNormalNavigation();
        else SetMagicNavigation();

        /* auto select */
        AutoSelect();
    }

    void SetNormalNavigation()
    {
        int itemCount = BagManager.Instance.GetItemList(showingType).Count;
        EquipSelect[] selectList = ctt_normal.GetComponentsInChildren<EquipSelect>(false);
        //Debug.Log("SetNormalNavigation() > selectList.Length = " + selectList.Length);

        for (int i = 0; i < selectList.Length; i++)
        {
            Navigation navi = new Navigation();
            int u, d, l, r;

            navi.mode = Navigation.Mode.Explicit;

            if (i - 5 < 0)
            {
                /* 在第一排 */
                u = itemCount - 1;
                u = u / 5 * 5 + i % 5;
                while (u >= itemCount) u--;
            }
            else u = i - 5;

            if (i + 5 >= itemCount)
            {
                /* 在最后1排 */
                if ((itemCount - 1) / 5 == i / 5) d = i % 5;
                /* 在倒数第2排 */
                else d = itemCount - 1;
            }
            else d = i + 5;

            if (i - 1 < 0) l = itemCount > 4 ? 4 : itemCount - 1;
            if (i % 5 == 0)
            {
                l = i / 5 * 5 + 4;
                while (l >= itemCount) l--;
            }
            else l = i - 1;

            if (i + 1 >= itemCount) r = i / 5 * 5;
            else r = i + 1;

            //Debug.Log(u + " " + d + " " + l + " " + r);
            navi.selectOnUp = selectList[u].GetComponent<Toggle>();
            navi.selectOnDown = selectList[d].GetComponent<Toggle>();
            navi.selectOnLeft = selectList[l].GetComponent<Toggle>();
            navi.selectOnRight = selectList[r].GetComponent<Toggle>();
            selectList[i].GetComponent<Toggle>().navigation = navi;
        }
    }
    void SetMagicNavigation()
    {
        int itemCount = BagManager.Instance.GetItemList(showingType).Count;
        EquipSelect[] selectList = ctt_magic.GetComponentsInChildren<EquipSelect>(false);
        //Debug.Log("SetMagicNavigation() > selectList.Length = " + selectList.Length);

        for (int i = 0; i < selectList.Length; i++)
        {
            Navigation navi = new Navigation();
            int u, d;

            navi.mode = Navigation.Mode.Explicit;

            u = i == 0 ? itemCount - 1 : i - 1;
            d = i == itemCount - 1 ? 0 : i + 1;

            //Debug.Log(u + " " + d);
            navi.selectOnUp = selectList[u].GetComponent<Toggle>();
            navi.selectOnDown = selectList[d].GetComponent<Toggle>();
            selectList[i].GetComponent<Toggle>().navigation = navi;

        }
    }
    void AutoSelect()
    {
        EquipSelect[] selectList = showingType != 4 ? ctt_normal.GetComponentsInChildren<EquipSelect>(false) : ctt_magic.GetComponentsInChildren<EquipSelect>(false);

        if (selectList.Length == 0)
        {
            PnlEquip.Instance.UpdateRight(null);
            msg_blank.SetActive(true);
            return;
        }
        msg_blank.SetActive(false);


        foreach (var item in selectList)
        {
            item.GetComponent<Toggle>().isOn = false;
        }
        for (int i = 0; i < selectList.Length; i++)
        {
            if (selectList[i].isCur)
            {
                selectList[i].GetComponent<Toggle>().isOn = true;
                selectList[i].GetComponent<Toggle>().Select();
                return;
            }
        }

        selectList[0].GetComponent<Toggle>().isOn = true;
        selectList[0].GetComponent<Toggle>().Select();
    }

}
