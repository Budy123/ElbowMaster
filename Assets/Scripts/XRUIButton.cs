using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class XRUIButton : MonoBehaviour
{
	public enum ButtonType { startButton, optionButton, exitButton, returnButton }
	public ButtonType type;

    public void OnClick()
	{
		if(type == ButtonType.startButton)
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
		}
		else if (type == ButtonType.optionButton)
		{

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
			else if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "LobbyScene")
			{
				Option.instance.gameObject.SetActive(false);
			}
		}
	}
}
