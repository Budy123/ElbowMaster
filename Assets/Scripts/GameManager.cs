using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
	#region SINGLETONE
	private static GameManager instance;
	public static GameManager Instance
	{
		get
		{
			if (instance == null)
			{
				var obj = FindObjectOfType<GameManager>();
				if (obj == null)
				{
					var newObj = new GameObject().AddComponent<GameManager>();
					instance = newObj;
				}
				else instance = obj;
			}
			var objs = FindObjectsOfType<GameManager>();
			return instance;
		}
	}

	private void Awake()
	{
		var objs = FindObjectsOfType<GameManager>();
		if (objs.Length != 1)
		{
#if UNITY_EDITOR
			Destroy(gameObject);
#endif
			DebugLogs.GameError("DuplicatedCreation_SingleTone_GameManager");
			return;
		}

		Application.targetFrameRate = targetFrameRate;
	}
	#endregion
	public int targetFrameRate = 60;
	public SoundManager.SoundData windSound;
	public List<SoundManager.SoundData> dripSound;
	private static string nextScene;
	public static string NextScene { get { return nextScene; } }

	[HideInInspector] public XRControlManager controlManager;

	// Scene
	public FadeScreen fade;
	public bool sceneIsLoading;

	private string dripKey;


	private void Update()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("PrevScene"))
		{
			SoundManager.Instance.Play(windSound);
			dripKey = SoundManager.Instance.RandomCyclePlay(dripSound, new SoundManager.Range<float>(10f, 15f), false);
			UnityEngine.SceneManagement.SceneManager.LoadScene("LobbyScene");
		}
		else
		{
			if (controlManager == null)
            {
				GetPlayer();
			}
		}
	}

	public void GetPlayer()
    {
		controlManager = FindObjectOfType<XRControlManager>();
		fade = controlManager.transform.GetComponentInChildren<FadeScreen>();
	}

	public void LoadScene(string name)
    {
		nextScene = name;
		sceneIsLoading = true;
		Option.Instance.transform.GetChild(0).gameObject.SetActive(false);
		StartCoroutine(MoveToLoadingScene());
	}

	private IEnumerator MoveToLoadingScene()
	{
		GameManager.Instance.fade.FadeOut();

		AsyncOperation operation = SceneManager.LoadSceneAsync("LoadingScene");
		operation.allowSceneActivation = false;

		float timer = 0;
		while (timer <= GameManager.Instance.fade.fadeDuration && !operation.isDone)
		{
			timer += Time.deltaTime;
			yield return null;
		}

		operation.allowSceneActivation = true;
	}

	public void GameEnd(bool isSuccess)
    {
		SoundManager.Instance.Stop(windSound);
		SoundManager.Instance.RandomCycleStop(dripKey);
		if (isSuccess)
        {
			LoadScene("CreditScene");
		}
        else
        {
			LoadScene("LobbyScene");
		}
	}
}
