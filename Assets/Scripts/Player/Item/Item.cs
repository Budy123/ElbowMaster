using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType { HP_Potion, holy_Water, decoy, dagger }

public class Item : ItemObject
{
#if UNITY_EDITOR
	[UnityEditor.CustomEditor(typeof(Item))]
	private class ItemInspector : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			UnityEditor.EditorGUILayout.HelpBox("이 스크립트는 아이템 오브젝트에 배치하는 스크립트 입니다.", UnityEditor.MessageType.None);
			base.OnInspectorGUI();
		}
	}
#endif

	public override bool IsThrowing
	{
		get { return base.IsThrowing; }
		set 
		{
			base.IsThrowing = value;
			if(value)
			{
				if(itemType.Equals(ItemType.dagger))
				{
					SoundManager.Instance.Play(itemDaggerThrow);
				}
				else
				{
					SoundManager.Instance.Play(itemPotionFlight);
				}
			}
		}
	}

	public ItemType itemType;
	public int damage; //칼 데미지
	public int restoreHealthPoint; //회복 물약 화복량
	public float invincibleTime; //성수 무적 효과 지속시간
	public float aggroRange; //미끼 유인 범위
	public float aggroTime; //미끼 유인 효과 지속시간

	[HideInInspector] public ObjectPool pool;
	[HideInInspector] public TouchObject controllerTouch;

	[SerializeField] private SoundManager.SoundData itemPotionFlight;
	[SerializeField] private SoundManager.SoundData itemPotionBreak;
	[SerializeField] private SoundManager.SoundData itemDaggerThrow;
	[SerializeField] private SoundManager.SoundData itemDaggerSwing;
	[SerializeField] private SoundManager.SoundData itemDaggerBreak;

	public void RemoveItem(GameObject obj, float time = 0f)
	{
		if (obj.activeSelf)
		{
			pool.DeactiveObject(obj, time);
			StartCoroutine(RemoveItem(time));
		}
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

		//if (other.CompareTag("Enemy") || other.CompareTag("EnemyAttack"))
		//{
		//	if (itemType.Equals(ItemType.dagger)) { SoundManager.Instance.Play(itemDaggerSwing); }
		//}

		//아이템이 땅에 충돌한 상황이라면
		if (IsGrounded)
		{
			if (itemType.Equals(ItemType.dagger))
			{
				SoundManager.Instance.Play(itemDaggerBreak);
			}
			else
			{
				SoundManager.Instance.Play(itemPotionBreak);
			}

			string itemName = "";
			switch (itemType)
			{
				case ItemType.decoy:
					//현재 아이템이 미끼라면
					if (itemType == ItemType.decoy)
					{
						transform.GetChild(0).gameObject.SetActive(false); //미끼 아이템의 모델링을 비활성화함
						transform.GetChild(1).gameObject.SetActive(true); //스킬 이펙트를 활성화함
						transform.GetChild(1).localScale = new Vector3(aggroRange * 2, aggroRange * 2, aggroRange * 2);

						RemoveItem(gameObject, aggroTime); //[aggroTime]초 후 삭제
					}
					else
					{
						RemoveItem(gameObject); //충돌하자 마자 삭제
					}
					break;
				case ItemType.HP_Potion:
					itemName = "HP_Potion";
					inventory.Item[itemName].Count += 1;
					break;
				case ItemType.holy_Water:
					itemName = "HolyWater";
					inventory.Item[itemName].Count += 1;
					break;
			}
		}
	}

	protected override void OnCollisionEnter(Collision collision)
	{
		base.OnCollisionEnter(collision);

		//if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("EnemyAttack"))
		//{
		//	if (itemType.Equals(ItemType.dagger)) { SoundManager.Instance.Play(itemDaggerSwing); }
		//}

		//아이템이 땅에 충돌한 상황이라면
		if (IsGrounded)
		{
			if (itemType.Equals(ItemType.dagger))
			{
				SoundManager.Instance.Play(itemDaggerBreak);
			}
			else
			{
				SoundManager.Instance.Play(itemPotionBreak);
			}

			//현재 아이템이 미끼라면
			if (itemType.Equals(ItemType.decoy))
			{
				transform.GetChild(0).gameObject.SetActive(false); //미끼 아이템의 모델링을 비활성화함
				transform.GetChild(1).gameObject.SetActive(true); //스킬 이펙트를 활성화함
				transform.GetChild(1).localScale = new Vector3(aggroRange * 2, aggroRange * 2, aggroRange * 2);

				RemoveItem(gameObject, aggroTime); //[aggroTime]초 후 삭제
			}
			else
			{
				RemoveItem(gameObject); //충돌하자 마자 삭제
			}
		}
	}
}
