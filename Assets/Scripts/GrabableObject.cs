using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabableObject : MonoBehaviour
{
	[HideInInspector]
	public XRControllerManager controller;
	[HideInInspector]
	public bool isHolding = false;
	private Rigidbody _rigidbody;

	// Start is called before the first frame update
	void Start()
	{
		_rigidbody = GetComponent<Rigidbody>();
	}

	// Update is called once per frame
	void Update()
	{
		//활에 거치되어있지 않다면
		//if (isHolding == false)
		//{
		//	//히트박스에 컨트롤러가 접촉되어있고, 그립버튼이 눌려있다면
		//	if (controller != null && controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
		//	{
		//		if (_rigidbody.isKinematic == false) { _rigidbody.isKinematic = true; } //물리적인 충돌이 일어나지 않음
		//		if (_rigidbody.useGravity == true) { _rigidbody.useGravity = false; } //중력을 적용하지 않음
		//		transform.position = controller.controllerObject.interactPos.position;
		//		transform.rotation = controller.controllerObject.interactPos.rotation;
		//	}
		//	//히트박스에 컨트롤러가 없거나 그립버튼이 안눌려있다면
		//	if (controller == null || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == false)
		//	{
		//		if (_rigidbody.isKinematic == true) { _rigidbody.isKinematic = false; } //물리적인 충돌을 함
		//		if (_rigidbody.useGravity == false) { _rigidbody.useGravity = true; } //중력을 적용함
		//	}
		//}
		////활에 거치되어있다면
		//if (isHolding == true)
		//{
		//	if (_rigidbody.isKinematic == false) { _rigidbody.isKinematic = true; } //물리적인 충돌이 일어나지 않음
		//	if (_rigidbody.useGravity == true) { _rigidbody.useGravity = false; } //중력을 적용하지 않음
		//}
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
