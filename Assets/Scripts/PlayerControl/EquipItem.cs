using GDT;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class EquipItem : MonoBehaviour
{
    public static EquipItem Instance;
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
        ResetCurrentItem();
    }
    void InitiateData()
    {
        equippedItems = PlayerDataManager.Instance.ActivePlayerData.EquipItems;
    }
    void SaveData()
    {
        //PlayerDataManager.Instance.ActivePlayerData.EquipItems = equippedItems;
        PlayerDataManager.Instance.Save();
    }

    private Animator animator;

    [SerializeField] private PlayerItem[] equippedItems;
    private int equippedCount
    {
        get
        {
            int i = 0;
            foreach (var item in equippedItems)
            {
                if (item != null && item.Id != 0) i++;
            }
            return i;
        }
    }

    [SerializeField] private int currentItemIndex;
    private DRItem currentDRItem;


    void ResetCurrentItem()
    {
        currentItemIndex = -1;
        if (equippedCount == 0)
        {
            currentDRItem = null;
            UIItemController.Instance.UpdateItems();
        }
        else
        {
            SwitchNextItem();
        }
    }

    void SetCurrentItem(int index = 0)
    {
        //Debug.Log("current item index = " + index);
        currentItemIndex = index;
        if (index > -1) currentDRItem = TableManager.Instance.ItemTable.GetData(equippedItems[currentItemIndex].Id);

        UIItemController.Instance.UpdateItems();
        //PlayerController.Instance.OverrideAnimator("item", (AnimationClip)Resources.Load(currentDRItem.AnimClip));
    }

    public void SwitchNextItem()
    {
        if (equippedCount == 1 && currentItemIndex > -1 && equippedItems[currentItemIndex] != null && equippedItems[currentItemIndex].Id != 0) return;
        SetCurrentItem(FindNextItemIndex());
    }
    int FindNextItemIndex()
    {
        int nextIndex = currentItemIndex;
        for (int i = 0; i < equippedItems.Length; i++)
        {
            nextIndex = nextIndex == equippedItems.Length - 1 ? 0 : nextIndex + 1;
            if (equippedItems[nextIndex] != null && equippedItems[nextIndex].Id != 0)
            {
                return nextIndex;
            }
        }
        return -1;
    }
    public void SwitchLastItem()
    {
        if (equippedCount <= 1 && currentItemIndex > -1 && equippedItems[currentItemIndex] != null && equippedItems[currentItemIndex].Id != 0) return;
        SetCurrentItem(FindLastItemIndex());
    }
    int FindLastItemIndex()
    {
        int lastIndex = currentItemIndex;
        for (int i = 0; i < equippedItems.Length; i++)
        {
            lastIndex = lastIndex == 0 ? equippedItems.Length - 1 : lastIndex - 1;
            if (equippedItems[lastIndex] != null && equippedItems[lastIndex].Id != 0)
            {
                return lastIndex;
            }
        }
        return -1;
    }

    public bool CheckUsable(bool air)
    {
        /* 检查有无道具 */
        if (currentItemIndex < 0) return false;
        /* 检查道具数量 > 0 */
        if (equippedItems[currentItemIndex].Count == 0) return false;
        /* 检查道具是否可用 */
        if (!currentDRItem.Usable) return false;
        /* 检查道具在空中或地面是否可用 */
        if (air && !currentDRItem.UsableAir) return false;
        if (!air && !currentDRItem.UsableGround) return false;
        return true;
    }

    /* 动画事件 */
    public void OnUse()
    {
        /*if (!currentDRItem.Usable) return;
        if (air && !currentDRItem.UsableAir)
        {
            Debug.Log("不能在空中使用 " + currentDRItem.Name);
            return;
        }*/

        Debug.Log(">>> use item: " + currentDRItem.Name);
        AnyEffect.Instance.anyEffects[(EAnyEffect)Enum.Parse(typeof(EAnyEffect), currentDRItem.OnUse)].Invoke(currentDRItem.OnUseArg);
        BagManager.Instance.UpdatePlayerItems(equippedItems[currentItemIndex].Id, -1);
    }

    public void PlayItemAnimation()
    {
        animator.Play(currentDRItem.AnimClip);
    }
    public void EndItemAnimation()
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

    /* 物品变化影响 */
    public void CheckEquipItem(int id, int count)
    {
        foreach (var item in equippedItems)
        {
            if (item.Id == id)
            {
                item.Count = count;
                /* 物品数量变为0，且物品不能自动补充 */
                if (count <= 0 && !TableManager.Instance.ItemTable.GetData(id).AutoSupply)
                {
                    /* 从装备里移除，切换当前item（并更新ui） */
                    item.Id = 0;
                    SwitchNextItem();
                }
                else if (item.Equals(equippedItems[currentItemIndex]))
                {
                    /* 更新UI显示数量 */
                    UIItemController.Instance.UpdateCurrentItemCount(count.ToString());
                }
            }
        }

    }

    /* UI */

    /* 左下角装备道具 - 当前道具 */
    public bool GetCurrentItem(out string name, out string count, out string imgPath)
    {
        if (currentItemIndex > -1)
        {
            name = currentDRItem.Name;
            count = equippedItems[currentItemIndex].Count.ToString();
            imgPath = currentDRItem.Image;
            return true;
        }
        else
        {
            name = string.Empty;
            count = string.Empty;
            imgPath = string.Empty;
            return false;
        }
    }
    /* 左下角装备道具 - 前后可切换道具 */
    public bool GetNextItem(out string nextImgPath, out string lastImgPath)
    {
        if (equippedCount <= 1)
        {
            nextImgPath = string.Empty;
            lastImgPath = string.Empty;
            return false;
        }
        else
        {
            nextImgPath = TableManager.Instance.ItemTable.GetData(equippedItems[FindNextItemIndex()].Id).Image;
            lastImgPath = TableManager.Instance.ItemTable.GetData(equippedItems[FindLastItemIndex()].Id).Image;
            return true;
        }
    }

    /* 装备界面 */
    public PlayerItem GetEquipItem(int index)
    {
        if (index >= equippedItems.Length) return null;
        return equippedItems[index];
    }
    public int IncludeItem(int id)
    {
        for (int i = 0; i < equippedItems.Length; i++)
        {
            if (equippedItems[i] != null && equippedItems[i].Id == id) return i;
        }
        return -1;
    }
    public bool IsItemAtIndex(int id, int index)
    {
        if (equippedItems[index] == null) return false;
        return equippedItems[index].Id == id;
    }
    public void EquipItemToIndex(PlayerItem item, int index)
    {
        int i = IncludeItem(item.Id);

        if (i == index)
        {
            /* 取消当前格子装备的道具 */
            equippedItems[i] = null;
        }
        else if (i >= 0)
        {
            /* 交换两个格子的装备 */
            equippedItems[i] = equippedItems[index];
            equippedItems[index] = item;
        }
        if (i == -1)
        {
            /* 装备此道具 */
            equippedItems[index] = item;
        }

        ResetCurrentItem();

        UIItemController.Instance.UpdateItems();

        SaveData();
    }
}
