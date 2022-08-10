using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public abstract class ItemObject : MonoBehaviour
{
#if UNITY_EDITOR
	[UnityEditor.CustomEditor(typeof(ItemObject))] private class ItemObjectInspector : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			UnityEditor.EditorGUILayout.HelpBox("이 스크립트는 오브젝트에 배치하는 스크립트가 아닙니다.", UnityEditor.MessageType.Warning);
			base.OnInspectorGUI();
		}
	}
#endif
	private bool isGrabbing = false; public bool IsGrabbing
	{ 
		get { return isGrabbing; }
		set
		{
			isGrabbing = value;

			//컨트롤러가 오브젝트를 손에 쥐고 있는 상태라면
			if (isGrabbing)
			{
				RB.isKinematic = true; //물리적인 충돌이 일어나지 않음
				RB.useGravity = false; //중력을 적용하지 않음
			}
			//컨트롤러가 오브젝트를 손에 쥐고 있지 않은 상태라면
			else
			{
				RB.isKinematic = false; //물리적인 충돌이 일어남
				RB.useGravity = true; //중력을 적용함
			}
		} 
	}
    private bool isThrowing = false; public bool IsThrowing
	{
		get { return isThrowing; }
		set
		{
			isThrowing = value;

			//오브젝트가 던져진 상황이라면
			if(isThrowing)
			{
				RB.isKinematic = false; //물리적인 충돌이 일어남
				RB.useGravity = true; //중력을 적용함
			}
		}
	}
	private bool isHolding = false; public bool IsHolding
	{
		get { return isHolding; }
		set
		{
			isHolding = value;

			//오브젝트가 활에 거치된 상황이라면
			if (isHolding)
			{
				RB.isKinematic = true; //물리적인 충돌이 일어나지 않음
				RB.useGravity = false; //중력을 적용하지 않음
			}
			//오브젝트가 활에 거치되어있지 않은 상황이라면
			else
			{
				RB.isKinematic = false; //물리적인 충돌이 일어남
				RB.useGravity = true; //중력을 적용함
			}
		}
	}
	private bool isGrounded = false; public bool IsGrounded
	{
		get { return isGrounded; }
		set
		{
			isGrounded = value;

			//오브젝트가 땅에 닿아있는 상태라면
			if (isGrounded)
			{
				RB.isKinematic = true; //물리적인 충돌이 일어나지 않음
				RB.useGravity = false; //중력을 적용하지 않음
			}
			//오브젝트가 땅에 닿아있지 않은 상태라면
			else
			{
				RB.isKinematic = false; //물리적인 충돌이 일어남
				RB.useGravity = true; //중력을 적용함
			}
		}
	}

	[HideInInspector]
	public XRControllerManager controller;
	[HideInInspector]
	public Rigidbody RB;
	public Inventory inventory;

	protected virtual void Awake()
	{
		RB = GetComponent<Rigidbody>();
	}

	private void FixedUpdate()
	{
		//오브젝트가 던져진 상태이고 땅에 충돌하지 않았다면
		if(IsThrowing && !IsGrounded)
		{
			transform.LookAt(RB.velocity); //오브젝트가 날아가는 방향을 바라봄
		}
	}

	protected virtual void OnDisable()
	{
		IsGrabbing = false;
		IsThrowing = false;
		IsHolding = false;
		IsGrounded = false;
		RB.isKinematic = false;
		RB.useGravity = true;

		/*ObjectGrab og = controller.GetComponent<ObjectGrab>();
		if (controller != null && og.GrabObject.gameObject.Equals(gameObject))
		{
			og.GrabObject = null;
		}*/
	}

	protected virtual void OnTriggerEnter(Collider other)
	{
		//충돌한 오브젝트가 컨트롤러가 아니라면 //충돌한 오브젝트가 활이 아니라면 //화살이 아니라면 //사용하는 아이템이 아니라면
		if (!other.CompareTag("GameController") && !other.CompareTag("Player") && !other.CompareTag("PlayerPart")
			&& !other.CompareTag("Bow") && !other.CompareTag("Arrow") && !other.CompareTag("Item"))
		{
			//컨트롤러가 오브젝트를 들고 있는 상황이 아니라면 //오브젝트가 활에 거치된 상태가 아니라면 //오브젝트가 던져진 상태라면
			if(!IsGrabbing && !IsHolding && IsThrowing)
			{
				IsGrounded = true;
			}
		}
	}

	protected virtual void OnCollisionEnter(Collision collision)
	{
		//충돌한 오브젝트가 컨트롤러가 아니라면 //충돌한 오브젝트가 활이 아니라면 //화살이 아니라면 //사용하는 아이템이 아니라면
		if (!collision.gameObject.CompareTag("GameController") && !collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("PlayerPart") 
			&& !collision.gameObject.CompareTag("Bow") && !collision.gameObject.CompareTag("Arrow") && !collision.gameObject.CompareTag("Item"))
		{
			//컨트롤러가 오브젝트를 들고 있는 상황이 아니라면 //오브젝트가 활에 거치된 상태가 아니라면 //오브젝트가 던져진 상태라면
			if (!IsGrabbing && !IsHolding && IsThrowing)
			{
				IsGrounded = true;
			}
		}
	}
}
