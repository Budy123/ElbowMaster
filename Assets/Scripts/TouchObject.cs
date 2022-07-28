using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchObject : MonoBehaviour
{
	private XRControllerManager controller;

	public GrabableObject touchObject = null;
	[HideInInspector]
	public StringGrab touchBow = null;

	void Start()
	{
		controller = GetComponent<XRControllerManager>();
	}

	private void Update()
	{
		if(touchObject != null && touchObject.gameObject.activeSelf == false)
		{
			touchObject = null;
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

				if (touchObject.isHolding)
					touchObject = null;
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
