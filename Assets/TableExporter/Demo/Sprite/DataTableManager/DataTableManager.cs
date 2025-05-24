using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using UnityEditor;
using System;
using System.Reflection;

/// <summary>
/// 表格数据资源管理，为demo而准备，如果有发布需求需另做准备
/// </summary>
public class DataTableManager
{
    private static DataTableManager inst;
    /// <summary>
    /// 单例
    /// </summary>
    public static DataTableManager Inst
    {
        get
        {
            if (inst == null)
            {
                inst = new DataTableManager();
            }
            return inst;
        }
    }

    /// <summary>
    /// 资源加载路径
    /// </summary>
    private string dataPath = "Assets/Data/TableData/ExportData/{0}.txt";

    /// <summary>
    /// 资源加载路径
    /// </summary>
    private string langPath = "Assets/Data/TableData/ExportLang/{0}.xml";

    /// <summary>
    /// 资源加载路径
    /// </summary>
    private string dataCodePrefix = "DR";

    /// <summary>
    /// table字典
    /// </summary>
    /// <returns></returns>
    private Dictionary<Type, DataTableBase> tableDic = new Dictionary<Type, DataTableBase>();

    private Dictionary<string, string> langDic = new Dictionary<string, string>();

    /// <summary>
    /// 加载初始化本地化字典
    /// </summary>
    /// <param name="langName"></param>
    /// <returns></returns>
    public bool LoadLocalizationDic(string langName)
    {
        string curTextPath = string.Format(langPath, langName);
        TextAsset textAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(curTextPath);
        return Utils.XmlUtils.ParseDictionary(textAsset.text, langDic);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public string GetLocalizationString(string key)
    {
        string value = "";
        if (!langDic.TryGetValue(key, out value))
        {
            value = "No-key-" + key;
        }
        return value;
    }

    /// <summary>
    /// 加载表格资源
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public bool LoadDataTable<T>() where T : IData
    {
        Type type = typeof(T);
        return LoadDataTable(type);
    }

    /// <summary>
    /// 加载表格资源
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public bool LoadDataTable(Type type)
    {
        string fileName = type.Name;
        fileName = fileName.Substring(dataCodePrefix.Length, fileName.Length - dataCodePrefix.Length);
        string curTextPath = string.Format(dataPath, fileName);
        TextAsset textAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(curTextPath);
        return LoadDataTable(type, textAsset);
    }

    /// <summary>
    /// 加载资源
    /// </summary>
    /// <returns></returns>
    private bool LoadDataTable(Type dataType, TextAsset textAsset)
    {
        if (dataType == null)
        {
            Debug.LogError("LoadDataTable Error.dataType = null");
            return false;
        }
        if (textAsset == null)
        {
            Debug.LogError("LoadDataTable Error.textAsset = null");
            return false;
        }

        // 获取构造函数
        Type[] constructorParamTypes = new Type[0];
        object[] constructorParam = new Type[0];
        ConstructorInfo info = dataType.GetConstructor(constructorParamTypes);
        if (info == null)
        {
            Debug.LogError("LoadDataTable Error.info = null");
            return false;
        }

        // 获取表格
        Type tableBaseType = typeof(DataTable<>);
        Type tableType = tableBaseType.MakeGenericType(new Type[] { dataType });
        DataTableBase table = tableType.GetConstructors()?[0].Invoke(constructorParam) as DataTableBase;
        if (table == null)
        {
            Debug.LogError("LoadDataTable Error.table = null");
            return false;
        }

        // 解析数据
        table.Init(dataType.Name, dataType, ParseData(dataType, info, textAsset));
        tableDic.Add(dataType, table);
        return true;
    }

    /// <summary>
    /// 解析数据为字典Dictionary<int,type>
    /// </summary>
    /// <param name="type"></param>
    /// <param name="info"></param>
    /// <param name="textAsset"></param>
    /// <returns></returns>
    private object ParseData(Type type, ConstructorInfo info, TextAsset textAsset)
    {
        string[] dataLines = textAsset.text.Split('\n');
        Type[] dicType = new Type[] { typeof(int), type };
        object[] dicAddParams = new object[2];

        Type tableType = typeof(Dictionary<,>).MakeGenericType(dicType);
        MethodInfo tryAddInfo = tableType.GetMethod("TryAdd", dicType);
        object dataDic = Activator.CreateInstance(tableType) as object;
        object[] constructorParam = new Type[0];
        IData data;
        for (int i = 0; i < dataLines.Length; i++)
        {
            // 解析
            data = (IData)info.Invoke(constructorParam);
            data.ParseDataRow(dataLines[i]);
            // 加入字典中
            dicAddParams[0] = data.Id;
            dicAddParams[1] = data;
            bool flag = (bool)tryAddInfo.Invoke(dataDic, dicAddParams);
            if (!flag)
            {
                Debug.LogErrorFormat("LoadDataTable Error:There is a duplicate id. typeName:{0},data.Id:{1}.", type.Name, data.Id);
            }
        }
        return dataDic;
    }

    /// <summary>
    /// 获取配表Table
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public DataTable<T> GetDataTable<T>() where T : IData
    {
        Type type = typeof(T);
        return GetDataTable(type) as DataTable<T>;
    }

    /// <summary>
    /// 获取配表Table
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public DataTableBase GetDataTable(Type type)
    {
        tableDic.TryGetValue(type, out DataTableBase table);
        return table;
    }
}
