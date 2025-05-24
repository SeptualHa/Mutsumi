using GDT;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipCharm : MonoBehaviour
{
    public static EquipCharm Instance;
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
    }
    private void Start()
    {
        InitiateData(); // 后面记得移至awake()
        InitiateCharmsEffect();
    }
    void InitiateData()
    {
        equippedCharms = PlayerDataManager.Instance.ActivePlayerData.EquipCharms;
    }
    void SaveData()
    {
        //PlayerDataManager.Instance.ActivePlayerData.EquipCharms = equippedCharms;
        PlayerDataManager.Instance.Save();
    }

    [SerializeField] private PlayerItem[] equippedCharms;

    void InitiateCharmsEffect()
    {
        foreach (var item in equippedCharms)
        {
            if (item == null || item.Id == 0) continue;
            ActivateCharmEffect(item.Id);
        }
    }

    void ActivateCharmEffect(int id)
    {
        DRItem dRItem = TableManager.Instance.ItemTable.GetData(id);
        if (dRItem.Type != 3) return;
        Debug.Log(">>> activate charm effect: " + dRItem.Name);
        AnyEffect.Instance.anyEffects[EAnyEffect.ADD_BUFF].Invoke(dRItem.OnUseArg);
    }
    void InactivateCharmEffect(int id)
    {
        DRItem dRItem = TableManager.Instance.ItemTable.GetData(id);
        if (dRItem.Type != 3) return;
        Debug.Log(">>> activate charm effect: " + dRItem.Name);
        AnyEffect.Instance.anyEffects[EAnyEffect.REMOVE_BUFF].Invoke(dRItem.OnUseArg);
    }


    /* 装备界面 */
    public PlayerItem GetEquipItem(int index)
    {
        if (index >= equippedCharms.Length) return new PlayerItem(0, 0);
        return equippedCharms[index];
    }
    public int IncludeItem(int id)
    {
        for (int i = 0; i < equippedCharms.Length; i++)
        {
            if (equippedCharms[i] != null && equippedCharms[i].Id == id) return i;
        }
        return -1;
    }
    public bool IsItemAtIndex(int id, int index)
    {
        if (equippedCharms[index] == null) return false;
        return equippedCharms[index].Id == id;
    }
    public void EquipItemToIndex(PlayerItem item, int index)
    {
        int i = IncludeItem(item.Id);
        //Debug.Log($"item.id = {item.Id} || i = {i}");
        if (i == index)
        {
            /* 取消当前格子装备的道具 */
            InactivateCharmEffect(item.Id);
            equippedCharms[i] = null;
        }
        else if (i >= 0)
        {
            /* 交换两个格子的装备 */
            equippedCharms[i] = equippedCharms[index];
            equippedCharms[index] = item;
        }
        if (i == -1)
        {
            /* 装备此道具 */
            if (equippedCharms[index] != null && equippedCharms[index].Id != 0) InactivateCharmEffect(equippedCharms[index].Id);
            ActivateCharmEffect(item.Id);
            equippedCharms[index] = item;
        }

        SaveData();
    }
}
