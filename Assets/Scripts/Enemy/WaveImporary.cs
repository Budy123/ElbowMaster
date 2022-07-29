using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveImporary : MonoBehaviour
{
    [SerializeField] private EnemySpawner s;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            s.WaveStart();
            gameObject.SetActive(false);
        }
    }
}
