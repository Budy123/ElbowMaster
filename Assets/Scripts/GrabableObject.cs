using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabableObject : MonoBehaviour
{
	[HideInInspector]
	public XRControllerManager controller;
	private Rigidbody _rigidbody;

	// Start is called before the first frame update
	void Start()
	{
		_rigidbody = GetComponent<Rigidbody>();
	}

    // Update is called once per frame
    void Update()
	{
		if (controller != null)
		{
			if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
			{
				_rigidbody.isKinematic = true;
				_rigidbody.useGravity = false;
				transform.position = controller.controllerObject.transform.GetChild(0).transform.position;
				transform.rotation = controller.controllerObject.transform.GetChild(0).transform.rotation;
			}
			else if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == false)
			{
				_rigidbody.isKinematic = false;
				_rigidbody.useGravity = true;
			}
		}
		else if (controller == null)
		{
			//_rigidbody.isKinematic = false;
			//_rigidbody.useGravity = true;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		//충돌한 오브젝트가 Controller라면
		if (other.CompareTag("GameController") == true)
		{
			if(controller == null)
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
			if(controller != null)
			{
				if (other.gameObject == controller.gameObject)
				{
					controller = null;
				}
			}
		}
	}
}
