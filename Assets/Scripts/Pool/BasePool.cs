using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class BasePool<T> : MonoBehaviour where T : Component
{
    [SerializeField] protected T prefab;
    [SerializeField] protected int defaultSize = 10;
    [SerializeField] protected int maxSize = 50;

    protected ObjectPool<T> pool;



    protected void Initialize(bool collectionCheck = true)
    {
        pool = new ObjectPool<T>(
            OnCreatePoolObj,
            OnGetPoolObj,
            OnReleasePoolObj,
            OnDestroyPoolObj,
            true, defaultSize, maxSize);
    }

    public void Get()
    {
        pool.Get();
    }
    public void Get(Vector2 position)
    {
        pool.Get().transform.position = position;
    }

    public void Release(T obj)
    {
        if(obj.gameObject.activeInHierarchy) pool.Release(obj);
    }

    public void Clear()
    {
        pool.Clear();
    }


    protected virtual T OnCreatePoolObj()
    {
        return Instantiate(prefab, transform);
    }

    protected virtual void OnGetPoolObj(T obj)
    {
        obj.gameObject.SetActive(true);
    }

    protected virtual void OnReleasePoolObj(T obj)
    {
        obj.gameObject.SetActive(false);
    }
    protected virtual void OnDestroyPoolObj(T obj)
    {
        Destroy(obj.gameObject);
    }
}
