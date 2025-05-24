using GDT;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipMagic : MonoBehaviour
{
    public static EquipMagic Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }

        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        InitiateData(); // 后面记得移至awake()
        UpdateDRItems();
        UIMagicController.Instance.UpdateMagics();
        UpdateHasEnoughDust();
    }
    void InitiateData()
    {
        equippedMagics = PlayerDataManager.Instance.ActivePlayerData.EquipMagics;
    }
    void SaveData()
    {
        //PlayerDataManager.Instance.ActivePlayerData.EquipMagics = equippedMagics;
        PlayerDataManager.Instance.Save();
    }


    private Animator animator;

    public int usingIndex;
    [SerializeField] private PlayerItem[] equippedMagics;
    private DRItem[] equippedDRItems = new DRItem[4];
    [SerializeField] private bool[] hasEnoughDust = new bool[4];


    void UpdateDRItems()
    {
        for (int i = 0; i < equippedMagics.Length; i++)
        {
            if (equippedMagics[i] == null || equippedMagics[i].Id == 0)
            {
                equippedDRItems[i] = null;
                continue;
            }
            Debug.Log($"EquipMagic > UpdateDRItems {i} : {equippedMagics[i].Id}");
            if (TableManager.Instance == null) Debug.Log("TableManager.Instance == null");
            equippedDRItems[i] = TableManager.Instance.ItemTable.GetData(equippedMagics[i].Id);
        }
    }

    public void UpdateHasEnoughDust(int mode = 0) // 0:检测所有  1:检测hp  2:检测道具 10002
    {
        for (int i = 0; i < equippedMagics.Length; i++)
        {
            if (equippedMagics[i] == null || equippedMagics[i].Id == 0)
            {
                hasEnoughDust[i] = false;
                continue;
            }

            if (equippedDRItems[i].UseCost[0] == 999)
            {
                /* 检测 hp */
                if (mode != 2) hasEnoughDust[i] = PlayerLifeController.Instance.HpMoreThan(equippedDRItems[i].UseCost[1]);
            }
            else
            {
                /* 检测道具 10002 */
                if (mode != 1) hasEnoughDust[i] = BagManager.Instance.DustMoreThan(equippedDRItems[i].UseCost[1]);
            }
        }

        /* 更新UI mask */
        UIMagicController.Instance.UpdateMagicsHasEnoughDust(hasEnoughDust);
    }


    public bool CheckUsable(int index,bool air)
    {
        /* 检查有无装备魔法或 cost 是否足够 */
        if (!hasEnoughDust[index]) return false;
        /* 检查魔法是否是 mtm 或 mts 专用 */
        if ((equippedDRItems[index].UsableChar == 1 && PlayerController.Instance.IsMortis)
            || (equippedDRItems[index].UsableChar == 2 && !PlayerController.Instance.IsMortis))
            return false;
        /* 检查魔法在空中或地面是否可用 */
        if (air && !equippedDRItems[index].UsableAir) return false;
        if (!air && !equippedDRItems[index].UsableGround) return false;
        usingIndex = index;
        return true;
    }

    public bool TryUseMagic(int index)
    {
        return UIMagicDialogController.Instance.TryUseMagic(equippedDRItems[index]);
        //AnyEffect.Instance.anyEffects[(EAnyEffect)Enum.Parse(typeof(EAnyEffect), currentDRItem.OnUse)].Invoke(currentDRItem.OnUseArg);
        //BagManager.Instance.UpdatePlayerItems(equippedItems[currentItemIndex].Id, -1);
    }

    public void PlayMagicAnimation(bool ground)
    {
        animator.Play(ground ? "magic_1" : "magic_2");
    }
    public void EndMagicAnimation()
    {
        animator.Play("blank");
    }
    public bool IsAnimationEnd()
    {
        return /*animator.GetCurrentAnimatorStateInfo(0).IsName(currentDRItem.AnimClip) && */animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.99f;
    }
    public void PlayHurtAnimation()
    {
        animator.Play("hurt");
    }


    /* state UI */
    public void GetMagicsInfo(out string[] names, out bool[] isSpMagic, out int[] costs, out bool[] isHpCost)
    {
        names = new string[4];
        isSpMagic = new bool[4];
        costs = new int[4];
        isHpCost = new bool[4];

        for (int i = 0; i < equippedMagics.Length; i++)
        {
            if (equippedMagics[i] == null || equippedMagics[i].Id == 0) continue;

            names[i] = equippedDRItems[i].Name;
            isSpMagic[i] = equippedDRItems[i].Id % 1000 > 900;
            costs[i] = equippedDRItems[i].UseCost[1];
            isHpCost[i] = equippedDRItems[i].UseCost[0] == 999;
        }
    }

    /* 装备界面 */
    public PlayerItem GetEquipItem(int index)
    {
        if (index >= equippedMagics.Length) return null;
        return equippedMagics[index];
    }
    public int IncludeItem(int id)
    {
        for (int i = 0; i < equippedMagics.Length; i++)
        {
            if (equippedMagics[i] != null && equippedMagics[i].Id == id) return i;
        }
        return -1;
    }
    public bool IsItemAtIndex(int id, int index)
    {
        if (equippedMagics[index] == null) return false;
        return equippedMagics[index].Id == id;
    }
    public void EquipItemToIndex(PlayerItem item, int index)
    {
        int i = IncludeItem(item.Id);

        if (i == index)
        {
            /* 取消当前格子装备的道具 */
            equippedMagics[i] = null;
        }
        else if (i >= 0)
        {
            /* 交换两个格子的装备 */
            equippedMagics[i] = equippedMagics[index];
            equippedMagics[index] = item;
        }
        if (i == -1)
        {
            /* 装备此道具 */
            equippedMagics[index] = item;
        }

        UpdateDRItems();
        UIMagicController.Instance.UpdateMagics();
        UpdateHasEnoughDust();

        SaveData();
    }
}
