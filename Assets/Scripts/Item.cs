using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemType { HP_Potion, holy_Water, decoy, dagger }

public class Item : MonoBehaviour
{
	[HideInInspector]
	public ItemType itemType;
	[HideInInspector]
	public int restoreHealthPoint = 10;
	[HideInInspector]
	public float invincibleTime = 5.0f;
	[HideInInspector]
	public float aggroTime = 5.0f;
	[HideInInspector]
	public float aggroRange = 5.0f;
	[HideInInspector]
	public int damage = 10;

	[UnityEditor.CustomEditor(typeof(Item))]
	private class ItemInspector : UnityEditor.Editor
	{
		private Item item;

		public void OnEnable()
		{
			item = (Item)target;
		}

		public override void OnInspectorGUI() 
		{
			base.OnInspectorGUI();

			item.itemType = (ItemType)UnityEditor.EditorGUILayout.EnumPopup("Item Type", item.itemType);

			if (item.itemType == ItemType.HP_Potion)
			{
				item.restoreHealthPoint = UnityEditor.EditorGUILayout.IntField("restore Health Point", item.restoreHealthPoint);
			}
			else if (item.itemType == ItemType.holy_Water)
			{
				item.invincibleTime = UnityEditor.EditorGUILayout.FloatField("invincible Time", item.invincibleTime);
			}
			else if (item.itemType == ItemType.decoy)
			{
				item.aggroTime = UnityEditor.EditorGUILayout.FloatField("aggro Time", item.aggroTime);
				item.aggroRange = UnityEditor.EditorGUILayout.FloatField("aggro Range", item.aggroRange);
			}
			else if (item.itemType == ItemType.dagger)
			{
				item.damage = UnityEditor.EditorGUILayout.IntField("damage", item.damage);
			}
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		//현재 아이템이 미끼이고
		if (itemType == ItemType.decoy)
		{
			//던져진 상태이고
			if (GetComponent<GrabableObject>().isThrowing == true)
			{
				//효과가 발동하지 않은 상태이고
				if (transform.GetChild(1).gameObject.activeSelf == false)
				{
					//화살과 충돌한 물체가 컨트롤러가 아니라면 or 활이 아니라면
					if (collision.gameObject.CompareTag("GameController") == false && collision.gameObject.CompareTag("Bow") == false)
					{
						Rigidbody rb = GetComponent<Rigidbody>();
						rb.velocity = Vector3.zero; //화살의 속도를 0으로 만듬
						rb.useGravity = false; //중력을 적용하지 않음
						rb.isKinematic = true; //물리적인 충돌을 일으키지 않도록 함

						transform.GetChild(1).gameObject.SetActive(true); //몬스터를 유인하는 히트박스를 활성화함
						transform.GetChild(1).localScale = new Vector3(aggroRange, aggroRange, aggroRange); //히트박스의 크기를 설정함
						Destroy(gameObject, aggroTime); //일정 시간 후 효과가 끝남
					}
				}
			}
		}
	}
}
