using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	public static GameManager instance = null;
	public int targetFrameRate = 60;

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

	private void Update()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "PrevScene")
		{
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
		UnityEngine.SceneManagement.SceneManager.LoadScene("CreditScene");
	}
}
