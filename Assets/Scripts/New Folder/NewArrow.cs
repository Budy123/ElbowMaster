using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewArrow : ItemObject
{
	[UnityEditor.CustomEditor(typeof(NewArrow))]
	private class NewArrowInspector : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			UnityEditor.EditorGUILayout.HelpBox("이 스크립트는 화살 오브젝트에 배치하는 스크립트 입니다.", UnityEditor.MessageType.None);
			base.OnInspectorGUI();
		}
	}

	public TypeOfItem ItemType
	{
		get { return itemType; }
		set
		{
			itemType = value;

			//화살의 모습을 변경하는 로직
			//화살의 속성이 일반 화살 또는 속성 화살로 변경되었다면
			if(itemType == TypeOfItem.normalArrow || itemType == TypeOfItem.fireArrow || itemType == TypeOfItem.waterArrow || itemType == TypeOfItem.lightingArrow)
			{
				transform.GetChild(0).gameObject.SetActive(true); //일반 화살, 속성 화살에 쓰이는 모델링을 활성화함
				transform.GetChild(1).gameObject.SetActive(false); //조합 화살에 쓰이는 모델링을 비활성화함
				transform.GetChild(2).gameObject.SetActive(false); //조합 화살에 쓰이는 모델링을 비활성화함
				//화살의 속성이 일반 화살로 변경되었다면
				if (itemType == TypeOfItem.normalArrow)
				{
					transform.GetChild(0).GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1); //기본 화살에 해당하는 색상으로 변경함
				}
				//화살의 속성이 불 화살로 변경되었다면
				else if (itemType == TypeOfItem.fireArrow)
				{
					transform.GetChild(0).GetComponent<MeshRenderer>().material.color = new Color(1, 0, 0, 1); //불 화살에 해당하는 색상으로 변경함
				}
				//화살의 속성이 물 화살로 변경되었다면
				else if (itemType == TypeOfItem.waterArrow)
				{
					transform.GetChild(0).GetComponent<MeshRenderer>().material.color = new Color(0, 0, 1, 1); //물 화살에 해당하는 색상으로 변경함
				}
				//화살의 속성이 전기 화살로 변경되었다면
				else if (itemType == TypeOfItem.lightingArrow)
				{
					transform.GetChild(0).GetComponent<MeshRenderer>().material.color = new Color(0, 1, 0, 1); //전기 화살에 해당하는 색상으로 변경함
				}
			}
			//화살의 속성이 조합 화살로 변경되었다면
			else
			{
				transform.GetChild(0).gameObject.SetActive(false); //일반 화살, 속성 화살에 쓰이는 모델링을 비활성화함
				transform.GetChild(1).gameObject.SetActive(true); //조합 화살에 쓰이는 모델링을 활성화함
				transform.GetChild(2).gameObject.SetActive(true); //조합 화살에 쓰이는 모델링을 활성화함
				
				//화살의 속성이 폭발 화살로 변경되었다면
				if (itemType == TypeOfItem.explosionArrow)
				{
					transform.GetChild(1).GetComponent<MeshRenderer>().material.color = new Color(1, 0, 0, 1); //불 화살에 해당하는 색상으로 변경함
					transform.GetChild(2).GetComponent<MeshRenderer>().material.color = new Color(0, 1, 0, 1); //전기 화살에 해당하는 색상으로 변경함
					transform.GetChild(3).GetComponent<MeshRenderer>().material.color = new Color(1, 0, 0, 0.25f); //이펙트의 색상을 폭발 화살에 해당하는 색상으로 변경함
				}
				//화살의 속성이 증기 화살로 변경되었다면
				else if (itemType == TypeOfItem.SteamArrow)
				{
					transform.GetChild(1).GetComponent<MeshRenderer>().material.color = new Color(1, 0, 0, 1); //불 화살에 해당하는 색상으로 변경함
					transform.GetChild(2).GetComponent<MeshRenderer>().material.color = new Color(0, 0, 1, 1); //물 화살에 해당하는 색상으로 변경함
					transform.GetChild(3).GetComponent<MeshRenderer>().material.color = new Color(0, 0, 1, 0.25f); //이펙트의 색상을 증기 화살에 해당하는 색상으로 변경함
				}
				//화살의 속성이 전기폭풍 화살로 변경되었다면
				else if (itemType == TypeOfItem.lightingStormArrow)
				{
					transform.GetChild(1).GetComponent<MeshRenderer>().material.color = new Color(0, 0, 1, 1); //물 화살에 해당하는 색상으로 변경함
					transform.GetChild(2).GetComponent<MeshRenderer>().material.color = new Color(0, 1, 0, 1); //전기 화살에 해당하는 색상으로 변경함
					transform.GetChild(3).GetComponent<MeshRenderer>().material.color = new Color(0, 1, 0, 0.25f); //이펙트의 색상을 전기폭풍 화살에 해당하는 색상으로 변경함
				}
			}
		}
	}
	public float damage; //화살 데미지
	public float burningTime; //불 화살 효과 지속시간
	public float slowTime; //물 화살 효과 지속시간
	public float stunTime; //전기 화살 효과 지속시간
	public float repulsiveForce; //증기 화살 반발력
	public float effectRange; //조합화살 효과 범위

	//public void ActivateArrowEffect(Enemy enemy)
	//{
	//	//화살의 속성이 일반 화살 또는 속성 화살이라면
	//	if (itemType == TypeOfItem.normalArrow || itemType == TypeOfItem.fireArrow || itemType == TypeOfItem.waterArrow || itemType == TypeOfItem.lightingArrow)
	//	{
	//		//화살의 속성이 일반 화살이라면
	//		if (itemType == TypeOfItem.normalArrow)
	//		{
	//		}
	//		//화살의 속성이 불 화살이라면
	//		else if (itemType == TypeOfItem.fireArrow)
	//		{
	//		}
	//		//화살의 속성이 물 화살이라면
	//		else if (itemType == TypeOfItem.waterArrow)
	//		{
	//		}
	//		//화살의 속성이 전기 화살이라면
	//		else if (itemType == TypeOfItem.lightingArrow)
	//		{
	//		}
	//	}
	//	//화살의 속성이 조합 화살이라면
	//	else
	//	{
	//		//화살의 속성이 폭발 화살이라면
	//		if (itemType == TypeOfItem.explosionArrow)
	//		{
	//		}
	//		//화살의 속성이 증기 화살이라면
	//		else if (itemType == TypeOfItem.SteamArrow)
	//		{
	//		}
	//		//화살의 속성이 전기폭풍 화살이라면
	//		else if (itemType == TypeOfItem.lightingStormArrow)
	//		{
	//		}
	//	}
	//}

	protected override void OnDisable()
	{
		base.OnDisable();

		ItemType = TypeOfItem.normalArrow; //화살의 속성을 일반 화살로 변경
		transform.GetChild(0).gameObject.SetActive(true); //일반 화살, 속성 화살에 쓰이는 모델링을 활성화함
		transform.GetChild(1).gameObject.SetActive(false); //조합 화살에 쓰이는 모델링을 비활성화함
		transform.GetChild(2).gameObject.SetActive(false); //조합 화살에 쓰이는 모델링을 비활성화함
		transform.GetChild(3).gameObject.SetActive(false); //조합 화살의 스킬 이펙트를 비활성화함
		transform.GetChild(0).GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1); //기본 화살에 해당하는 색상으로 변경함
	}

	protected override void OnTriggerEnter(Collider other)
	{
		base.OnTriggerEnter(other);

		//화살이 땅에 충돌한 상황이라면
		if(IsGrounded)
		{
			RB.velocity = Vector3.zero; //화살의 속도를 0으로 만듬
			//스킬이 발동되지 않은 상태라면
			if(!transform.GetChild(3).gameObject.activeSelf)
			{
				transform.GetChild(3).gameObject.SetActive(true); //스킬 이펙트를 활성화함
				transform.GetChild(3).localScale = new Vector3(effectRange * 2, effectRange * 2, effectRange * 2); //스킬 이펙트의 크기를 조정함
			}

			Destroy(gameObject, 0.1f);
		}
	}

	protected override void OnCollisionEnter(Collision collision)
	{
		base.OnCollisionEnter(collision);

		//화살이 땅에 충돌한 상황이라면
		if (IsGrounded)
		{
			RB.velocity = Vector3.zero; //화살의 속도를 0으로 만듬
			//스킬이 발동되지 않은 상태라면
			if (!transform.GetChild(3).gameObject.activeSelf)
			{
				transform.GetChild(3).gameObject.SetActive(true); //스킬 이펙트를 활성화함
				transform.GetChild(3).localScale = new Vector3(effectRange * 2, effectRange * 2, effectRange * 2); //스킬 이펙트의 크기를 조정함
			}

			Destroy(gameObject, 0.1f);
		}
	}
}
