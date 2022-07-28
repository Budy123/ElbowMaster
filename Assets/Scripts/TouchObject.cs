using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchObject : MonoBehaviour
{
	private XRControllerManager controller;

	[HideInInspector]
	public GrabableObject touchObject = null;
	[HideInInspector]
	public StringGrab touchBow = null;

	void Start()
	{
		controller = GetComponent<XRControllerManager>();
	}

	private void Update()
	{
		if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true && touchObject != null)
		{
			for (int i = 0; i < transform.childCount; i = i + 1)
			{
				if (transform.GetChild(i).CompareTag("Bow") == true)
				{
					transform.GetChild(i).gameObject.SetActive(false);
				}
			}
		}
		else
		{
			for (int i = 0; i < transform.childCount; i = i + 1)
			{
				if (transform.GetChild(i).CompareTag("Bow") == true)
				{
					transform.GetChild(i).gameObject.SetActive(true);
				}
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Arrow") == true || other.CompareTag("Item") == true)
		{
			Transform temp = other.transform.parent;
			if (other.CompareTag("Arrow") == true)
			{
				while (temp.parent != null) { temp = temp.parent; }
			}
			else if (other.CompareTag("Item") == true)
			{
				while (temp.parent.parent != null) { temp = temp.parent; }
			}

			if (touchObject == null)
			{
				touchObject = temp.GetComponent<GrabableObject>();
			}
		}
		else if(other.CompareTag("Bow") == true)
		{
			if (touchBow == null)
			{
				touchBow = other.GetComponent<StringGrab>();
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Arrow") == true || other.CompareTag("Item") == true)
		{
			Transform temp = other.transform.parent;
			if(other.CompareTag("Arrow") == true)
			{
				while (temp.parent != null) { temp = temp.parent; }
			}
			else if(other.CompareTag("Item") == true)
			{
				while (temp.parent.parent != null) { temp = temp.parent; }
			}

			if (touchObject != null)
			{
				if (touchObject.gameObject.Equals(temp.gameObject))
				{
					touchObject = null;
				}
			}
		}
		else if(other.CompareTag("Bow") == true)
		{
			if (touchBow != null)
			{
				if (touchBow.gameObject.Equals(other.gameObject))
				{
					touchBow = null;
				}
			}
		}
	}
}
