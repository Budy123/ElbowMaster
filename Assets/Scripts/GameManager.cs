using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
            }

		}
	}

	public void GameEnd()
    {
		SoundManager.Instance.Stop(windSound);
		SoundManager.Instance.RandomCycleStop(dripKey);
		UnityEngine.SceneManagement.SceneManager.LoadScene("CreditScene");
	}
}
