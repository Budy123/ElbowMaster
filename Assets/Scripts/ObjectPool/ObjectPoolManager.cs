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

        keyGen = new KeyCertifiedSystem<string>();
    }
    #endregion
    private Dictionary<string, ObjectPool> objectPools = new Dictionary<string, ObjectPool>();
    private KeyCertifiedSystem<string> keyGen;

    public ObjectPool GetObjectPool(string key)
    {
        ObjectPool pool = null;
        if(objectPools.ContainsKey(key))
            pool = objectPools[key];
        return pool;
    }

    public string AddObjectPool(string objectsName, GameObject prefab)
    {
        List<string> data = new List<string>();
        string name = keyGen.keys.Count + "_" + objectsName;
        GameObject obj = new GameObject(name);
        ObjectPool pool = obj.AddComponent<ObjectPool>();
        pool.SetPool(name, prefab, obj);
        data.Add(pool.objectsName);
        string key = keyGen.GenerateKey(data, "AddObjectPool", "ObjectPoolManager");

        if (objectPools.ContainsKey(key))
        {
            if (CheckInvalidObjectPool()) return "";
        }
        objectPools.Add(key, pool);
        return key;
    }

    private bool CheckInvalidObjectPool()
    {
        bool isValid = true;
        List<string> data = new List<string>();
        foreach (KeyValuePair<string, ObjectPool> pool in objectPools)
        {
            if(pool.Value != null) // 
            {
                if (!pool.Value.CheckInvalidData())
                {
                    data.Add(pool.Key);
                }
            }
            else
            {
                data.Add(pool.Key);
            }
        }
        
        if(data.Count > 0)
        {
            while(data.Count > 0)
            {
                RemoveObjectPool(data[0]);
                data.RemoveAt(0);
            }
            isValid = false;
        }

        return isValid;
    }

    private void RemoveObjectPool(string key)
    {
        objectPools.Remove(key);
        keyGen.keys.Remove(key);
    }
}
