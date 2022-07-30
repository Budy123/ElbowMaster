using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class XRUIButton : MonoBehaviour
{
	//SoundPlayer SP = new SoundPlayer();

	private void Start()
	{
		
	}

	public enum ButtonType { startButton, optionButton, exitButton, returnButton, volumeUpButton, volumeDownButton, leftHandButton, rightHandButton, restartButton, lobbyButton, soundSlider, waveStartButton }
	public ButtonType type;

    public void OnClick(Vector3 rayHitPosition)
	{
		if (type.Equals(ButtonType.startButton))
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
		}
		else if (type.Equals(ButtonType.optionButton))
		{
			Option.instance.transform.GetChild(0).gameObject.SetActive(true);
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "LobbyScene")
			{
				if(Option.instance.menu == null)
				{
					Option.instance.menu = GameObject.Find("Menu");
				}
				Option.instance.menu.SetActive(false);
			}
			else
			{
				//Option.instance.transform.GetChild(1).gameObject.SetActive(true);
				//Time.timeScale = 0.0f;
				Transform temp = GameManager.instance.controlManager.FindDevice(DeviceType.HMD).transform;
				while (temp.parent != null) { temp = temp.parent; }

				Option.instance.transform.position = temp.position;
				Option.instance.transform.rotation = Quaternion.Euler(0, GameManager.instance.controlManager.FindDevice(DeviceType.HMD).transform.rotation.eulerAngles.y, 0);
			}
		}
		else if (type.Equals(ButtonType.exitButton))
		{
#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
#else
		Application.Quit();
#endif
		}
		else if (type.Equals(ButtonType.returnButton))
		{
			Time.timeScale = 1.0f;
			Option.instance.transform.GetChild(0).gameObject.SetActive(false);
			Option.instance.transform.GetChild(1).gameObject.SetActive(false);
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "LobbyScene")
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
			}
		}
		else if (type.Equals(ButtonType.volumeUpButton))
		{
			Option option = FindObjectOfType<Option>();
			option.Volume += 0.05f;
		}
		else if (type.Equals(ButtonType.volumeDownButton))
		{
			Option option = FindObjectOfType<Option>();
			option.Volume -= 0.05f;
		}
		else if (type.Equals(ButtonType.leftHandButton))
		{
			Option option = FindObjectOfType<Option>();
			option.IsRight = false;
		}
		else if (type.Equals(ButtonType.rightHandButton))
		{
			Option option = FindObjectOfType<Option>();
			option.IsRight = true;
		}
		else if (type.Equals(ButtonType.restartButton))
		{
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainScene")
			{
				Time.timeScale = 1.0f;
				Option.instance.transform.GetChild(0).gameObject.SetActive(false);
				Option.instance.transform.GetChild(1).gameObject.SetActive(false);
				UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
			}
			else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "LobbyScene")
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene("LobbyScene");
			}
		}
		else if (type.Equals(ButtonType.lobbyButton))
		{
			Time.timeScale = 1.0f;
			Option.instance.transform.GetChild(0).gameObject.SetActive(false);
			Option.instance.transform.GetChild(1).gameObject.SetActive(false);
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainScene")
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene("LobbyScene");
			}
			else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "LobbyScene")
			{
				Option.instance.menu.SetActive(true);
			}
		}
		else if (type.Equals(ButtonType.soundSlider))
		{
			Option.instance.Volume = transform.InverseTransformPoint(rayHitPosition).x + 0.5f;
			DebugLogs.GameLog(transform.InverseTransformPoint(rayHitPosition));
		}
		else if (type.Equals(ButtonType.waveStartButton))
        {
			EnemySpawner spawner = GameObject.FindObjectOfType<EnemySpawner>();
			spawner.WaveStart();
        }
	}
}
