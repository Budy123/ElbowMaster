using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;

public class SoundManager : MonoBehaviour
{
	#region SINGLETONE
	private static SoundManager instance;
	public static SoundManager Instance
	{
		get
		{
			if (instance == null)
			{
				var obj = FindObjectOfType<SoundManager>();
				if (obj == null)
				{
					var newObj = new GameObject().AddComponent<SoundManager>();
					instance = newObj;
				}
				else instance = obj;
			}
			var objs = FindObjectsOfType<SoundManager>();
			return instance;
		}
	}

	private void Awake()
	{
		var objs = FindObjectsOfType<SoundManager>();
		if (objs.Length != 1)
		{
#if UNITY_EDITOR
			Destroy(gameObject);
#endif
			DebugLogs.GameError("DuplicatedCreation_SingleTone_SoundManager");
			return;
		}
		DontDestroyOnLoad(gameObject);

		bgsounds = new Dictionary<string, BGSoundData>();
		mgeControl = new Dictionary<string, MGESoundData>();
		keygen = new KeyCertifiedSystem<SoundData>();
	}
	#endregion
	/// <summary>
	/// 재생할 사운드 정보
	/// </summary>
	[System.Serializable]
	public class SoundData
	{
		[Tooltip("사운드 이름")] public string name;
		[Tooltip("출력할 사운드")] public AudioClip clip;
		[Tooltip("사운드 볼륨")] public float volume = 1;
		[Tooltip("반복 플레이 여부")] public bool loop = false;
		[Tooltip("사운드 이펙트인지 여부")] public bool isSE = true;
		[HideInInspector] public AudioSource usingSource;
		[Tooltip("사운드가 출력될 오브젝트")] public GameObject targetObj; // 사운드가 출력될 오브젝트
		[Tooltip("해당 오브젝트가 삭제될 가능성 있는 오브젝트인지 여부")] public bool willBeDestroyed;
		[HideInInspector] public List<AudioSource> sources = new List<AudioSource>();

		public AudioSource GetPlayableAudio(GameObject parentObj)
		{
			AudioSource source = null;

			if(targetObj != null)
            {
				for (int i = 0; i < sources.Count; i++)
				{
					if (!sources[i].isPlaying)
					{
						source = sources[i];
						break;
					}
				}

				if (source == null)
				{
					if (willBeDestroyed)
					{
						source = parentObj.AddComponent<AudioSource>();
						source.spatialBlend = 0.0f;
					}
					else
					{
						source = targetObj.AddComponent<AudioSource>();
						source.spatialBlend = 1.0f;
					}

					source.spread = 360f;
					source.rolloffMode = AudioRolloffMode.Logarithmic;
					source.maxDistance = 100f;
					sources.Add(source);
				}
			}
			if(source == null)
            {
				source = parentObj.AddComponent<AudioSource>();
				source.spatialBlend = 0.0f;
				source.spread = 360f;
				source.rolloffMode = AudioRolloffMode.Logarithmic;
				source.maxDistance = 100f;
				sources.Add(source);
			}

			return source;
		}
	}

	/// <summary>
	/// 값의 범위 정보(생성자 존재)
	/// </summary>
	/// <typeparam name="T">데이터 타입</typeparam>
	public class Range<T>
	{
		public T min;
		public T max;

		public Range(T m, T M)
		{
			min = m;
			max = M;
		}
	}

	public struct Timer
	{
		public float curTime;
		public float targetTime;
	}

	public class BGSoundData
	{
		// 공통
		public List<SoundData> sounds;
		public Timer timer;
		public Range<float> delayRange;
		
		// machineGunEffect 전용
		public int prevValue; // 이전 랜덤 선택 값
		public Range<int> randRange;

		public bool playAfterPlayEnded;

		public BGSoundData()
		{
			sounds = new List<SoundData>();
		}
	}

	public class MGESoundData
	{
		public List<SoundData> sounds;
		public int prevValue; // 이전 랜덤 선택 값
	}
	
	//private Dictionary<SoundData, AudioSource> sources;
	private Dictionary<string, BGSoundData> bgsounds;
	private Dictionary<string, MGESoundData> mgeControl;
	[SerializeField] private GameObject audioSourceObj;
	private KeyCertifiedSystem<SoundData> keygen;

	private Dictionary<AudioSource, SoundData> sounds = new Dictionary<AudioSource, SoundData>();

