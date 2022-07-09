using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public List<GameObject> Objects { get { return objects; } }
    private List<GameObject> objects;

    public void ActiveObject(GameObject obj)
    {
        if (objects.Contains(obj))
            obj.SetActive(true);
        else
            objects.Add(obj);
    }

    public void DeactiveObject(GameObject obj)
    {
        obj.SetActive(false);
    }
}
