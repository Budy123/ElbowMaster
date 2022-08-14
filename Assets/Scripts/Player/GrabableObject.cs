using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabableObject : MonoBehaviour
{
	[HideInInspector]
	public XRControllerManager controller;
	private TouchObject touch;
	[HideInInspector]
	public bool isHolding = false;
	[HideInInspector]
	public bool isThrowing = false;
	[HideInInspector]
	public Vector3 pos = Vector3.zero;
	
	private Rigidbody rb;

	// Start is called before the first frame update
	void Start()
	{
		rb = GetComponent<Rigidbody>();
	}

    private void OnDisable()
    {
		isThrowing = false;
		isHolding = false;
		pos = Vector3.zero;
		controller = null;
	}

    // Update is called once per frame
    void Update()
	{
		if(gameObject.CompareTag("Arrow"))
		{
			if(GetComponent<Arrow>().IsShooting)
			{
				return;
			}
		}

		//던져진 상태가 아니라면
		if(!isThrowing)
		{
			//활에 거치되어있지 않다면
			if (!isHolding)
			{
				//히트박스에 컨트롤러가 접촉되어있고, 그립버튼이 눌려있다면
				if (controller != null && (controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive))
				{
					GetComponent<ItemObject>().IsGrabbing = true;
					if (!rb.isKinematic) { rb.isKinematic = true; } //물리적인 충돌이 일어나지 않음
					if (rb.useGravity) { rb.useGravity = false; } //중력을 적용하지 않음
					transform.position = controller.controllerObject.interactPos.position;
					transform.rotation = controller.controllerObject.interactPos.rotation;

					pos = controller.XR3DAxies[UnityEngine.XR.CommonUsages.deviceVelocity].value;
					/*if (controller.GetComponent<TouchObject>().touchBow != null)
					{
						pos = Vector3.zero;
					}*/
				}
				else //히트박스에 컨트롤러가 없거나 그립버튼이 안눌려있다면
				{
					GetComponent<ItemObject>().IsGrabbing = false;
					if (rb.isKinematic) { rb.isKinematic = false; } //물리적인 충돌을 함
					if (!rb.useGravity) { rb.useGravity = true; } //중력을 적용함

					if (!pos.Equals(Vector3.zero))
					{
						rb.AddForce(pos * 100.0f);
						rb.AddRelativeTorque(pos * 100f);
						pos = Vector3.zero;
						isThrowing = true;
						if (!GetComponent<ItemObject>().IsThrowing) { GetComponent<ItemObject>().IsThrowing = true; }
						if (touch != null) { touch.touchObject = null; }
					}

					touch = null;
					controller = null;
				}
			}
			//활에 거치되어있다면
			else
			{
				GetComponent<ItemObject>().IsGrabbing = false;
				if (!rb.isKinematic) { rb.isKinematic = true; } //물리적인 충돌이 일어나지 않음
				if (rb.useGravity) { rb.useGravity = false; } //중력을 적용하지 않음
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		//DebugLogs.GameLog("Item Name : " + name + ", GO Name : " + other.tag);
		//충돌한 오브젝트가 Controller라면
		if (other.CompareTag("GameController"))
		{
			TouchObject to = other.GetComponent<TouchObject>();
			//if (other.GetComponent<TouchObject>().touchObject == null || (other.GetComponent<TouchObject>().touchObject != null && other.GetComponent<TouchObject>().touchObject.gameObject == gameObject))
			if (to != null && to.touchObject != null && to.touchObject.gameObject.Equals(gameObject)) // 손에 잡은 아이템이 자신과 같으면
			{
				if (controller == null)
				{
					controller = other.GetComponent<XRControllerManager>();
					touch = to;
				}
			}
		}
	}
}
