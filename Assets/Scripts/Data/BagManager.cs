using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerItem
{
    public int Id;
    public int Count;
    public bool NewGet;
    public PlayerItem(int id, int count)
    {
        Id = id;
        Count = count;
        NewGet = true;
        if (Id == 10001) UICoinController.Instance.UpdateCoinCount(Count);
        if (Id == 10002) UIDustController.Instance.UpdateDustCount(Count);
    }

    public void UpdateCount(int count)
    {
        /* 增减已有物品 */
        Count += count;
        if (Count < 0)
        {
            Count = 0;
        }
        CheckOther();
    }

    public void UpdateCountTo(int count)
    {
        Count = count;
        CheckOther();
    }

    void CheckOther()
    {
        if (Id == 10001) UICoinController.Instance.UpdateCoinCount(Count);
        else if (Id == 10002)
        {
            EquipMagic.Instance.UpdateHasEnoughDust(2);
            UIDustController.Instance.UpdateDustCount(Count);
        }
        else EquipItem.Instance.CheckEquipItem(Id, Count);
    }
}


public class BagManager : MonoBehaviour
{
    public static BagManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void Start()
    {
        InitiateData();
        InitiateUICoin();
        InitiateUIDust();
    }
    void InitiateData()
    {
        PlayerItems = PlayerDataManager.Instance.ActivePlayerData.PlayerItems;
    }
    void SaveData()
    {
        PlayerDataManager.Instance.Save();
    }

    public List<PlayerItem> PlayerItems;


    /* showPromptType : 0-不显示，1-侧边显示，2-重要显示*/
    public void UpdatePlayerItems(int id, int count, int showPromptType = 0)
    {
        if (count == 0)
        {
            return;
        }

        /* 显示prompt */
        if (count > 0)
        {
            switch (showPromptType)
            {
                case 0: break;
                case 1:
                    UISidePrompt.Instance.TryShowNewPrompt(TableManager.Instance.ItemTable.GetData(id).Name, count.ToString());
                    break;
                case 2:
                    UISidePrompt.Instance.TryShowNewPrompt(TableManager.Instance.ItemTable.GetData(id).Name, count.ToString());
                    break;
                default: break;
            }
        }


        int i;
        for (i = 0; i < PlayerItems.Count; i++)
        {
            // 物品已拥有
            if (PlayerItems[i].Id.Equals(id))
            {
                /* 更新已有物品 */
                PlayerItems[i].UpdateCount(count);

                /* 物品数量变为0，且物品不能自动补充 */
                if (PlayerItems[i].Count <= 0 && !TableManager.Instance.ItemTable.GetData(id).AutoSupply)
                {
                    /* 从背包里移除 */
                    Debug.Log("物品用尽，从背包移除：" + PlayerItems[i].Id);
                    //PlayerItems.Remove(PlayerItems[i]);
                }

                SaveData();
                return;
            }
            // 物品未拥有，记录插入位置
            if (PlayerItems[i].Id > id) break;
        }

        // 物品未拥有
        if (count < 0) return;

        /* 获得新物品 */
        //PlayerItems.Add(new PlayerItem(id, count));
        PlayerItems.Insert(i, new PlayerItem(id, count));
        SaveData();
    }

    void InitiateUICoin()
    {
        int count = 0;
        for (int i = 0; i < PlayerItems.Count; i++)
        {
            if (PlayerItems[i].Id.Equals(10001))
            {
                count = PlayerItems[i].Count;
                break;
            }
        }
        UICoinController.Instance.InitiateCoin(count.ToString());
    }
    void InitiateUIDust()
    {
        int count = 0;
        for (int i = 0; i < PlayerItems.Count; i++)
        {
            if (PlayerItems[i].Id.Equals(10002))
            {
                count = PlayerItems[i].Count;
                break;
            }
        }
        UIDustController.Instance.InitiateDust(count.ToString());
    }

    public List<PlayerItem> GetItemList(int type)
    {
        List<PlayerItem> list = new List<PlayerItem>();
        foreach (PlayerItem item in PlayerItems)
        {
            if (item.Id % 10000 / 1000 == type)
            {
                list.Add(item);
            }
            else if (item.Id % 10000 / 1000 > type)
            {
                break;
            }
        }

        return list;
    }

    public bool DustMoreThan(int cost)
    {
        int count = 0;
        for (int i = 0; i < PlayerItems.Count; i++)
        {
            if (PlayerItems[i].Id.Equals(10002))
            {
                count = PlayerItems[i].Count;
                break;
            }
        }
        return count >= cost;
    }
}
