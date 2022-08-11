using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;

public class KeyCertifiedSystem<T>
{
    public List<string> keys;

    public KeyCertifiedSystem()
    {
        keys = new List<string>();
    }

    public string GenerateKey(List<T> data, string methodName, string className)
    {
        string key = keys.Count.ToString() + "<" + methodName + ">";
        for (int i = 0; i < data.Count; i++)
        {
            key += i + "_" + data[i].ToString() + "|";
        }
        key += "<" + className + ">";

        byte[] keyBytes = Encoding.ASCII.GetBytes(key);
        keys.Add(Convert.ToBase64String(keyBytes));
        return keys[keys.Count - 1];
    }
}
