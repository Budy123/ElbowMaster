using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectGrab : MonoBehaviour
{
#if UNITY_EDITOR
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
#endif
	private float ThrowingForce = 100.0f; //오브젝트를 손에 쥐고 던지는 힘
	private bool isGrab;
	public bool IsGrab
	{
		get { return isGrab; }
		set 
		{
			isGrab = value;

			//다른 컨트롤러에 쥐어져있는 오브젝트를 빼앗아 드는 로직
			//컨트롤러의 트리거 버튼이 눌려있다면 or 컨트롤러의 그랩버튼이 눌려있다면 //관리중인 오브젝트가 없다면 //접촉해있는 다른 컨트롤러가 있다면
			if (isGrab && GrabObject == null && otherController != null)
			{
				GrabObject = otherController.GetComponent<ObjectGrab>().GrabObject; //다른 컨트롤러에서 관리하던 오브젝트를 현재 컨트롤러에서도 관리하기 시작함 
				GrabObject.controller = controller; //오브젝트에 접촉되어있는 컨트롤러를 현재 컨트롤러로 변경함
				otherController.GetComponent<ObjectGrab>().GrabObject = null; //다른 컨트롤러가 하고있던 오브젝트의 관리를 이곳에서 해제함
			}
		}
	}

	private XRControllerManager controller; //현재 컨트롤러의 정보
	private XRControllerManager otherController; //현재 컨트롤러에 접촉한 다른 컨트롤러의 정보
	private ItemObject grabObject;
	public ItemObject GrabObject
	{
		get { return grabObject; }
		set
		{
			//만약 오브젝트의 관리가 해제된다면
			if (value == null)
			{
				grabObject.controller = null; //오브젝트에 접촉된 컨트롤러의 정보를 삭제함
			}
			grabObject = value;
		}
	}

	// Start is called before the first frame update
	void Start()
    {
		controller = GetComponent<XRControllerManager>(); //현재 컨트롤러의 정보를 받아옴
	}

    // Update is called once per frame
    void FixedUpdate()
    {
		//컨트롤러에 닿아있는 오브젝트가 있다면 //오브젝트가 비활성화된 상태라면
		if (GrabObject != null && GrabObject.gameObject.activeSelf == false)
		{
			GrabObject = null; //오브젝트의 관리를 종료함
		}

		//컨트롤러의 트리거 버튼이 눌려있다면 or 컨트롤러의 그립버튼이 눌려있다면
		if (controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive)
		{
			if(!IsGrab) { IsGrab = true; }
		}
		else
		{
			if (IsGrab) { IsGrab = false; }
		}

		//컨트롤러에 닿아있는 오브젝트가 있다면 //오브젝트가 던져진 상태가 아니라면 //오브젝트가 활에 거치된 상태가 아니라면 //오브젝트가 땅에 떨어진 상태가 아니라면 //컨트롤러의 트리거 버튼이 눌려있다면 or 컨트롤러의 그립버튼이 눌려있다면
		if (GrabObject != null && !GrabObject.IsThrowing && !GrabObject.IsHolding && !GrabObject.IsGrounded && IsGrab)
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
