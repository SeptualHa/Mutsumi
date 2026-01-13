using SimpleJSON;
using System.IO;
using UnityEngine;

public class TableManager : MonoBehaviour
{
    public static cfg.Tables tables;

    void Awake()
    {
        string gameConfDir = "Assets/Data/Configs"; // 替换为gen.bat中outputDataDir指向的目录
        tables = new cfg.Tables(fileName => JSON.Parse(File.ReadAllText($"{gameConfDir}/{fileName}.json")));
    }


    void LoadLocalizationDic(string lang)
    {
        Debug.Log("LoadLocalizationDic");
        DataTableManager.Inst.LoadLocalizationDic(lang);
    }

    /*
    void LoadItemTable()
    {
        DataTable<DRItem> ItemTable;
        DataTableManager.Inst.LoadDataTable<DRItem>();
        ItemTable = DataTableManager.Inst.GetDataTable<DRItem>();
    }
    */
}