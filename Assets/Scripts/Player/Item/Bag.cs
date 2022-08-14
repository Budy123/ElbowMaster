using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bag : MonoBehaviour
{
	[System.Serializable]
	public class ItemData
	{
		public string name;
		public SpriteRenderer slectionUISlot;
		public Color slotColor;
		public GameObject prefab;
	}
	private XRControllerManager controller;
	private TouchObject controllerTouch;
	public GameObject itemSelectionUI;
	[SerializeField] private TMPro.TextMeshPro nameText;
	[SerializeField] ItemData[] items;
	private int itemNumber = -1; public int ItemNumber
	{ 
		get { return itemNumber; }
		set 
		{ 
			itemNumber = value;

			if(itemNumber != -1)
			{
				SoundManager.Instance.Play(UI_InventorySelect);
			}
		} 
	}
	private GameObject item;
	private GrabableObject itemGO;

	private ObjectPool[] itemObjPools = new ObjectPool[segment];
	[SerializeField]
	private Inventory inventory;

	[SerializeField] private SoundManager.SoundData UI_InventorySelect;
	[SerializeField] private SoundManager.SoundData itemPotionPullout;
	[SerializeField] private SoundManager.SoundData itemDaggerPullout;

	[SerializeField] private GameObject shop;

	const int segment = 4; //선택지 갯수

	private void Start()
	{
		for (int i = 0; i < items.Length; i++)
		{
			string key = ObjectPoolManager.Instance.AddObjectPool(items[i].name, items[i].prefab);
			itemObjPools[i] = ObjectPoolManager.Instance.GetObjectPool(key);
		}
	}

	private void ColorChange(float targetAlpha, float defaultAlpha = 0f, int target = -1)
	{
		for(int i = 0; i < items.Length; i++)
		{
			if (target.Equals(i) || target.Equals(-1))
			{
				items[i].slotColor.a = targetAlpha;
			}
			else
			{
				items[i].slotColor.a = defaultAlpha;
			}

			items[i].slectionUISlot.color = items[i].slotColor;
		}
	}

	void Update()
	{
		if (item != null && item.gameObject.activeSelf == false)
		{
			item = null;
		}

		//히트박스에 컨트롤러가 닿아있다면
		if (controller != null)
		{
			if (controllerTouch.touchBow == null)
			{
				//아이템 종류 표시해주는 UI
				itemSelectionUI.SetActive(true);
			}
			itemSelectionUI.transform.localRotation = Quaternion.LookRotation(itemSelectionUI.transform.localPosition - Vector3.zero);

			
			Vector2 joyStickVector = controller.XR2DAxies[UnityEngine.XR.CommonUsages.primary2DAxis].value;
			//스틱을 조작중이라면
			if (joyStickVector != Vector2.zero && joyStickVector.magnitude > 0.5f)
			{
				float range = (Mathf.Atan2(joyStickVector.x, joyStickVector.y) / Mathf.PI) / 2; //[-pi, pi]를 [-0.5, 0.5]범위로 변환
				range = range < 0 ? 1 + range : range; //[-0.5, 0.5]를 [0, 1]범위로 변환 //if(range < 0) { range = 1 - range; }
				range = range * segment; //[0, 1]를 [0, segment]범위로 변환
				range = range + 0.5f; //0도 기준점을 반시계방향으로 일정 각도만큼 회전
				range = range >= segment ? range - segment : range; //range가 segment 값을 초과하면 보정해줌 //if (range >= segment) { range = range - segment; }

				int rangeCase = (int)range;

				nameText.text = items[rangeCase].name;
				ColorChange(0.75f, 0.25f, rangeCase);
				if (ItemNumber != rangeCase) { ItemNumber = rangeCase; }
			}

			//아이템 꺼내기
			//가방에 닿아있는 컨트롤러의 그립버튼이 눌렸다면
			if (controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive)
			{
				//가방에 아이템이 접촉되어있지 않고, 손에 들고있는 오브젝트가 없다면
				if (item == null && controllerTouch.touchObject == null)
				{
					//목록에 있는 아이템이 선택되었다면
					if(ItemNumber >= 0)
					{
						string itemName;
						//뽑으려고 하는 아이템이 회복포션이라면
						if (ItemNumber == 0) { itemName = "HP_Potion"; }
						//뽑으려고 하는 아이템이 성수라면
						else if (ItemNumber == 1) { itemName = "HolyWater"; }
						//뽑으려고 하는 아이템이 미끼라면
						else if (ItemNumber == 2) { itemName = "Decoy"; }
						//뽑으려고 하는 아이템이 단검이라면
						else { itemName = "Dagger"; }

						//뽑으려고 하는 아이템이 인벤토리에 1개 이상 남아있다면
						if (inventory.Item[itemName].Count > 0)
						{
							
							if (ItemNumber == 0 || ItemNumber == 1 || ItemNumber == 2) { SoundManager.Instance.Play(itemPotionPullout); }
							else { SoundManager.Instance.Play(itemDaggerPullout); }

							item = itemObjPools[ItemNumber].ActiveObject();
							itemGO = item.GetComponent<GrabableObject>();
							Item itemScript = item.GetComponent<Item>();
							itemScript.inventory = inventory;
							itemScript.pool = itemObjPools[ItemNumber];
							itemScript.controllerTouch = controllerTouch;
							item.transform.position = controller.controllerObject.transform.GetChild(0).transform.position;
							item.transform.rotation = controller.controllerObject.transform.GetChild(0).transform.rotation;
							itemScript.shop = shop;

							ColorChange(0.75f);
							nameText.text = "Item";
							ItemNumber = -1;

							inventory.Item[itemName].Count -= 1;
						}
					}
				}
			}
		}
		//히트박스에 컨트롤러가 없다면
		else if (controller == null)
		{
			itemSelectionUI.SetActive(false);
			item = null;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		//충돌한 오브젝트가 Controller라면
		if (other.CompareTag("GameController"))
		{
			if (controller == null)
			{
				controller = other.GetComponent<XRControllerManager>();
				controllerTouch = controller.GetComponent<TouchObject>();
			}
		}

		//충돌한 오브젝트가 Item라면
		if (other.CompareTag("Item"))
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }

			if (item == null)
			{
				item = temp.gameObject;
				itemGO = item.GetComponent<GrabableObject>();
			}
		}
	}
	private void OnTriggerExit(Collider other)
	{
		//벗어난 오브젝트가 Controller라면
		if (other.CompareTag("GameController"))
		{
			if (controller != null)
			{
				if (other.gameObject.Equals(controller.gameObject))
				{
					controller = null;
					controllerTouch = null;
				}
			}
		}

		//벗어난 오브젝트가 Item라면
		if (other.CompareTag("Item"))
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }

			if (item != null)
			{
				if (temp.gameObject.Equals(item.gameObject))
				{
					item = null;
					itemGO = null;
				}
			}
		}
	}
}
