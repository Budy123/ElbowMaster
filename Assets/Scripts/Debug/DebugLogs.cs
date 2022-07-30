using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DebugLogs : MonoBehaviour
{
    public static void GameLog(object message)
    {
//#if UNITY_EDITOR
        Debug.Log(message);
//#endif
    }

    public static void GameWarning(object message)
    {
//#if UNITY_EDITOR
        Debug.LogWarning(message);
//#endif
    }

    public static void GameError(object message)
    {
//#if UNITY_EDITOR
        Debug.LogError(message);
//#endif
    }
}
