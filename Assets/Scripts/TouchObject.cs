using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchObject : MonoBehaviour
{
	[HideInInspector]
	public GrabableObject touchObject = null;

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
	}
}
