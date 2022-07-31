using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	public static GameManager instance = null;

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

	public void GameEnd(GameObject obj)
    {
		obj.SetActive(true);
	}
}