	/// <summary>
	/// 사운드 파일 재생
	/// </summary>
	/// <param name="source">재생할 사운드의 정보</param>
	/// <returns>재생 성공 여부</returns>
	public bool Play(SoundData source)
	{
		AudioSource usingSource = null;
		if (source.clip != null)
		{
			usingSource = source.GetPlayableAudio(audioSourceObj);
			usingSource.clip = source.clip;
			usingSource.loop = source.loop;
			usingSource.volume = source.volume;
			SetSingleVolumn(usingSource, source, Option.Instance.Volume);
			source.name = "|" + source.clip.name + "|" + source.name;
			usingSource.Play();
			source.usingSource = usingSource;
			if(sounds.ContainsKey(usingSource))
				sounds.Remove(usingSource);
			sounds.Add(usingSource, source);
			return true;
		}
		return false;
	}

	/// <summary>
	/// 아직 재생중인 사운드 파일 정지
	/// </summary>
	/// <param name="source">정지할 사운드의 정보</param>
	/// <returns>정지 성공 여부</returns>
	public bool Stop(SoundData source)
	{
		AudioSource usingSource = null;
		if (source.clip != null)
		{
			if (usingSource == null)
				return false;
			if (source.clip.Equals(source.usingSource) && source.usingSource.isPlaying)
			{
				usingSource = source.usingSource;
				usingSource.Stop();
				sounds.Remove(usingSource);
				return true;
			}
		}
		return false;
	}

	private int ExclusiveRandomSelect(Range<int> range, int preValue)
	{
		int value;

		if(range.min.Equals(range.max))
			return range.min;

		do
		{
			value = UnityEngine.Random.Range(range.min, range.max);
		}
		while (value == preValue);

		return value; 
	}

	/// <summary>
	/// 사운드 리스트 중 아무 사운드를 중복없이 재생
	/// <para>무한 재생이기에 정지 필요</para>
	/// </summary>
	/// <param name="sounds">재생할 사운드 리스트(단일 사운드 가능)</param>
	/// <param name="delay">재생 간격. 범위 지정 가능.</param>
	/// <returns>정지용 Key값</returns>
	public string RandomCyclePlay(List<SoundData> sounds, Range<float> delay, bool playAfterPlayEnded)
	{
		for(int i = 0; i < sounds.Count; i++)
			sounds[i].loop = false;

		BGSoundData rndData = new BGSoundData();
		rndData.sounds = sounds;
		rndData.timer.curTime = 0;
		rndData.randRange = new Range<int>(0, sounds.Count - 1);
		rndData.delayRange = delay;
		rndData.playAfterPlayEnded = playAfterPlayEnded;
		string key = keygen.GenerateKey(sounds, "RandomCyclePlay", "SoundManager");
		bgsounds.Add(key, rndData);

		return key;
	}

