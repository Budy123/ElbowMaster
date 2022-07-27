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
    private KeyCertifiedSystem<ObjectPool> keyGen;

    public ObjectPool GetObjectPool(string key)
    {
        ObjectPool pool = null;
        if(objectPools.ContainsKey(key))
            pool = objectPools[key];
        return pool;
    }

    public string AddObjectPool(string objectsName, GameObject prefab)
    {
        List<ObjectPool> data = new List<ObjectPool>();
        data.Add(new ObjectPool(keyGen.keys.Count + "_" + objectsName, prefab));
        string key = keyGen.GenerateKey(data, "AddObjectPool", "ObjectPoolManager");
        objectPools.Add(key, data[0]);
        return key;
    }
}
