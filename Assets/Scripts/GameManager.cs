using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
	public static GameManager instance = null;
	public int targetFrameRate = 60;
	public SoundManager.SoundData windSound;
	public List<SoundManager.SoundData> dripSound;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
		else
		{
			if (instance != this)
			{
				Destroy(this.gameObject);
			}
		}

		Application.targetFrameRate = targetFrameRate;
	}

	[HideInInspector] public XRControlManager controlManager;

	public FadeScreen fade;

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
				controlManager = FindObjectOfType<XRControlManager>();
				fade = controlManager.transform.GetComponentInChildren<FadeScreen>();
			}
		}
	}

	private IEnumerator MoveToNextScene(string sceneName)
    {
		fade.FadeOut();
		AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
		//yield return new WaitForSeconds(fade.fadeDuration);
		operation.allowSceneActivation = false;

		float timer = 0;
		while(timer <= fade.fadeDuration && !operation.isDone)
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
		Time.timeScale = 0;
		if (isSuccess)
        {
			StartCoroutine(MoveToNextScene("CreditScene"));
		}
        else
        {
			StartCoroutine(MoveToNextScene("LobbyScene"));
		}
		
	}
}
