using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : MonoBehaviour
{
    #region SINGLETONE
    private static ObjectPoolManager instance;
    public static ObjectPoolManager Instance
    {
        get
        {
            if (instance == null)
            {
                var obj = FindObjectOfType<ObjectPoolManager>();
                if (obj == null)
                {
                    var newObj = new GameObject().AddComponent<ObjectPoolManager>();
                    instance = newObj;
                }
                else instance = obj;
            }
            var objs = FindObjectsOfType<ObjectPoolManager>();
            return instance;
        }
    }

    private void Awake()
    {
        var objs = FindObjectsOfType<ObjectPoolManager>();
        if (objs.Length != 1)
        {
#if UNITY_EDITOR
            Destroy(gameObject);
#endif
            DebugLogs.GameError("DuplicatedCreation_SingleTone_ObjectPoolManager");
            return;
        }
        DontDestroyOnLoad(gameObject);
    }
    #endregion
    private Dictionary<string, ObjectPool> objectPools = new Dictionary<string, ObjectPool>();

    public ObjectPool GetObjectPool(string key)
    {
        ObjectPool pool = null;
        if(objectPools.ContainsKey(key))
            pool = objectPools[key];
        return pool;
    }

    public bool AddObjectPool(string key)
    {
        if (objectPools.ContainsKey(key))
            return false;

        objectPools.Add(key, new ObjectPool());
        return true;
    }
}
