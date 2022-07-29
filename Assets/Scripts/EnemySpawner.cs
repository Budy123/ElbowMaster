using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
	[SerializeField]
	private GameObject enemyPrefab;
	[SerializeField]
	private Transform[] spawnPoint;
	[System.Serializable]
	public struct WaveInformation
	{
		public int waveNumber;
		public int howManyEneny;
		public float enemySpawnCycle;
		public float EnemySpawnCycle
		{
			get { return enemySpawnCycle; }
			set
			{
				if(value < 0.5f)
				{
					enemySpawnCycle = 0.5f;
				}
				else
				{
					enemySpawnCycle = value;
				}
			}
		}
	}

	// Start is called before the first frame update
	void Start()
	{
		
	}

	// Update is called once per frame
	void Update()
	{
		
	}
}
