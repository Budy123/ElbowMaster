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

			if(optionButtonclicked == true)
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
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainScene" && Option.instance.transform.GetChild(0).gameObject.activeSelf == false)
		{
			line.enabled = false;
		}
		else
		{
			line.enabled = true;
		}

		line.SetPosition(0, transform.position);
		line.SetPosition(1, -transform.up * 10.0f);

		Debug.DrawRay(transform.position, -transform.up, Color.red, 10f);
		if (Physics.Raycast(transform.position, -transform.up, out RaycastHit hit, 10.0f))
		{
			line.SetPosition(1, hit.point);
			if (hit.transform.CompareTag("Button") == true)
			{
				if (controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive)
				{
					hit.transform.GetComponent<XRUIButton>().OnClick(hit.point);
				}
			}
		}

		// 옵션 버튼을 누르면 옵션이 뜨도록 하는 임시 코드
		if (controller.XRButtons[UnityEngine.XR.CommonUsages.menuButton].isActive)
        {
			if(!OptionButtonclicked)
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
		if (Option.instance.transform.GetChild(0).gameObject.activeSelf == false)
		{
			Option.instance.transform.GetChild(0).gameObject.SetActive(true);
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "LobbyScene")
			{
				if (Option.instance.menu == null)
				{
					Option.instance.menu = GameObject.Find("Menu");
				}
				Option.instance.menu.SetActive(false);
			}
			else
			{
				//Option.instance.transform.GetChild(1).gameObject.SetActive(true);
				//Time.timeScale = 0.0f;
				Transform temp = controller.transform;
				while (temp.parent != null) { temp = temp.parent; }

				Option.instance.transform.position = temp.position;
				Option.instance.transform.rotation = Quaternion.Euler(0, GameManager.instance.controlManager.FindDevice(DeviceType.HMD).transform.rotation.eulerAngles.y, 0); ;
			}
		}
		else
		{
			Option.instance.transform.GetChild(0).gameObject.SetActive(false);
			if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "LobbyScene")
			{
				if (Option.instance.menu == null)
				{
					Option.instance.menu = GameObject.Find("Menu");
				}
				Option.instance.menu.SetActive(true);
			}
			else
			{
				//Option.instance.transform.GetChild(1).gameObject.SetActive(true);
				//Time.timeScale = 0.0f;
				Transform temp = controller.transform;
				while (temp.parent != null) { temp = temp.parent; }

				Option.instance.transform.position = temp.position;
				Option.instance.transform.rotation = Quaternion.Euler(0, GameManager.instance.controlManager.FindDevice(DeviceType.HMD).transform.rotation.eulerAngles.y, 0); ;
			}
		}
	}
}
