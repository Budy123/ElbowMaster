using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Option : MonoBehaviour
{
	#region SINGLETONE
	private static Option instance;
	public static Option Instance
	{
		get
		{
			if (instance == null)
			{
				var obj = FindObjectOfType<Option>();
				if (obj == null)
				{
					var newObj = new GameObject().AddComponent<Option>();
					instance = newObj;
				}
				else instance = obj;
			}
			var objs = FindObjectsOfType<Option>();
			return instance;
		}
	}

	private void Awake()
	{
		var objs = FindObjectsOfType<Option>();
		if (objs.Length != 1)
		{
#if UNITY_EDITOR
			Destroy(gameObject);
#endif
			DebugLogs.GameError("DuplicatedCreation_SingleTone_Option");
			return;
		}
		IsRight = false;
		Volume = 1.0f;
		OptionMenu.SetActive(false);
	}
	#endregion

	private float volume;
	public float Volume
	{
		get { return volume; }
		set
		{
			volume = value;

			if (value > 1.0f)
			{
				volume = 1.0f;
			}
			else if (value < 0)
			{
				volume = 0;
			}
			else
			{
				volume = value;
			}

			soundControlBar.transform.localScale = new Vector3(volume / 1.0f, soundControlBar.transform.localScale.y, soundControlBar.transform.localScale.z);
			soundControlBar.transform.localPosition = new Vector3((volume / 1.0f / 2) - 0.5f, soundControlBar.transform.localPosition.y, soundControlBar.transform.localPosition.z);
		}

	}
	private bool isRight;
	public bool IsRight
	{
		get { return isRight; }
		set 
		{ 
			isRight = value;

			if(isRight == true)
			{
				leftButton.color = new Color(1, 1, 1, 0.75f);
				rightButton.color = new Color(0.5f, 0.5f, 0.5f, 0.75f);
			}
			else if(isRight == false)
			{
				leftButton.color = new Color(0.5f, 0.5f, 0.5f, 0.75f);
				rightButton.color = new Color(1, 1, 1, 0.75f);
			}
		}
	}
	private bool isLobby;
	public bool IsLobby
	{
		get { return isLobby; }
		set
		{
			isLobby = value;

			if (isLobby == true)
			{
				LobbyButton.transform.localPosition = new Vector3(0, -0.2538462f, LobbyButton.transform.localPosition.z);
				LobbyButton.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.75f);
				LobbyButton.transform.GetChild(0).GetComponent<TMPro.TextMeshPro>().text = "Return to Lobby";
				OptionMenu.transform.localPosition = new Vector3(0, 1.1375f, 1.5f);
				SoundUI.transform.SetParent(null);
				HandSelectUI.transform.SetParent(null);
				LobbyButton.transform.SetParent(null);
				OptionMenu.transform.localScale = new Vector3(1.465f, 1.125f, 1);
				SoundUI.transform.SetParent(OptionMenu.transform);
				HandSelectUI.transform.SetParent(OptionMenu.transform);
				LobbyButton.transform.SetParent(OptionMenu.transform);
				ReturnButton.SetActive(false);
				RestartButton.SetActive(false);
			}
			else if (isLobby == false)
			{
				OptionMenu.transform.localPosition = new Vector3(0.0f, 1.1375f, 1.5f);
				SoundUI.transform.SetParent(null);
				HandSelectUI.transform.SetParent(null);
				LobbyButton.transform.SetParent(null);
				OptionMenu.transform.localScale = new Vector3(1.465f, 1.625f, 1);
				ReturnButton.SetActive(true);
				SoundUI.transform.SetParent(OptionMenu.transform);
				HandSelectUI.transform.SetParent(OptionMenu.transform);
				LobbyButton.transform.SetParent(OptionMenu.transform);
				SoundUI.transform.localPosition = new Vector3(0, 0.2153846f, 0);
				HandSelectUI.transform.localPosition = new Vector3(0, -0.03846154f, HandSelectUI.transform.localPosition.z);
				RestartButton.SetActive(true);
				LobbyButton.transform.localPosition = new Vector3(0, -0.4076923f, LobbyButton.transform.localPosition.z);
				LobbyButton.GetComponent<SpriteRenderer>().color = new Color(1, 0.75f, 0, 0.75f);
				LobbyButton.transform.GetChild(0).GetComponent<TMPro.TextMeshPro>().text = "Go to Lobby";
			}
		}
	}

	[HideInInspector]
	public GameObject menu;
	[SerializeField]
	private GameObject soundControlBar;
	[SerializeField]
	private SpriteRenderer leftButton;
	[SerializeField]
	private SpriteRenderer rightButton;
	[SerializeField]
	private GameObject OptionMenu;
	[SerializeField]
	private GameObject ReturnButton;
	[SerializeField]
	private GameObject SoundUI;
	[SerializeField]
	private GameObject HandSelectUI;
	[SerializeField]
	private GameObject RestartButton;
	[SerializeField]
	private GameObject LobbyButton;
	[HideInInspector]
	public GameObject shop;

	private void Update()
	{
		if(shop == null)
		{
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("MainScene"))
			{
				shop = FindObjectOfType<Shop>().gameObject;
			}
		}
		
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("LobbyScene"))
		{
			if(IsLobby == false)
			{
				IsLobby = true;
			}
		}
		else
		{
			if (IsLobby == true)
			{
				IsLobby = false;
			}
		}
	}
}
