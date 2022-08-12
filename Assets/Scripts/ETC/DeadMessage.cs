using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadMessage : MonoBehaviour
{
	private Player player;
	private bool isPlayerCharacterDead = false; private bool IsPlayerCharacterDead
	{
		get { return isPlayerCharacterDead; }
		set 
		{
			isPlayerCharacterDead = value;

			if(isPlayerCharacterDead)
			{
				if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("MainScene"))
				{
					Destroy(gameObject, 1.0f);
				}
			}
		}
	}

	private void Start()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("DeadScene"))
		{
			Destroy(gameObject, 10.0f);
		}
		else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("MainScene"))
		{
			player = FindObjectOfType<Player>();
		}
	}

	private void Update()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("MainScene"))
		{
			if (player.CurrentHealthPoint <= 0)
			{
				if (!IsPlayerCharacterDead)
				{
					IsPlayerCharacterDead = true;
				}

				if (IsPlayerCharacterDead)
				{
					GetComponent<UnityEngine.Rendering.PostProcessing.PostProcessVolume>().weight += (0.01f * Time.deltaTime);
				}
			}
		}
	}

	private void OnDestroy()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("DeadScene"))
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene("LobbyScene");
		}
		else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("MainScene"))
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene("DeadScene");
		}
	}
}
