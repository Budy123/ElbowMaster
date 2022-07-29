using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectGrab : MonoBehaviour
{
	[UnityEditor.CustomEditor(typeof(ObjectGrab))]
	private class ObjectGrabInspector : UnityEditor.Editor
	{
		//private ObjectGrab OG;
		//public void OnEnable()
		//{
		//	OG = (ObjectGrab)target;
		//}
	
		public override void OnInspectorGUI() 
		{
			UnityEditor.EditorGUILayout.HelpBox("이 스크립트는 반드시 양쪽 컨트롤러 오브젝트에 배치해야 합니다.", UnityEditor.MessageType.None);

			//item.itemType = (ItemType)UnityEditor.EditorGUILayout.EnumPopup("Item Type", item.itemType);
			//if (item.itemType.Equals(ItemType.HP_Potion))
			//{
			//	item.restoreHealthPoint = UnityEditor.EditorGUILayout.IntField("restore Health Point", item.restoreHealthPoint);
			//}
			//else if (item.itemType.Equals(ItemType.holy_Water))
			//{
			//	item.invincibleTime = UnityEditor.EditorGUILayout.FloatField("invincible Time", item.invincibleTime);
			//}
			

			base.OnInspectorGUI();
		}
	}

	private float ThrowingForce = 100.0f;
	private bool isGrab;
	public bool IsGrab
	{
		get { return isGrab; }
		set 
		{
			isGrab = value;

			//컨트롤러의 트리거 버튼이 눌려있다면 or //컨트롤러의 그랩버튼이 눌려있다면 //관리중인 오브젝트가 없다면 //접촉해있는 다른 컨트롤러가 있다면
			if (isGrab && GrabObject == null && otherController != null)
			{
				GrabObject = otherController.GetComponent<ObjectGrab>().GrabObject;
				GrabObject.controller = controller;
				otherController.GetComponent<ObjectGrab>().GrabObject = null;
			}
		}
	}

	private XRControllerManager controller;
	private XRControllerManager otherController;
	private ItemObject grabObject;
	public ItemObject GrabObject
	{
		get { return grabObject; }
		set
		{
			if (value == null)
			{
				grabObject.controller = null;
			}
			grabObject = value;
		}
	}

	// Start is called before the first frame update
	void Start()
    {
		controller = GetComponent<XRControllerManager>();
	}

    // Update is called once per frame
    void FixedUpdate()
    {
		//컨트롤러에 닿아있는 오브젝트가 있다면 //오브젝트가 비활성화된 상태라면
		if (GrabObject != null && GrabObject.gameObject.activeSelf == false)
		{
			GrabObject = null; //오브젝트의 관리를 종료함
		}

		//컨트롤러의 트리거 버튼이 눌려있다면 or //컨트롤러의 그랩버튼이 눌려있다면
		if (controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive)
		{
			if(!IsGrab) { IsGrab = true; }
		}
		else
		{
			if (IsGrab) { IsGrab = false; }
		}

		//컨트롤러에 닿아있는 오브젝트가 있다면 //오브젝트가 던져진 상태가 아니라면 //오브젝트가 활에 거치된 상태가 아니라면 //컨트롤러의 트리거 버튼이 눌려있다면 or 컨트롤러의 그랩버튼이 눌려있다면
		if (GrabObject != null && !GrabObject.IsThrowing && !GrabObject.IsHolding && IsGrab)
		{
			if (!GrabObject.IsGrabbing) { GrabObject.IsGrabbing = true; } //오브젝트를 잡고 있는 상태로 변경
			GrabObject.transform.rotation = controller.controllerObject.interactPos.rotation; //손에 쥔 오브젝트의 각도를 컨트롤러의 각도와 같게 함
			GrabObject.transform.position = controller.controllerObject.interactPos.position; //손에 쥔 오브젝트의 위치를 컨트롤러의 위치와 같게 함
		}
		else
		{
			if (GrabObject.IsGrabbing) { GrabObject.IsGrabbing = false; } //오브젝트를 놓고 있는 상태로 변경
			if (!GrabObject.IsThrowing) { GrabObject.IsThrowing = true; } //오브젝트가 던져진 상태로 변경
			GrabObject.RB.AddForce(controller.XR3DAxies[UnityEngine.XR.CommonUsages.deviceVelocity].value * ThrowingForce); //오브젝트에 손을 휘두른 방향으로 힘을 가함
			GrabObject = null; //오브젝트의 관리를 종료함
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		//충돌한 오브젝트가 아이템이라면
		if (other.CompareTag("ItemObject"))
		{
			ItemObject temp = other.GetComponent<ItemObject>();

			//관리중인 오브젝트가 없다면
			if (GrabObject == null)
			{
				//오브젝트를 관리중인 컨트롤러가 없다면
				if(temp.controller == null)
				{
					temp.controller = controller; //컨트롤러가 오브젝트의 관리자가 됨
					GrabObject = temp; //오브젝트의 관리를 시작함
				}
			}
		}
		//충돌한 오브젝트가 컨트롤러라면
		else if(other.CompareTag("GameController"))
		{
			//충돌한 오브젝트가 자기 자신과 다르다면
			if(other.gameObject != gameObject)
			{
				otherController = other.GetComponent<XRControllerManager>(); //다른 손 컨트롤러의 관리를 시작함
			}
		}
	}
	private void OnCollisionEnter(Collision collision)
	{
		//충돌한 오브젝트가 아이템이라면
		if (collision.gameObject.CompareTag("ItemObject"))
		{
			ItemObject temp = collision.gameObject.GetComponent<ItemObject>();

			//관리중인 오브젝트가 없다면
			if (GrabObject == null)
			{
				//오브젝트를 관리중인 컨트롤러가 없다면
				if (temp.controller == null)
				{
					temp.controller = controller; //컨트롤러가 오브젝트의 관리자가 됨
					GrabObject = temp; //오브젝트의 관리를 시작함
				}
			}
		}
		//충돌한 오브젝트가 컨트롤러라면
		else if (collision.gameObject.CompareTag("GameController"))
		{
			//충돌한 오브젝트가 자기 자신과 다르다면
			if (collision.gameObject != gameObject)
			{
				otherController = collision.gameObject.GetComponent<XRControllerManager>(); //다른 손 컨트롤러의 관리를 시작함
			}
		}
	}
}
