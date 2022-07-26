using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchObject : MonoBehaviour
{
	[HideInInspector]
	public GrabableObject touchObject = null;
	[HideInInspector]
	public StringGrab touchBow = null;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Arrow") == true || other.CompareTag("Item") == true)
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null) { temp = temp.parent; }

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
			while (temp.parent != null) { temp = temp.parent; }

			if (touchObject != null)
			{
				if (touchObject.gameObject == temp.gameObject)
				{
					touchObject = null;
				}
			}
		}
		else if(other.CompareTag("Bow") == true)
		{
			if (touchBow != null)
			{
				if (touchBow.gameObject == other.gameObject)
				{
					touchBow = null;
				}
			}
		}
	}
}
