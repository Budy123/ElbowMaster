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

	// Start is called before the first frame update
	void Start()
	{
		
	}

	// Update is called once per frame
	void Update()
	{
		
	}
}
