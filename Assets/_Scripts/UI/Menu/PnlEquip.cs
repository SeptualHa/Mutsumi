using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class PnlEquip : MonoBehaviour
{
    public static PnlEquip Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }


    //[SerializeField]int selectedItemId;

    [Header("LEFT")]
    public GameObject EquipSlots;
    public EquipBag equipBag;
    [Space]
    public List<EquipSlot> CharmSlots;
    public List<EquipSlot> ItemSlots;
    public List<EquipSlot> MagicSlots;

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

    private void OnEnable()
    {
        EquipSlots.SetActive(true);
        equipBag.gameObject.SetActive(false);

        InitiateSlots();
        AutoSelect();

        AddInputEvents();

        CheckSlotsNavi();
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

    public void ReturnFromOther()
    {
        EquipSlots.SetActive(true);
        InitiateSlots();
        AutoSelect();
        AddInputEvents();
        //UIMenuController.Instance.ReturnFromOther();
    }

    #region input事件


    void UISubmit(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnSubmit();
    }
    /* 按下z，或者鼠标点击 */
    public void OnSubmit()
    {
        for (int i = 0; i < CharmSlots.Count; i++)
        {
            if (CharmSlots[i].GetComponent<Toggle>().isOn)
            {
                /* 打开 charm 选择面板 */
                //Debug.Log("打开 charm 选择面板 index = " + i);
                EquipSlots.SetActive(false);
                //RemoveInputEvents();
                equipBag.SetEquipBag(3, i);
                equipBag.gameObject.SetActive(true);
                return;
            }
        }
        for (int i = 0; i < ItemSlots.Count; i++)
        {
            if (ItemSlots[i].GetComponent<Toggle>().isOn)
            {
                /* 打开 item 选择面板 */
                //Debug.Log("打开 item 选择面板 index = " + i);
                EquipSlots.SetActive(false);
                //RemoveInputEvents();
                equipBag.SetEquipBag(2, i);
                equipBag.gameObject.SetActive(true);

                return;
            }
        }
        for (int i = 0; i < MagicSlots.Count; i++)
        {
            if (MagicSlots[i].GetComponent<Toggle>().isOn)
            {
                /* 打开 magic 选择面板 */
                //Debug.Log("打开 magic 选择面板 index = " + i);
                EquipSlots.SetActive(false);
                //RemoveInputEvents();
                equipBag.SetEquipBag(4, i);
                equipBag.gameObject.SetActive(true);

                return;
            }
        }
    }
    void UICancel(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        UIMenuController.Instance.UIExit();
    }

    #endregion

    void AutoSelect()
    {
        for (int i = 0; i < CharmSlots.Count; i++)
        {
            if (CharmSlots[i].GetComponent<Toggle>().isOn)
            {
                CharmSlots[i].GetComponent<Toggle>().isOn = false;
                CharmSlots[i].GetComponent<Toggle>().isOn = true; // 刷新 Right
                CharmSlots[i].GetComponent<Toggle>().Select();
                return;
            }
        }
        for (int i = 0; i < ItemSlots.Count; i++)
        {
            if (ItemSlots[i].GetComponent<Toggle>().isOn)
            {
                ItemSlots[i].GetComponent<Toggle>().isOn = false;
                ItemSlots[i].GetComponent<Toggle>().isOn = true;
                ItemSlots[i].GetComponent<Toggle>().Select();
                return;
            }
        }
        for (int i = 0; i < MagicSlots.Count; i++)
        {
            if (MagicSlots[i].GetComponent<Toggle>().isOn)
            {
                MagicSlots[i].GetComponent<Toggle>().isOn = false;
                MagicSlots[i].GetComponent<Toggle>().isOn = true;
                MagicSlots[i].GetComponent<Toggle>().Select();
                return;
            }
        }
    }
    void InitiateSlots()
    {
        /* Charm */
        for (int i = 0; i < CharmSlots.Count; i++)
        {
            CharmSlots[i].SetSlot(EquipCharm.Instance.GetEquipItem(i));
        }

        /* Item */
        for (int i = 0; i < ItemSlots.Count; i++)
        {
            ItemSlots[i].SetSlot(EquipItem.Instance.GetEquipItem(i));
        }

        /* Magic */
        for (int i = 0; i < MagicSlots.Count; i++)
        {
            MagicSlots[i].SetSlot(EquipMagic.Instance.GetEquipItem(i));
        }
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
    public string GetTypeName(int type)
    {
        switch (type)
        {
            case 0: return "货币";
            case 1: return "能力";
            case 2: return "物品";
            case 3: return "护符";
            case 4: return "魔法";
            case 5: return "特殊物品";
            case 6: return "乐谱";
            default: return "-";
        }
    }

    public void CheckSlotsNavi()
    {
        Selectable up = PlayerDataManager.Instance.ActivePlayerData.UnlockMagic ? MagicSlots[3].GetComponent<Toggle>() : ItemSlots[0].GetComponent<Toggle>();
        Selectable down = PlayerDataManager.Instance.ActivePlayerData.UnlockMagic ? MagicSlots[0].GetComponent<Toggle>() : CharmSlots[0].GetComponent<Toggle>();

        foreach (var obj in CharmSlots)
        {
            Navigation nav = obj.GetComponent<Toggle>().navigation;
            nav.selectOnUp = up;
            obj.GetComponent<Toggle>().navigation = nav;
        }

        foreach (var obj in ItemSlots)
        {
            Navigation nav = obj.GetComponent<Toggle>().navigation;
            nav.selectOnDown = down;
            obj.GetComponent<Toggle>().navigation = nav;
        }
    }
}
