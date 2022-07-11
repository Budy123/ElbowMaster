using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quiver : MonoBehaviour
{
	public Vector3 UIPosition;

	private XRControllerManager controller;
	public GameObject arrowSelectionUI;
	public GameObject arrowPrefab;
	private GameObject arrow;

	// Start is called before the first frame update
	void Start()
	{

	}

	// Update is called once per frame
	void Update()
	{
		if (arrow == null)
		{
			arrow = Instantiate(arrowPrefab);
			arrow.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
			arrow.transform.parent = transform;
			arrow.transform.localPosition = new Vector3(0, 0.6f, 0);
		}
		if (arrow != null)
		{
			if(arrow.GetComponent<GrabableObject>().controller != null)
			{
				if (arrow.GetComponent<GrabableObject>().controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
				{
					arrow.transform.parent = null;
					arrow = null;
				}
			}
		}

		if (controller != null)
		{
			arrowSelectionUI.SetActive(true);

			arrowSelectionUI.GetComponent<RectTransform>().anchoredPosition3D = controller.transform.parent.GetChild(0).position + UIPosition;
			arrowSelectionUI.GetComponent<RectTransform>().rotation = Quaternion.LookRotation(arrowSelectionUI.GetComponent<RectTransform>().position - controller.transform.parent.GetChild(0).position);

			int segment = 4;
			Vector2 joyStickVector = controller.XR2DAxies[UnityEngine.XR.CommonUsages.primary2DAxis].value;
			if (joyStickVector == Vector2.zero)
			{

			}
			else if (joyStickVector != Vector2.zero)
			{
				if (arrow != null)
				{
					float range = (Mathf.Atan2(joyStickVector.y, joyStickVector.x) / (2 * Mathf.PI) * segment) - (1 / segment);
					if (range < 1)
					{
						arrowSelectionUI.transform.GetChild(0).GetComponent<UnityEngine.UI.Text>().text = "normal";
						arrow.GetComponent<Arrow>().ElementType = WeakPointType.normal;
					}
					else if (range < 2)
					{
						arrowSelectionUI.transform.GetChild(0).GetComponent<UnityEngine.UI.Text>().text = "fire";
						arrow.GetComponent<Arrow>().ElementType = WeakPointType.fire;
					}
					else if (range < 3)
					{
						arrowSelectionUI.transform.GetChild(0).GetComponent<UnityEngine.UI.Text>().text = "water";
						arrow.GetComponent<Arrow>().ElementType = WeakPointType.water;
					}
					else if (range < 4)
					{
						arrowSelectionUI.transform.GetChild(0).GetComponent<UnityEngine.UI.Text>().text = "thunder";
						arrow.GetComponent<Arrow>().ElementType = WeakPointType.thunder;
					}
				}
			}
		}
		else if (controller == null)
		{
			arrowSelectionUI.SetActive(false);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		//충돌한 오브젝트가 Controller라면
		if (other.CompareTag("GameController") == true)
		{
			if (controller == null)
			{
				controller = other.GetComponent<XRControllerManager>();
			}
		}
	}
	private void OnTriggerExit(Collider other)
	{
		//벗어난 오브젝트가 Controller라면
		if (other.CompareTag("GameController") == true)
		{
			if (controller != null)
			{
				if (other.gameObject == controller.gameObject)
				{
					controller = null;
				}
			}
		}
	}
}
