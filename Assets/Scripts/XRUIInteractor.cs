using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XRUIInteractor : MonoBehaviour
{
	private bool optionButtonclicked = false;
	public bool OptionButtonclicked
	{
		get { return optionButtonclicked; }
		set 
		{
			optionButtonclicked = value;

			if(optionButtonclicked)
			{
				OnOptionButtonClicked();
			}
		}
	}

	private XRControllerManager controller;
	private LineRenderer line;
	[SerializeField]
	private Material mater;

	// Start is called before the first frame update
	void Start()
	{
		controller = GetComponent<XRControllerManager>();
		if (GetComponent<LineRenderer>() == null) { gameObject.AddComponent<LineRenderer>(); }
		line = GetComponent<LineRenderer>();
		line.startWidth = 0.01f;
		line.material = mater;
	}

	// Update is called once per frame
	void Update()
	{
		//만약 현재 씬이 메인 씬이라면 //옵션창이 켜져있지 않다면 //상점 창이 켜져있지 않다면
		if ((UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("MainScene") && !Option.Instance.transform.GetChild(0).gameObject.activeSelf && !Option.Instance.shop.activeSelf) ||
			UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("DeadScene") || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("CreditScene"))
		{
			line.enabled = false;
		}
		else
		{
			line.enabled = true;
		}

		line.SetPosition(0, transform.position);
		line.SetPosition(1, transform.position - transform.up * 10.0f);

		//Debug.DrawRay(transform.position, -transform.up, Color.red, 10f);
		if (Physics.Raycast(transform.position, -transform.up, out RaycastHit hit, 10.0f))
		{
			//DebugLogs.GameLog(hit.transform.name);
			line.SetPosition(1, hit.point);
			if (hit.transform.CompareTag("Button"))
			{
				if (controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive)
				{
                    if (!GameManager.Instance.sceneIsLoading)
                    {
						hit.transform.GetComponent<XRUIButton>().OnClick(hit.point, controller);
					}
				}
			}
		}

		// 옵션 버튼을 누르면 옵션이 뜨도록 하는 임시 코드
		if (controller.XRButtons[UnityEngine.XR.CommonUsages.menuButton].isActive)
        {
			if(!OptionButtonclicked && !GameManager.Instance.sceneIsLoading)
			{
				OptionButtonclicked = true;
			}
		}
		else
		{
			OptionButtonclicked = false;
		}
	}

	void OnOptionButtonClicked()
	{
		bool isActive = Option.Instance.transform.GetChild(0).gameObject.activeSelf;

		Option.Instance.transform.GetChild(0).gameObject.SetActive(!isActive);
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Equals("LobbyScene"))
		{
			if (Option.Instance.menu == null)
			{
				Option.Instance.menu = GameObject.Find("Menu");
			}
			Option.Instance.menu.SetActive(isActive);
		}
		else
		{
			//Option.Instance.transform.GetChild(1).gameObject.SetActive(true);
			//Time.timeScale = 0.0f;
			Transform temp = controller.transform;
			while (temp.parent != null) { temp = temp.parent; }

			Option.Instance.transform.position = temp.position;
			Option.Instance.transform.rotation 
				= Quaternion.Euler(0, GameManager.Instance.controlManager.FindDevice(DeviceType.HMD).transform.rotation.eulerAngles.y, 0);
		}
	}
}
