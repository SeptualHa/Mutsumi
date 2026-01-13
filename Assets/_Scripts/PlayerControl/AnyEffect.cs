using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public enum EAnyEffect
{
    ADD_FLOATHP, 
    ADD_BUFF, REMOVE_BUFF,
    CREATE_FLYKNIFE,CREATE_AREA
}

public class AnyEffect
{
    public static AnyEffect Instance;

    static AnyEffect()
    {
        Instance = new AnyEffect();
    }

    public Dictionary<EAnyEffect, UnityAction<string[]>> anyEffects = new Dictionary<EAnyEffect, UnityAction<string[]>>();
    public AnyEffect()
    {
        anyEffects.Add(EAnyEffect.ADD_FLOATHP, AddFloatHP);
        anyEffects.Add(EAnyEffect.ADD_BUFF, AddBuff);
        anyEffects.Add(EAnyEffect.REMOVE_BUFF, RemoveBuff);
        anyEffects.Add(EAnyEffect.CREATE_FLYKNIFE, CreateFlyKnife);
        anyEffects.Add(EAnyEffect.CREATE_AREA, CreateArea);
    }

    void AddFloatHP(string[] value)
    {
        Debug.Log(">>> ADD_FLOATHP " + value[0]);
        PlayerLifeController.Instance.UpdateFloatHpByEffect(int.Parse(value[0]));
    }

    void AddBuff(string[] value)
    {
        string[] args = value[1].Split('+');
        Debug.Log(">>> ADD_BUFF " + value[0] + ": " + args);
    }
    void RemoveBuff(string[] value)
    {
        string[] args = value[1].Split('+');
        Debug.Log(">>> REMOVE_BUFF " + value[0] + ": " + args);
    }
    void CreateFlyKnife(string[] value)
    {
        FlyKnifePool.Instance.Get(int.Parse(value[0]));
        /*
        string[] args = value[1].Split('+');
        Debug.Log(">>> CREATE_OBJ " + value[0] + ": " + args);
        //FlyItemManager.Instance.InstancePrefeb("FlyItem/FlyKnife",PlayerController.Instance.transform.position + Vector3.left * PlayerController.Instance.transform.localScale.x * int.Parse(args[0]) + Vector3.up * int.Parse(args[1]));
        Vector3 pos = PlayerController.Instance.transform.position;
        pos += Vector3.left * PlayerController.Instance.transform.localScale.x * float.Parse(args[0]) + Vector3.up * float.Parse(args[1]);
        Debug.Log("pos: " + pos);
        FlyItemManager.Instance.InstancePrefeb("FlyItem/FlyKnife",pos);*/
    }
    void CreateArea(string[] value)
    {
        Debug.Log(">>> CREAT_AREA " + value[0]);
    }
}
