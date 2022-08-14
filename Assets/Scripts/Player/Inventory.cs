using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
#if UNITY_EDITOR
	[UnityEditor.CustomEditor(typeof(Inventory))] private class InventoryInspector : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			UnityEditor.EditorGUILayout.HelpBox("이 스크립트는 플레이어 오브젝트에 배치하는 스크립트 입니다.", UnityEditor.MessageType.None);
			base.OnInspectorGUI();
		}
	}
#endif
	public class CustomCount
	{
		private int maxCount;
		private int count;
		public int Count
		{
			get { return count; }
			set 
			{
				if(maxCount < value)
				{
					count = maxCount;
				}
				else if(0 > value)
				{
					count = 0;
				}
				else
				{
					count = value;
				}
			}
		}

		public CustomCount(int max = 0, int setCount = 0)
		{
			maxCount = max;
			count = setCount;
		}

		public bool isMax()
		{
			return (count >= maxCount);
		}
	}
	private Dictionary<string, CustomCount> item;
	public Dictionary<string, CustomCount> Item 
	{ 
		get { return item; }
		set { item = value; }
	}

	[System.Serializable] public struct Items
	{
		public string itemName;
		public int maxCount;
	}
	[Header("아이템 종류 (N)")][SerializeField] private Items[] items;

	[SerializeField] private TMPro.TextMeshPro[] displayItemCount;

	// Start is called before the first frame update
	void Awake()
	{
		Item = new Dictionary<string, CustomCount>();

		Item.Add(items[0].itemName, new CustomCount(items[0].maxCount, 1));
		for (int i = 1; i < items.Length; i = i + 1)
		{
			Item.Add(items[i].itemName, new CustomCount(items[i].maxCount, 0));
		}
	}
	private void Update()
	{
		for(int i = 0; i < displayItemCount.Length; i = i + 1)
		{
			if(items[i].itemName == "normalArrow") { displayItemCount[i].text = "∞"; }
			else { displayItemCount[i].text = Item[items[i].itemName].Count + ""; }
		}
	}

}
