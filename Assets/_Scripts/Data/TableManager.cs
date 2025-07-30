using GDT;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class TableManager : MonoBehaviour
{
    private static TableManager instance;
    public static TableManager Instance
    {
        get { return instance; }
    }

    public DataTable<DRItem> ItemTable;
    public DataTable<DRWeapon> WeaponTable;
    public DataTable<DRWeaponLevel> WeaponLevelTable;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }

        LoadLocalizationDic("Default");
        LoadItemTable();
        LoadWeaponTable();
    }


    void LoadLocalizationDic(string lang)
    {
        Debug.Log("LoadLocalizationDic");
        DataTableManager.Inst.LoadLocalizationDic(lang);
    }

    void LoadItemTable()
    {
        DataTableManager.Inst.LoadDataTable<DRItem>();
        ItemTable = DataTableManager.Inst.GetDataTable<DRItem>();
    }
    void LoadWeaponTable()
    {
        DataTableManager.Inst.LoadDataTable<DRWeapon>();
        WeaponTable = DataTableManager.Inst.GetDataTable<DRWeapon>();
        DataTableManager.Inst.LoadDataTable<DRWeaponLevel>();
        WeaponLevelTable = DataTableManager.Inst.GetDataTable<DRWeaponLevel>();
    }
}

/*
// 加载数据
DataTableManager.Inst.LoadLocalizationDic("Default");
DataTableManager.Inst.LoadDataTable<DRForTest>();

// 获取数据
DataTable<DRForTest> table = DataTableManager.Inst.GetDataTable<DRForTest>();
DRForTest test1 = table.GetData(1);*/