using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GDT;

public class TestMono : MonoBehaviour
{
    void Start()
    {
        string logstr = "";

        // 加载数据
        logstr += "加载多语言 --  Default";
        DataTableManager.Inst.LoadLocalizationDic("Default");
        logstr += "\n加载数据 --  DRForTest";
        DataTableManager.Inst.LoadDataTable<DRForTest>();

        // 获取数据
        DataTable<DRForTest> table = DataTableManager.Inst.GetDataTable<DRForTest>();
        DRForTest test1 = table.GetData(1);
        logstr += "\n显示数据 --  ForTest, Id=1";
        logstr += "\nProperty_different:" + test1.Property_different + "    " + test1.Property_different.GetType();
        logstr += "\nProperty_outputKey:" + test1.Property_outputKey + "    " + test1.Property_outputKey.GetType();
        logstr += "\nProperty1:" + test1.Property1 + "    " + test1.Property1.GetType();
        logstr += "\nProperty2:" + test1.Property2 + "    " + test1.Property2.GetType();
        logstr += "\nProperty3:" + test1.Property3 + "    " + test1.Property3.GetType();
        logstr += "\nProperty4:" + test1.Property4 + "    " + test1.Property4.GetType();
        logstr += "\nProperty5:" + test1.Property5 + "    " + test1.Property5.GetType();
        logstr += "\nProperty6:" + test1.Property6 + "    " + test1.Property6.GetType();
        logstr += "\nProperty7:" + test1.Property7 + "    " + test1.Property7.GetType();

        Debug.Log(logstr);
    }
}
