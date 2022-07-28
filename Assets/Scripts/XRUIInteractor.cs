using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XRUIInteractor : MonoBehaviour
{
	private XRControllerManager controller;
	private LineRenderer line;
	[SerializeField]
	private Material mater;

	private XRUIButton optionButton;

	// Start is called before the first frame update
	void Start()
	{
		controller = GetComponent<XRControllerManager>();
		if (GetComponent<LineRenderer>() == null) { gameObject.AddComponent<LineRenderer>(); }
		line = GetComponent<LineRenderer>();
		line.startWidth = 0.01f;
		line.material = mater;


		// 옵션 버튼을 누르면 옵션이 뜨도록 하는 임시 코드
		optionButton = new XRUIButton();
		optionButton.type = XRUIButton.ButtonType.optionButton;
	}

	// Update is called once per frame
	void Update()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainScene")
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
				if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
				{
					hit.transform.GetComponent<XRUIButton>().OnClick();
				}
			}
		}
		// 옵션 버튼을 누르면 옵션이 뜨도록 하는 임시 코드
		if (controller.XRButtons[UnityEngine.XR.CommonUsages.menuButton].isActive)
        {
			optionButton.OnClick();
        }
	}
}
