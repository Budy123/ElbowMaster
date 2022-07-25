using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XRUIButton : MonoBehaviour
{
	public enum ButtonType { startButton, optionButton, exitButton }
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
	}
}
