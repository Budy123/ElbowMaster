using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bag : MonoBehaviour
{
	private XRControllerManager controller;
	public GameObject itemSelectionUI;
	private int itemNumber = 0;
	public GameObject[] itemPrefab;
	private GameObject item;

	void Start()
	{
	}

	void Update()
	{
		//히트박스에 컨트롤러가 닿아있다면
		if (controller != null)
		{
			//화살 종류 표시해주는 UI
			itemSelectionUI.SetActive(true);

			//화살 종류 선택
			int segment = 4; //선택지 갯수
			Vector2 joyStickVector = controller.XR2DAxies[UnityEngine.XR.CommonUsages.primary2DAxis].value;
			//스틱을 조작중이라면
			if (joyStickVector != Vector2.zero)
			{
				float range = (Mathf.Atan2(joyStickVector.x, joyStickVector.y) / Mathf.PI) / 2; //[-pi, pi]를 [-0.5, 0.5]범위로 변환
				range = range < 0 ? 1 + range : range; //[-0.5, 0.5]를 [0, 1]범위로 변환 //if(range < 0) { range = 1 - range; }
				range = range * segment; //[0, 1]를 [0, segment]범위로 변환
				range = range + 0.5f; //0도 기준점을 반시계방향으로 일정 각도만큼 회전
				range = range >= segment ? range - segment : range; //range가 segment 값을 초과하면 보정해줌 //if (range >= segment) { range = range - segment; }

				//조이스틱이 앞쪽으로 향해있다면
				if (range < 1)
				{
					itemSelectionUI.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>().text = "posion";
					itemNumber = 0;
				}
				//조이스틱이 오른쪽으로 향해있다면
				else if (range < 2)
				{
					itemSelectionUI.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>().text = "holy";
					itemNumber = 1;
				}
				//조이스틱이 아래쪽으로 향해있다면
				else if (range < 3)
				{
					itemSelectionUI.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>().text = "decoy";
					itemNumber = 2;
				}
				//조이스틱이 왼쪽으로 향해있다면
				else if (range < 4)
				{
					itemSelectionUI.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>().text = "dagger";
					itemNumber = 3;
				}
			}

			//아이템 꺼내기
			if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
			{
				if (item == null)
				{
					try
					{
						item = Instantiate(itemPrefab[itemNumber]);
						item.transform.position = controller.controllerObject.transform.GetChild(0).transform.position;
						item.transform.rotation = controller.controllerObject.transform.GetChild(0).transform.rotation;
					}
					catch { }
				}
			}
			//아이템 꺼내기 취소
			else if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == false)
			{
				if (item != null)
				{
					Destroy(item);
					item = null;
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
		if (other.CompareTag("GameController") == true)
		{
			if (controller == null)
			{
				controller = other.GetComponent<XRControllerManager>();
			}
		}

		//충돌한 오브젝트가 Item라면
		if (other.CompareTag("Item") == true)
		{
			if (item == null)
			{
				item = other.gameObject;
			}
		}
	}
	private void OnTriggerExit(Collider other)
	{
		//벗어난 오브젝트가 Controller라면
		if (other.CompareTag("GameController") == true)
		{
			if (controller != null)
			{
				if (other.gameObject == controller.gameObject)
				{
					controller = null;
				}
			}
		}

		//벗어난 오브젝트가 Item라면
		if (other.CompareTag("Item") == true)
		{
			if (item != null)
			{
				if (other.gameObject == item.gameObject)
				{
					item = null;
				}
			}
		}
	}
}
