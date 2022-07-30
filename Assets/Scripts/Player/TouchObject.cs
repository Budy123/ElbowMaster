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
			while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }

			if (touchObject == null)//닿아있는 오브젝트가 없었다면
			{
				touchObject = temp.GetComponent<GrabableObject>();//오브젝트의 관리를 시작함

				if (touchObject.isHolding && touchObject.isThrowing)//오브젝트가 활에 거치되어있다면 
				{
					touchObject = null; //오브젝트의 관리를 해제함
				}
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
			while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }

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
