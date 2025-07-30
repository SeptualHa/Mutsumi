using Mono.Cecil;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyItemManager : MonoBehaviour
{
    public static FlyItemManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void DestroyObjLater(GameObject obj)
    {
        StartCoroutine(DestroyObj(obj));
    }

    IEnumerator DestroyObj(GameObject obj)
    {
        yield return new WaitForSeconds(1);
        Destroy(obj);
    }

    public void InstancePrefeb(string str, Vector3 pos)
    {
        str = "Prefeb/" + str;
        Debug.Log(str);
        GameObject prefeb = Resources.Load<GameObject>(str);
        GameObject obj = Instantiate(prefeb, transform);
        obj.transform.localPosition = pos;
    }
}
