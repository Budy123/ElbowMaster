using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public string objectsName;
    public List<GameObject> Objects { get { return objects; } }
    private List<GameObject> objects;
    private GameObject parent;
    public GameObject prefab;
    public string SceneName;

    private void Awake()
    {
        objects = new List<GameObject>();
    }

    public void SetPool(string _name, GameObject _prefab, GameObject _parent)
    {
        objectsName = _name;
        parent = _parent;
        prefab = _prefab;
        SceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
    }

    /// <summary>
    /// 오브젝트풀 내의 원하는 오브젝트 탐색
    /// </summary>
    /// <param name="activeCondition">희망 활성 여부</param>
    /// <returns>찾은 오브젝트(없을시 NULL)</returns>
    public GameObject FindObject(bool activeCondition)
    {
        if (objects.Count > 0)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                if (activeCondition.Equals(objects[i].activeSelf))
                {
                    return objects[i];
                }
            }
        }
        return null;
    }

    /// <summary>
    /// 오브젝트풀 내의 원하는 오브젝트 탐색
    /// </summary>
    /// <param name="obj">찾으려는 오브젝트</param>
    /// <returns>찾은 오브젝트(없을시 NULL)</returns>
    public GameObject FindObject(GameObject obj)
    {
        if (objects.Count > 0)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                if (obj.Equals(objects[i]))
                {
                    return objects[i];
                }
            }
        }
        return null;
    }

    /// <summary>
    /// 오브젝트가 존재하면 활성화, 없으면 생성하는 함수
    /// </summary>
    /// <returns>생성 또는 활성화된 오브젝트</returns>
    public GameObject ActiveObject()
    {
        GameObject obj;
        if (objects.Count > 0)
        {
            obj = FindObject(false);
            if(obj != null)
            {
                obj.SetActive(true);
            }
            else
            {
                obj = Instantiate(prefab, parent.transform);
                objects.Add(obj);
            }
        }
        else
        {
            obj = Instantiate(prefab, parent.transform);
            objects.Add(obj);
        }

        return obj;
    }

    public void DeactiveObject(GameObject obj, float time = 0f)
    {
       StartCoroutine(DeactiveTimer(obj, time));
    }

    private IEnumerator DeactiveTimer(GameObject obj, float time)
    {
        yield return new WaitForSeconds(time);
        obj.SetActive(false);
    }

    public bool CheckInvalidData()
    {
        bool isValid = true;
        if (objectsName.Equals("")) isValid = false;
        if (objects == null) isValid = false;
        if (parent == null)  isValid = false;
        if (prefab == null) isValid = false;
        if (SceneName.Equals(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name)) isValid = false;

        return isValid;
    }
}
