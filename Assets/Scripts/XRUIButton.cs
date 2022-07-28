using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class XRUIButton : MonoBehaviour
{
	public enum ButtonType { startButton, optionButton, exitButton, returnButton, volumeUpButton, volumeDownButton, leftHandButton, rightHandButton, restartButton, lobbyButton }
	public ButtonType type;

	public void OnClick()
	{
		if (type == ButtonType.startButton)
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
		}
		else if (type == ButtonType.optionButton)
		{
			Option.instance.transform.GetChild(0).gameObject.SetActive(true);
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "LobbyScene")
			{
				if(Option.instance.menu == null)
				{
					Option.instance.menu = GameObject.Find("Menu");
				}
			}
			Option.instance.menu.SetActive(false);
		}
		else if (type == ButtonType.exitButton)
		{
#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
#else
		Application.Quit();
#endif
		}
		else if (type == ButtonType.returnButton)
		{
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "LobbyScene")
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
			}
			else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "LobbyScene")
			{
				Option.instance.menu.SetActive(true);
				Option.instance.transform.GetChild(0).gameObject.SetActive(false);
			}
		}
		else if (type == ButtonType.volumeUpButton)
		{
			Option option = FindObjectOfType<Option>();
			option.Volume = option.Volume + 1;
		}
		else if (type == ButtonType.volumeDownButton)
		{
			Option option = FindObjectOfType<Option>();
			option.Volume = option.Volume - 1;
		}
		else if (type == ButtonType.leftHandButton)
		{
			Option option = FindObjectOfType<Option>();
			option.IsRight = false;
		}
		else if (type == ButtonType.rightHandButton)
		{
			Option option = FindObjectOfType<Option>();
			option.IsRight = true;
		}
		else if (type == ButtonType.restartButton)
		{
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainScene")
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
			}
			else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "LobbyScene")
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene("LobbyScene");
			}
		}
		else if (type == ButtonType.lobbyButton)
		{
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainScene")
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene("LobbyScene");
			}
			else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "LobbyScene")
			{
				Option.instance.menu.SetActive(true);
				Option.instance.transform.GetChild(0).gameObject.SetActive(false);
			}
		}
	}
}
