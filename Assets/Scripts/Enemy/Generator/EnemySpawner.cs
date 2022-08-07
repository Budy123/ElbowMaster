using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
	public enum EnemyType { Normal, Special }
	[System.Serializable]
	public class EnemyData
	{
		public string name;
		public GameObject enemyPrefab;
		public EnemyType type;

		public bool CompareType(EnemyType _type) { return type.Equals(_type); }
	}
	[System.Serializable]
	public struct WaveInformation
	{
		public int waveNumber;
		public int waveSpawnTotalAmount;
	}

	// 인스펙터에서 채워넣어야 하는 데이터
	[SerializeField, Tooltip("웨이브 순서대로 작성할 것")] private WaveInformation[] waveInformation;
	[SerializeField, Tooltip("Special은 구울, Normal은 좀비")] private EnemyData[] monsters;
	[SerializeField] private Transform[] spawnPoint;

	// wave
	private int curWave = 0;
	private int CurWave
	{
		get { return curWave; }
		set { curWave = Mathf.Clamp(value, 1, waveInformation.Length); }
	} // 현재 웨이브
	private bool isWaveEnd;
	private bool waveCoroutineStart;
	[SerializeField] private float standTime = 5f;
	public float StandTime { get; }
	private WaitForSeconds conStandTime; // 실제로 사용할 StandTime

	// Monster Count
	private int monsterSpawnCount; // 현재 생성된 몬스터량
	private int monsterDeathCount; // 현재 사망한 몬스터량
	private int monsterLeftSpawnAmount; // 총 생성 필요량 - 현재 생성된 몬스터량
	private const int maxSpawnCount = 20; // 한 맵에 존재할 수 있는 최대 몬스터 수

	private const int minSpecialSpawnCondition = 3; // 스페셜 몬스터가 생성되기 위한 조건 값의 최소 수치
	private int validDeadEnemyCount; // 스페셜 몬스터 생성용. 해당 몬스터 생성에 반영되지 않은 수치(죽은 몬스터 수).

	private ObjectPool[] op; // 오브젝트 풀

	// Spawn Cycle
	private float curSpawnCycle; // 현재 스폰 사이클. 현재 경과 시간.
	private const float maxSpawnCycle = 3f; // 스폰 사이클 최댓값.
	private const float minSpawnCycle = 0.5f; // 스폰 사이클 최솟값.
	private float enemySpawnCycle; // 몬스터 생성 주기
	public float EnemySpawnCycle
	{
		get { return enemySpawnCycle; }
		set { enemySpawnCycle = Mathf.Clamp(value, minSpawnCycle, maxSpawnCycle); }
	}

	// Reference
	private GameManager gameManager;
	[SerializeField] private GameObject waveUI;
	[SerializeField] private GameObject f;

	//////////////
	// ~Method~ //
	//////////////
	private void Start()
	{
		// 오브젝트 풀
		op = new ObjectPool[monsters.Length];
		for (int i = 0; i < monsters.Length; i++)
		{
			string key = ObjectPoolManager.Instance.AddObjectPool(monsters[i].name, monsters[i].enemyPrefab);
			op[i] = ObjectPoolManager.Instance.GetObjectPool(key);
		}

		isWaveEnd = true; // 처음 시작할 때 게임 미시작
		waveCoroutineStart = false;

		gameManager = GameObject.FindObjectOfType<GameManager>();
		conStandTime = new WaitForSeconds(standTime);
		waveUI.SetActive(isWaveEnd);
		StartCoroutine(WaveStartCoroutine());
	}

	// Wave
	private bool CheckWaveClear()
	{
		return monsterDeathCount >= waveInformation[curWave - 1].waveSpawnTotalAmount;
	}
	bool isGameEnd = false;
	public void WaveStart()
	{
		if (curWave >= waveInformation.Length) // 준비한 웨이브가 모두 끝났다면
		{
			gameManager.GameEnd(f);
			isGameEnd = true;
		}
		else
		{
			waveCoroutineStart = true;
		}
	}
	public void WaveEnd()
	{
		isWaveEnd = true;
		waveUI.SetActive(true);
	}

	// 몬스터
	private bool CheckSpawnIsAble()
    {
		return (monsterSpawnCount - monsterDeathCount) < maxSpawnCount // 남아 있는 몬스터가 한계치인지 체크
			&& monsterLeftSpawnAmount > 0; // 이이상 소환이 가능한지 체크

	}
	/// <summary>
	/// 원하는 타입의 Enemy Index를 반환
	/// </summary>
	/// <param name="type">찾으려는 타입</param>
	/// <returns>Enemy Index. 없을시 -1</returns>
	private int GetEnemyIndex(EnemyType type)
	{
		for (int i = 0; i < monsters.Length; i++)
		{
			if (monsters[i].CompareType(type))
				return i;
		}

		DebugLogs.GameError("Enemy Type이 없는 경우가 존재함");
		return -1;
	}
	private void EnemySpawn(int enemyIndex)
	{
		if (CheckSpawnIsAble()) // 생성 제한에 걸리는지 체크
		{ 
			GameObject obj = op[enemyIndex].ActiveObject(); // 몬스터 생성
			Enemy enemy = obj.GetComponent<Enemy>();
			if (enemy != null)
			{
				enemy.spawner = this;
				enemy.type = monsters[enemyIndex].type;
			}

			int spawnPlace = Random.Range(0, spawnPoint.Length); // 스폰 위치 결정
			obj.transform.position = spawnPoint[spawnPlace].position; // 스폰 위치로 이동

			monsterSpawnCount++; // 몬스터 생성 카운트 증가
			monsterLeftSpawnAmount--; // 몬스터 잔존 생성 양 감소
			curSpawnCycle = 0f; // 사이클 초기화
		}
	}
	private void EnemySpawnLogic()
	{
		int ssc = GetEnemySpawnCondition(EnemyType.Special); // 스페셜 몬스터 생성 조건

		if (CheckDeathMonster(ssc)) // 구울 생성(생성 가능한지 체크)
		{
			int count = GetRequiredAmountOfSpawn(ssc); // 생성할 몬스터 수

			for (int i = 0; i < count; i++) // 생성할 몬스터 수에 맞춰 생성 작업
			{
				validDeadEnemyCount -= ssc;
				EnemySpawn(GetEnemyIndex(EnemyType.Special));
			}
		}

		if (CheckTime()) // 좀비 생성(생성 가능한지 체크)
		{
			EnemySpawn(GetEnemyIndex(EnemyType.Normal));
		}
	}
	public void DeadEnemy(EnemyType type, GameObject enemy, float decayTime = 0f)
	{
		int index = GetEnemyIndex(type);
		op[index].DeactiveObject(enemy, decayTime);
		monsterDeathCount++;
		validDeadEnemyCount++;
	}

	// 조건 체크
	/// <summary>
	/// 스폰 시간이 되었거나 지났는지 체크
	/// </summary>
	/// <returns>시간이 되었다면 true 반환</returns>
	private bool CheckTime()
    {
		return curSpawnCycle >= enemySpawnCycle;
	}
	/// <summary>
	/// 구울 스폰 조건이 되었는지 체크
	/// </summary>
	/// <returns>조건을 만족한다면 true</returns>
	private bool CheckDeathMonster(int condition)
    {
		return validDeadEnemyCount >= condition;
	}
	/// <summary>
	/// 몬스터 생성 조건 계산
	/// </summary>
	/// <returns>몬스터 타입에 따른 생성 조건 값</returns>
	private int GetEnemySpawnCondition(EnemyType type)
    {
		int result = 0;
        switch (type)
        {
			case EnemyType.Normal:
				if(!monsterLeftSpawnAmount.Equals(0))
					result = 3 - (20 / monsterLeftSpawnAmount);
				break;
			case EnemyType.Special:
				result = (int)(10f - (0.1f * monsterDeathCount));
				result = result < minSpecialSpawnCondition ? minSpecialSpawnCondition : result;
				break;
			default:
				DebugLogs.GameWarning("해당 EnemyType이 고려되지 않음");
				break;
        }
		

		return result;
	}
	/// <summary>
	/// 필요한 생성량을 리턴
	/// </summary>
	/// <param name="condition"></param>
	/// <returns>생성 필요량</returns>
	private int GetRequiredAmountOfSpawn(int condition)
    {
		return validDeadEnemyCount % condition;
    }

	private IEnumerator WaveStartCoroutine()
    {
		while (true)
        {
            if (waveCoroutineStart)
			{
				yield return conStandTime;
				isWaveEnd = false;
				CurWave++;
				waveCoroutineStart = false;
				monsterLeftSpawnAmount = waveInformation[curWave - 1].waveSpawnTotalAmount;

				monsterSpawnCount = 0;
				monsterDeathCount = 0;
				validDeadEnemyCount = 0;
				curSpawnCycle = 0;
			}
			yield return null;
        }
    }

    private void Update()
    {
        if (!isWaveEnd) // 웨이브가 시작되었다면
        {
			if(waveInformation[curWave - 1].waveSpawnTotalAmount > monsterSpawnCount) // 생성된 몬스터 수가 해당 웨이브의 총 몬스터 수보다 적다면
            {
				if (maxSpawnCycle > curSpawnCycle) // 현재 생성 쿨타임(사이클)이 최대치가 아니라면
					curSpawnCycle += Time.deltaTime;
				EnemySpawnCycle = GetEnemySpawnCondition(EnemyType.Normal); // EnemySpawnCycle 계산

				if (CheckSpawnIsAble()) // 몬스터 상한에 도달하는지 검사
					EnemySpawnLogic(); // 몬스터 소환
			}

			if (CheckWaveClear()&&!waveCoroutineStart) // 웨이브가 클리어 되었다면
				WaveEnd();
		}

		// temporary
		f.transform.LookAt(-FindObjectOfType<Player>().transform.position);
		f.SetActive(isGameEnd);
	}
}