	/// <summary>
	/// RandomCyclePlay를 사용한 사운드를 더이상 재생되지 않게 함
	/// </summary>
	/// <param name="key">정지할 사운드 Key값</param>
	/// <returns>정지 성공 여부</returns>
	public bool RandomCycleStop(string key)
	{
		for (int i = 0; i < bgsounds.Count; i++)
		{
			if (bgsounds.ContainsKey(key))
			{
				bgsounds.Remove(key);
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 머신건 이펙트 컨트롤에 사운드 목록을 등록
	/// <para>
	/// 사운드를 등록하고 MGEPlay함수를 통해 재생시 이전에 사용한 사운드는 재생되지 않음
	/// </para>
	/// </summary>
	/// <param name="sounds">등록할 사운드 리스트</param>
	/// <returns>등록된 사운드의 Key값</returns>
	public string RegisterMGEControl(List<SoundData> sounds)
	{
		MGESoundData mge = new MGESoundData();
		mge.sounds = sounds;
		mge.prevValue = -1;

		string key = keygen.GenerateKey(sounds, "RegisterMGEControl", "SoundManager");
		mgeControl.Add(key, mge);

		return key;
	}

	/// <summary>
	/// 머신건 이펙트 컨트롤 등록 해제
	/// </summary>
	/// <param name="key">등록된 사운드의 Key값</param>
	/// <returns>등록 해제 성공 여부</returns>
	public bool UnregisterationMGEControl(string key)
	{
		if (mgeControl.ContainsKey(key))
		{
			mgeControl.Remove(key);
			return true;
		}
		return false;
	}
	/// <summary>
	/// 등록된 사운드를 재생
	/// <para>*이전에 재생된 사운드는 재생되지 않음</para>
	/// </summary>
	/// <param name="key">MGEControl 등록시 반환된 Key값</param>
	/// <returns>키값 존재 여부(등록 여부)</returns>
	public bool MGEPlay(string key)
	{
		if (mgeControl.ContainsKey(key))
		{
			Range<int> range = new Range<int>(0, mgeControl[key].sounds.Count);
			int rand = ExclusiveRandomSelect(range, mgeControl[key].prevValue);

			Play(mgeControl[key].sounds[rand]);
			mgeControl[key].prevValue = rand;

			return true;
		}
		return false;
	}

	/// <summary>
	/// Clip To Sound Data
	/// </summary>
	/// <param name="clip">사용할 클립</param>
	/// <param name="volumn">설정할 볼륨</param>
	/// <param name="loop">반복 여부</param>
	/// <param name="name">클립 이름</param>
	/// <returns>Sound Data</returns>
	public SoundData ClipToSD(AudioClip clip, GameObject targetObj, bool willBeDestroyed = false, float volumn = 1, bool isSE = true, bool loop = false, string name = "")
	{
		SoundData soundData = new SoundData();
		if (name.Equals(""))
		{
			soundData.name = clip.name;
		}
		else
		{
			soundData.name = name;
		}
		soundData.clip = clip;
		soundData.volume = volumn;
		soundData.loop = loop;
		soundData.isSE = isSE;
		soundData.usingSource = null;
		soundData.targetObj = targetObj;
		soundData.willBeDestroyed = willBeDestroyed;

		return soundData;
	}

	private void CheckStoppedSound()
	{
		if (sounds.Count <= 0) return;

		List<AudioSource> sources = new List<AudioSource>();

		foreach (KeyValuePair<AudioSource, SoundData> kvp in sounds)
		{
			if (kvp.Key == null || !kvp.Key.isPlaying)
			{
				sources.Add(kvp.Key);
			}
		}

		List<string> bgSources = new List<string>();
		foreach (KeyValuePair<string, BGSoundData> kvp in bgsounds)
		{
			for(int i = 0; i < kvp.Value.sounds.Count; i++)
            {
				if (kvp.Value.sounds[i].targetObj == null)
				{
					bgSources.Add(kvp.Key);
				}
			}
		}

		List<string> mgeSources = new List<string>();
		foreach (KeyValuePair<string, MGESoundData> kvp in mgeControl)
		{
			for (int i = 0; i < kvp.Value.sounds.Count; i++)
			{
				if (kvp.Value.sounds[i].targetObj == null)
				{
					mgeSources.Add(kvp.Key);
				}
			}
		}

		while (sources.Count > 0)
		{
			sounds.Remove(sources[0]);
			sources.RemoveAt(0);
		}

		while (bgSources.Count > 0)
        {
            bgsounds.Remove(bgSources[0]);
            bgSources.RemoveAt(0);
		}

		while (mgeSources.Count > 0)
		{
			mgeControl.Remove(mgeSources[0]);
			mgeSources.RemoveAt(0);
		}
	}

	private void SetVolumn(float seVol, float bgVol)
	{
		if (sounds.Count <= 0) return;
		foreach (KeyValuePair<AudioSource, SoundData> kvp in sounds)
		{
			if (kvp.Value.isSE)
			{
				SetSingleVolumn(kvp.Key, kvp.Value, seVol);
			}
			else
			{
				SetSingleVolumn(kvp.Key, kvp.Value, bgVol);
			}
		}
	}

	private void SetSingleVolumn(AudioSource source, SoundData data, float volumn)
    {
		source.volume = data.volume * volumn;
	}

	private void BGSoundProc(float deltaTime)
	{
		foreach(KeyValuePair<string, BGSoundData> data in bgsounds)
		{
			if(data.Value.sounds.Count > 0)
            {
				if (data.Value.playAfterPlayEnded)
				{
					AudioSource source = data.Value.sounds[data.Value.prevValue].usingSource;
					if (source == null || !source.isPlaying)
					{
						data.Value.timer.curTime += deltaTime;
						if (data.Value.timer.curTime >= data.Value.timer.targetTime)
						{
							data.Value.timer.curTime = 0;

							int rnd;
							Range<int> range = new Range<int>((int)data.Value.randRange.min, (int)data.Value.randRange.max);

							rnd = ExclusiveRandomSelect(range, data.Value.prevValue);

							data.Value.prevValue = rnd;

							data.Value.timer.targetTime = UnityEngine.Random.Range(data.Value.delayRange.min, data.Value.delayRange.max);
							Play(data.Value.sounds[rnd]);
						}
					}

				}
				else
				{
					data.Value.timer.curTime += deltaTime;
					if (data.Value.timer.curTime >= data.Value.timer.targetTime)
					{
						data.Value.timer.curTime = 0;

						int rnd;
						Range<int> range = new Range<int>((int)data.Value.randRange.min, (int)data.Value.randRange.max);

						rnd = ExclusiveRandomSelect(range, data.Value.prevValue);

						data.Value.prevValue = rnd;

						data.Value.timer.targetTime = UnityEngine.Random.Range(data.Value.delayRange.min, data.Value.delayRange.max);
						Play(data.Value.sounds[rnd]);
					}
				}
			}
		}
	}

	private void Update()
	{
		BGSoundProc(Time.deltaTime);
		CheckStoppedSound();
		SetVolumn(Option.Instance.Volume, Option.Instance.Volume);
	}
}
