using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bow : MonoBehaviour
{
	private XRControllerManager controller;

	private Rigidbody bowRigidbody;
	public bool bowEnabled = false;

	// Start is called before the first frame update
	void Start()
	{
		bowRigidbody = GetComponent<Rigidbody>();
	}

    // Update is called once per frame
    void Update()
	{
		if (controller != null)
		{
			if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true || bowEnabled == true)
			{
				bowRigidbody.isKinematic = true;
				bowRigidbody.useGravity = false;
				transform.position = controller.transform.position;

				transform.rotation = Quaternion.Euler(new Vector3(controller.transform.rotation.x + 90, controller.transform.rotation.y, controller.transform.rotation.z));
				//transform.rotation = controller.transform.rotation;
			}
		}
		else if (controller == null)
		{
			bowRigidbody.isKinematic = false;
			bowRigidbody.useGravity = true;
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
