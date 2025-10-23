using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class GuitarRecord
{
    private static GuitarRecord instance;
    public static GuitarRecord Instance
    {
        get
        {
            if(instance == null)
            {
                instance = new GuitarRecord();
            }
            return instance;
        }
    }

    List<int> records = new List<int>();
    int maxLength = 20;
    float clearTime = 5f;
    DateTime lastTime,thisTime;

    public UnityEvent OnAddRecord = new UnityEvent();


    

    void ClearRecords()
    {
        Debug.Log("ClearRecords");
        records.Clear();
    }

    public void AddRecord(int index)
    {
        thisTime = DateTime.Now;
        if(lastTime != null && thisTime.Subtract(lastTime).Seconds >= clearTime)
        {
            ClearRecords();
        }
        lastTime = thisTime;

        records.Insert(0,index);
        if(records.Count > maxLength )
        {
            records.RemoveAt(records.Count - 1);
        }
        Debug.Log($"AddRecord : {index}");
        OnAddRecord.Invoke();
    }

    public bool IsConsistentSequence(int[] puzzle)
    {
        if (records.Count < puzzle.Length) return false;
        return records.GetRange(0, puzzle.Length).SequenceEqual(puzzle.Reverse());
    }
}
