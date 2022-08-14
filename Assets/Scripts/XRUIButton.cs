using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class XRUIButton : MonoBehaviour
{
	//SoundPlayer SP = new SoundPlayer();
	[SerializeField] private SoundManager.SoundData UI_ButtonSelect;

	public enum ButtonType { startButton, optionButton, manualButton, exitButton, returnButton, volumeUpButton, volumeDownButton,
		leftHandButton, rightHandButton, restartButton, lobbyButton, soundSlider, waveStartButton, shopCloseButton,
		shopButton0, shopButton1, shopButton2, shopButton3, shopButton4, shopButton5, shopButton6, shopButton7, buyButton,
		manualClose, manualPrevPageButton, manualNextPageButton, controllerManualButton, moveManualButton,
		inventoryManualButton, bowManualButton, arrowManualButton, specialArrowManualButton, itemManualButton, gameManualButton
	}
	public ButtonType type;

	private bool isClicked = false;
	private XRControllerManager controller;

	void Update()
	{
		if (controller != null && !controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive && !controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive)
		{
			isClicked = false;
			controller = null;
		}
	}

	public void OnClick(Vector3 rayHitPosition, XRControllerManager controller)
	{
		if(!isClicked)
		{
			isClicked = true;
			this.controller = controller;

			SoundManager.Instance.Play(UI_ButtonSelect);

			if (type.Equals(ButtonType.startButton))
			{
				GameManager.Instance.LoadScene("MainScene");
				//isClicked = false;
				//UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
			}
			else if (type.Equals(ButtonType.optionButton))
			{
				Option.Instance.transform.GetChild(0).gameObject.SetActive(true);
				if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("LobbyScene"))
				{
					if(Option.Instance.menu == null)
					{
						Option.Instance.menu = GameObject.Find("Menu");
					}
					Option.Instance.menu.SetActive(false);
				}
				else
				{
					//Option.Instance.transform.GetChild(1).gameObject.SetActive(true);
					//Time.timeScale = 0.0f;
					Transform temp = GameManager.Instance.controlManager.FindDevice(DeviceType.HMD).transform;
					while (temp.parent != null) { temp = temp.parent; }

					Option.Instance.transform.position = temp.position;
					Option.Instance.transform.rotation = Quaternion.Euler(0, GameManager.Instance.controlManager.FindDevice(DeviceType.HMD).transform.rotation.eulerAngles.y, 0);
				}
			}
			else if (type.Equals(ButtonType.manualButton))
			{
				transform.parent.GetChild(0).gameObject.SetActive(false);
				transform.parent.GetChild(1).gameObject.SetActive(false);
				transform.parent.GetChild(2).gameObject.SetActive(false);
				transform.parent.GetChild(3).gameObject.SetActive(false);
				transform.parent.GetChild(4).gameObject.SetActive(false);
				transform.parent.GetChild(5).gameObject.SetActive(true);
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
				Option.Instance.transform.GetChild(0).gameObject.SetActive(false);
				Option.Instance.transform.GetChild(1).gameObject.SetActive(false);
				if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("LobbyScene"))
				{
					GameManager.Instance.LoadScene("MainScene");
					isClicked = false;
				}
			}
			else if (type.Equals(ButtonType.volumeUpButton))
			{
			}
			else if (type.Equals(ButtonType.volumeDownButton))
			{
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
				if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("MainScene"))
				{
					Time.timeScale = 1.0f;
					Option.Instance.transform.GetChild(0).gameObject.SetActive(false);
					Option.Instance.transform.GetChild(1).gameObject.SetActive(false);
					GameManager.Instance.LoadScene("MainScene");
					isClicked = false;
				}
				/*else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("LobbyScene"))
				{
					StartCoroutine(GameManager.instance.MoveToNextScene("LobbyScene"));
				}*/
			}
			else if (type.Equals(ButtonType.lobbyButton))
			{
				Time.timeScale = 1.0f;
				Option.Instance.transform.GetChild(0).gameObject.SetActive(false);
				Option.Instance.transform.GetChild(1).gameObject.SetActive(false);
				if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("MainScene"))
				{
					GameManager.Instance.LoadScene("LobbyScene");
					isClicked = false;
				}
				else if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("LobbyScene"))
				{
					Option.Instance.menu.SetActive(true);
				}
			}
			else if (type.Equals(ButtonType.soundSlider))
			{
			}
			else if (type.Equals(ButtonType.waveStartButton))
			{
				EnemySpawner spawner = GameObject.FindObjectOfType<EnemySpawner>();
				spawner.WaveStart();
			}
			else if (type.Equals(ButtonType.shopCloseButton))
			{
				Shop shop = FindObjectOfType<Shop>();
				shop.gameObject.SetActive(false);
				shop.spawner.WaveStart();
				SoundManager.Instance.Play(shop.systemRoundStart);
			}
			else if (type.Equals(ButtonType.shopButton0))
			{
				Shop shop = FindObjectOfType<Shop>();
				shop.itemSelection = 0;
			}
			else if (type.Equals(ButtonType.shopButton1))
			{
				Shop shop = FindObjectOfType<Shop>();
				shop.itemSelection = 1;
			}
			else if (type.Equals(ButtonType.shopButton2))
			{
				Shop shop = FindObjectOfType<Shop>();
				shop.itemSelection = 2;
			}
			else if (type.Equals(ButtonType.shopButton3))
			{
				Shop shop = FindObjectOfType<Shop>();
				shop.itemSelection = 3;
			}
			else if (type.Equals(ButtonType.shopButton4))
			{
				Shop shop = FindObjectOfType<Shop>();
				shop.itemSelection = 4;
			}
			else if (type.Equals(ButtonType.shopButton5))
			{
				Shop shop = FindObjectOfType<Shop>();
				shop.itemSelection = 5;
			}
			else if (type.Equals(ButtonType.shopButton6))
			{
				Shop shop = FindObjectOfType<Shop>();
				shop.itemSelection = 6;
			}
			else if (type.Equals(ButtonType.shopButton7))
			{
				Shop shop = FindObjectOfType<Shop>();
				shop.itemSelection = 7;
			}
			else if (type.Equals(ButtonType.buyButton))
			{
				Shop shop = FindObjectOfType<Shop>();
				shop.BuyItem(controller);
			}
			else if (type.Equals(ButtonType.manualClose))
			{
				transform.parent.parent.GetChild(0).gameObject.SetActive(true);
				transform.parent.parent.GetChild(1).gameObject.SetActive(true);
				transform.parent.parent.GetChild(2).gameObject.SetActive(true);
				transform.parent.parent.GetChild(3).gameObject.SetActive(true);
				transform.parent.parent.GetChild(4).gameObject.SetActive(true);
				transform.parent.parent.GetChild(5).gameObject.SetActive(false);
			}
			else if (type.Equals(ButtonType.manualPrevPageButton))
			{
				Manual manual = FindObjectOfType<Manual>();
				if (manual.currentPage > 1) { manual.currentPage--; }
			}
			else if (type.Equals(ButtonType.manualNextPageButton))
			{
				Manual manual = FindObjectOfType<Manual>();
				if (manual.currentPage < manual.maxPage) { manual.currentPage++; }
			}
			else if (type.Equals(ButtonType.controllerManualButton))
			{
				Manual manual = FindObjectOfType<Manual>();
				manual.selection = 0;
				manual.currentPage = 1;
			}
			else if (type.Equals(ButtonType.moveManualButton))
			{
				Manual manual = FindObjectOfType<Manual>();
				manual.selection = 1;
				manual.currentPage = 1;
			}
			else if (type.Equals(ButtonType.inventoryManualButton))
			{
				Manual manual = FindObjectOfType<Manual>();
				manual.selection = 2;
				manual.currentPage = 1;
			}
			else if (type.Equals(ButtonType.bowManualButton))
			{
				Manual manual = FindObjectOfType<Manual>();
				manual.selection = 3;
				manual.currentPage = 1;
			}
			else if (type.Equals(ButtonType.arrowManualButton))
			{
				Manual manual = FindObjectOfType<Manual>();
				manual.selection = 4;
				manual.currentPage = 1;
			}
			else if (type.Equals(ButtonType.specialArrowManualButton))
			{
				Manual manual = FindObjectOfType<Manual>();
				manual.selection = 5;
				manual.currentPage = 1;
			}
			else if (type.Equals(ButtonType.itemManualButton))
			{
				Manual manual = FindObjectOfType<Manual>();
				manual.selection = 6;
				manual.currentPage = 1;
			}
			else if (type.Equals(ButtonType.gameManualButton))
			{
				Manual manual = FindObjectOfType<Manual>();
				manual.selection = 7;
				manual.currentPage = 1;
			}
		}

		if (type.Equals(ButtonType.volumeUpButton))
		{
			Option option = FindObjectOfType<Option>();
			option.Volume += 0.05f;
		}
		else if (type.Equals(ButtonType.volumeDownButton))
		{
			Option option = FindObjectOfType<Option>();
			option.Volume -= 0.05f;
		}
		else if (type.Equals(ButtonType.soundSlider))
		{
			Option.Instance.Volume = transform.InverseTransformPoint(rayHitPosition).x + 0.5f;
		}
	}
}
