using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType { HP_Potion, holy_Water, decoy, dagger }

public class Item : ItemObject
{
#if UNITY_EDITOR
	[UnityEditor.CustomEditor(typeof(Item))] private class ItemInspector : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			UnityEditor.EditorGUILayout.HelpBox("이 스크립트는 아이템 오브젝트에 배치하는 스크립트 입니다.", UnityEditor.MessageType.None);
			base.OnInspectorGUI();
		}
	}
#endif

	public ItemType itemType;
	public int damage; //칼 데미지
	public int restoreHealthPoint; //회복 물약 화복량
	public float invincibleTime; //성수 무적 효과 지속시간
	public float aggroRange; //미끼 유인 범위
	public float aggroTime; //미끼 유인 효과 지속시간

	[HideInInspector] public ObjectPool pool;

	[HideInInspector] public TouchObject controllerTouch;

	public void RemoveItem(GameObject obj, float time = 0f)
	{
		pool.DeactiveObject(obj, time);
		StartCoroutine(RemoveItem(time));
	}

	IEnumerator RemoveItem(float time)
	{
		yield return new WaitForSeconds(time * 0.99f);
		controllerTouch.GetComponent<TouchObject>().touchObject = null;
	}

	protected override void OnDisable()
	{
		base.OnDisable();

		//현재 아이템이 미끼라면
		if (itemType == ItemType.decoy)
		{
			transform.GetChild(0).gameObject.SetActive(true); //미끼 아이템의 모델링을 활성화함
			transform.GetChild(1).gameObject.SetActive(false); //스킬 이펙트를 비활성화함
		}
	}

	protected override void OnTriggerEnter(Collider other)
	{
		base.OnTriggerEnter(other);

		//아이템이 땅에 충돌한 상황이라면
		if (IsGrounded)
		{
			//현재 아이템이 미끼라면
			if (itemType == ItemType.decoy)
			{
				transform.GetChild(0).gameObject.SetActive(false); //미끼 아이템의 모델링을 비활성화함
				transform.GetChild(1).gameObject.SetActive(true); //스킬 이펙트를 활성화함
				transform.GetChild(1).localScale = new Vector3(aggroRange * 2, aggroRange * 2, aggroRange * 2);

				RemoveItem(gameObject, aggroTime); //[aggroTime]초 후 삭제
			}
			else if (itemType == ItemType.dagger)
			{
				if (other.CompareTag("Enemy") || other.CompareTag("EnemyAttack"))
				{
					RemoveItem(gameObject, 1.0f); //1초 후 삭제
				}
				else
				{
					RemoveItem(gameObject); //충돌하자 마자 삭제
				}
			}
			else
			{
				RemoveItem(gameObject); //충돌하자 마자 삭제
			}
		}
	}

	protected override void OnCollisionEnter(Collision collision)
	{
		base.OnCollisionEnter(collision);

		//아이템이 땅에 충돌한 상황이라면
		if (IsGrounded)
		{
			//현재 아이템이 미끼라면
			if (itemType == ItemType.decoy)
			{
				transform.GetChild(0).gameObject.SetActive(false); //미끼 아이템의 모델링을 비활성화함
				transform.GetChild(1).gameObject.SetActive(true); //스킬 이펙트를 활성화함
				transform.GetChild(1).localScale = new Vector3(aggroRange * 2, aggroRange * 2, aggroRange * 2);

				RemoveItem(gameObject, aggroTime); //[aggroTime]초 후 삭제
			}
			else if (itemType == ItemType.dagger)
			{
				if(collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("EnemyAttack"))
				{
					RemoveItem(gameObject, 1.0f); //1초 후 삭제
				}
				else
				{
					RemoveItem(gameObject); //충돌하자 마자 삭제
				}
			}
			else
			{
				RemoveItem(gameObject); //충돌하자 마자 삭제
			}
		}
	}
}
