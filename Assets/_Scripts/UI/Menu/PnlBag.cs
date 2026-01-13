using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PnlBag : MonoBehaviour
{
    public static PnlBag Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }


    [SerializeField] int showingType; // 2物品，3护符，4魔法，5特殊物品
    //[SerializeField] int[] selectIndex = new int[4];

    [Header("LEFT")]
    public int currentToggleIndex; // item type顺序：2,5,3,4
    public List<Toggle> toggles = new List<Toggle>();
    public GameObject scrl_normal;
    public GameObject scrl_magic;
    public Transform ctt_normal;
    public Transform ctt_magic;
    public GameObject prefeb_normal;
    public GameObject prefeb_magic;
    [Space]
    public GameObject msg_blank;

    [Header("RIGHT")]
    public TMP_Text txt_namebg;
    public TMP_Text txt_name;
    public TMP_Text txt_type;
    public TMP_Text txt_count;
    public TMP_Text txt_descripion1;
    public TMP_Text txt_descripion2;
    [Space]
    public GameObject cost_for_magic;
    public TMP_Text txt_cost;
    public Color color1, color2;

    private void Start()
    {
        InitiateToggleOn();
    }

    private void OnEnable()
    {
        SetBagShowingType(true);

        AddInputEvents();
    }
    private void OnDisable()
    {
        RemoveInputEvents();
    }
    void AddInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddLR2Action(LastToggle, NextToggle);
        InputController.Instance.AddCancelAction(UICancel);
    }
    void RemoveInputEvents()
    {
        if (!InputController.Instance) return;
        InputController.Instance.AddLR2Action(LastToggle, NextToggle, false);
        InputController.Instance.AddCancelAction(UICancel, false);
    }

    #region input事件

    void LastToggle(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        int cur = currentToggleIndex;
        DoLastToggle();

        void DoLastToggle()
        {
            int target = cur == 0 ? toggles.Count - 1 : cur - 1;
            if (toggles[target].gameObject.activeInHierarchy)
            {
                SwitchToggleOn(target);
            }
            else
            {
                cur = target;
                DoLastToggle();
            }
        }
    }
    void NextToggle(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        int cur = currentToggleIndex;
        DoNextToggle();

        void DoNextToggle()
        {
            int target = cur == toggles.Count - 1 ? 0 : cur + 1;
            if (toggles[target].gameObject.activeInHierarchy)
            {
                SwitchToggleOn(target);
            }
            else
            {
                cur = target;
                DoNextToggle();
            }
        }
    }
    void UICancel(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        UIMenuController.Instance.UIExit();
    }

    #endregion

    void InitiateToggleOn()
    {
        foreach (var toggle in toggles)
        {
            toggle.isOn = true;
            toggle.isOn = false;
        }
        SwitchToggleOn(0);
    }

    void SwitchToggleOn(int index)
    {
        currentToggleIndex = index;
        toggles[currentToggleIndex].isOn = true;
    }

    /* toggles 事件调用 */
    public void SetBagShowingType(bool isOn)
    {
        Debug.Log("SetBagShowingType 1");
        if (!isOn) return;
        Debug.Log("SetBagShowingType 2");

        for (int i = 0; i < toggles.Count; i++)
        {
            if (toggles[i].isOn == true)
            {
                currentToggleIndex = i;
                switch (i)
                {
                    case 0: showingType = 2; break;
                    case 1: showingType = 5; break;
                    case 2: showingType = 3; break;
                    case 3: showingType = 4; break;
                    default: break;
                }
                break;
            }
        }

        UpdateShowingItem();
    }

    void UpdateShowingItem()
    {
        scrl_normal.SetActive(showingType != 4);
        scrl_magic.SetActive(showingType == 4);

        List<PlayerItem> itemList = BagManager.Instance.GetItemList(showingType);
        BagSelect[] selectList = showingType != 4 ? ctt_normal.GetComponentsInChildren<BagSelect>(true) : ctt_magic.GetComponentsInChildren<BagSelect>(true);
        //Debug.Log("1 selectList.Length = " + selectList.Length);

        int i;
        for (i = 0; i < itemList.Count; i++)
        {
            /* 已有创建好的 EquipSelect */
            if (i < selectList.Length)
            {
                selectList[i].SetSelect(itemList[i], showingType);
            }
            /* item 数量偏多，创建新的 EquipSelect */
            else
            {
                BagSelect newSelect = showingType != 4 ? Instantiate(prefeb_normal, ctt_normal).GetComponent<BagSelect>() : Instantiate(prefeb_magic, ctt_magic).GetComponent<BagSelect>();
                newSelect.SetSelect(itemList[i], showingType);
                newSelect.GetComponent<Toggle>().group = GetComponent<ToggleGroup>();
            }
        }

        /* item 数量偏少，不显示多余的 EquipSelect */
        while (i < selectList.Length)
        {
            selectList[i].SetSelect(null, showingType);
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
        BagSelect[] selectList = ctt_normal.GetComponentsInChildren<BagSelect>(false);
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
        BagSelect[] selectList = ctt_magic.GetComponentsInChildren<BagSelect>(false);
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
        Debug.Log("AutoSelect");
        BagSelect[] selectList = showingType != 4 ? ctt_normal.GetComponentsInChildren<BagSelect>(false) : ctt_magic.GetComponentsInChildren<BagSelect>(false);

        if (selectList.Length == 0)
        {
            UpdateRight(null);
            msg_blank.SetActive(true);
            return;
        }
        msg_blank.SetActive(false);

        foreach (var item in selectList)
        {
            item.GetComponent<Toggle>().isOn = false;
        }

        selectList[0].GetComponent<Toggle>().Select();
    }


    /* 更新right面板 */
    public void UpdateRight(PlayerItem pItem)
    {
        if (pItem == null || pItem.Id == 0)
        {
            txt_namebg.text = "未选择";
            txt_name.text = txt_namebg.text;
            txt_type.text = "-";
            txt_count.text = "-";
            txt_descripion1.gameObject.SetActive(false);

            cost_for_magic.SetActive(false);
        }
        else
        {
            txt_namebg.text = TableManager.tables.TbItem.Get(pItem.Id).Name;
            txt_name.text = txt_namebg.text;
            txt_type.text = GetTypeName(TableManager.tables.TbItem.Get(pItem.Id).Type);
            txt_count.text = pItem.Count.ToString();

            string[] descriptions = TableManager.tables.TbItem.Get(pItem.Id).Description.Split('&');
            txt_descripion1.text = descriptions[0].Replace("\\n", "\n");
            txt_descripion2.text = descriptions.Length > 1 ? descriptions[1].Replace("\\n", "\n") : "";

            txt_descripion1.gameObject.SetActive(true);

            if (pItem.Id / 1000 == 14)
            {
                cost_for_magic.SetActive(true);
                int[] cost = TableManager.tables.TbItem.Get(pItem.Id).UseCost.ToArray();
                if (cost[0] == 999)
                {
                    txt_cost.color = color2;
                    txt_cost.text = cost[1] + "%";
                }
                else
                {
                    txt_cost.color = color1;
                    txt_cost.text = cost[1].ToString();
                }
            }
            else cost_for_magic.SetActive(false);
        }

    }
    string GetTypeName(int type)
    {
        switch (type)
        {
            case 0: return "货币";
            case 1: return "能力";
            case 2: return "物品";
            case 3: return "护符";
            case 4: return "言叶";
            case 5: return "特殊物品";
            case 6: return "乐谱";
            default: return "-";
        }
    }
}
