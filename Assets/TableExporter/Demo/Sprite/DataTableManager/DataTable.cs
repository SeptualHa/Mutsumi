using System.Collections.Generic;
using System;

public class DataTable<T> : DataTableBase
{
    private Dictionary<int, T> dic;
    public DataTable() { }

    public override void Init(string Name, Type type, object dic)
    {
        base.Init(Name, type, dic);
        this.dic = dic as Dictionary<int, T>;
    }

    public T[] GetAllData()
    {
        T[] data = new T[dic.Count];
        dic.Values.CopyTo(data, 0);
        return data;
    }

    public T GetData(int Id)
    {
        dic.TryGetValue(Id, out T Data);
        return Data;
    }

    public bool ContainsData(int Id)
    {
        return dic.ContainsKey(Id);
    }
}
