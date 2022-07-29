using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public abstract class ItemObject : MonoBehaviour
{
	[UnityEditor.CustomEditor(typeof(ItemObject))]
	private class ItemObjectInspector : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			UnityEditor.EditorGUILayout.HelpBox("이 스크립트는 오브젝트에 배치하는 스크립트가 아닙니다.", UnityEditor.MessageType.Warning);
			base.OnInspectorGUI();
		}
	}

	public enum TypeOfItem { Null, normalArrow, fireArrow, waterArrow, lightingArrow, explosionArrow, SteamArrow, lightingStormArrow, hpPotion, holyWater, decoy, dagger }
    public TypeOfItem itemType = TypeOfItem.Null;
	private bool isGrabbing;
	public bool IsGrabbing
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
    private bool isThrowing;
	public bool IsThrowing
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
	private bool isHolding;
	public bool IsHolding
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

	public XRControllerManager controller;
	public Rigidbody RB;

	private void Start()
	{
		RB = GetComponent<Rigidbody>();
	}
}
