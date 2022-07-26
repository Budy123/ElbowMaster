using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bag : MonoBehaviour
{
	private XRControllerManager controller;
	public GameObject itemSelectionUI;
	private int itemNumber = -1;
	public GameObject[] itemPrefab;
	private GameObject item;

	void Update()
	{
		//히트박스에 컨트롤러가 닿아있다면
		if (controller != null)
		{
			if (item != null && (item.GetComponent<GrabableObject>().isThrowing == true || item.GetComponent<GrabableObject>().isHolding == true))
			{
				//아이템 종류 표시해주는 UI
				itemSelectionUI.SetActive(true);
			}
			else
			{
				itemSelectionUI.SetActive(true);
			}
			itemSelectionUI.transform.localRotation = Quaternion.LookRotation(itemSelectionUI.transform.localPosition - Vector3.zero);

			//아이템 종류 선택
			int segment = 4; //선택지 갯수
			Vector2 joyStickVector = controller.XR2DAxies[UnityEngine.XR.CommonUsages.primary2DAxis].value;
			//스틱을 조작중이라면
			if (joyStickVector != Vector2.zero && joyStickVector.magnitude > 0.5f)
			{
				float range = (Mathf.Atan2(joyStickVector.x, joyStickVector.y) / Mathf.PI) / 2; //[-pi, pi]를 [-0.5, 0.5]범위로 변환
				range = range < 0 ? 1 + range : range; //[-0.5, 0.5]를 [0, 1]범위로 변환 //if(range < 0) { range = 1 - range; }
				range = range * segment; //[0, 1]를 [0, segment]범위로 변환
				range = range + 0.5f; //0도 기준점을 반시계방향으로 일정 각도만큼 회전
				range = range >= segment ? range - segment : range; //range가 segment 값을 초과하면 보정해줌 //if (range >= segment) { range = range - segment; }

				//조이스틱이 앞쪽으로 향해있다면
				if (range < 1)
				{
					itemSelectionUI.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 0.25f, 0.25f, 0.75f);
					itemSelectionUI.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.25f);
					itemSelectionUI.transform.GetChild(2).GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.25f, 0.25f);
					itemSelectionUI.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(0.75f, 0.75f, 0.75f, 0.25f);
					itemSelectionUI.transform.GetChild(4).GetChild(0).GetComponent<TMPro.TextMeshPro>().text = "potion";
					itemNumber = 0;
				}
				//조이스틱이 오른쪽으로 향해있다면
				else if (range < 2)
				{
					itemSelectionUI.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 0.25f, 0.25f, 0.25f);
					itemSelectionUI.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.75f);
					itemSelectionUI.transform.GetChild(2).GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.25f, 0.25f);
					itemSelectionUI.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(0.75f, 0.75f, 0.75f, 0.25f);
					itemSelectionUI.transform.GetChild(4).GetChild(0).GetComponent<TMPro.TextMeshPro>().text = "holy";
					itemNumber = 1;
				}
				//조이스틱이 아래쪽으로 향해있다면
				else if (range < 3)
				{
					itemSelectionUI.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 0.25f, 0.25f, 0.25f);
					itemSelectionUI.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.25f);
					itemSelectionUI.transform.GetChild(2).GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.25f, 0.75f);
					itemSelectionUI.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(0.75f, 0.75f, 0.75f, 0.25f);
					itemSelectionUI.transform.GetChild(4).GetChild(0).GetComponent<TMPro.TextMeshPro>().text = "decoy";
					itemNumber = 2;
				}
				//조이스틱이 왼쪽으로 향해있다면
				else if (range < 4)
				{
					itemSelectionUI.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 0.25f, 0.25f, 0.25f);
					itemSelectionUI.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.25f);
					itemSelectionUI.transform.GetChild(2).GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.25f, 0.25f);
					itemSelectionUI.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(0.75f, 0.75f, 0.75f, 0.75f);
					itemSelectionUI.transform.GetChild(4).GetChild(0).GetComponent<TMPro.TextMeshPro>().text = "dagger";
					itemNumber = 3;
				}
			}

			//아이템 꺼내기
			if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
			{
				if (item == null && controller.GetComponent<TouchObject>().touchObject == null)
				{
					if(itemNumber >= 0)
					{
						item = Instantiate(itemPrefab[itemNumber]);
						item.transform.position = controller.controllerObject.transform.GetChild(0).transform.position;
						item.transform.rotation = controller.controllerObject.transform.GetChild(0).transform.rotation;

						itemSelectionUI.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 0.25f, 0.25f, 0.75f);
						itemSelectionUI.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.75f);
						itemSelectionUI.transform.GetChild(2).GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.25f, 0.75f);
						itemSelectionUI.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(0.75f, 0.75f, 0.75f, 0.75f);
						itemSelectionUI.transform.GetChild(4).GetChild(0).GetComponent<TMPro.TextMeshPro>().text = "Item";
						itemNumber = -1;
					}
				}
			}
			//아이템 꺼내기 취소
			else if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == false)
			{
				if (item != null && item.GetComponent<GrabableObject>().isThrowing == false && item.GetComponent<GrabableObject>().isHolding == false)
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
			Transform temp = other.transform.parent;
			while (temp.parent != null) { temp = temp.parent; }

			if (item == null)
			{
				item = temp.gameObject;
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
			Transform temp = other.transform.parent;
			while (temp.parent != null) { temp = temp.parent; }

			if (item != null)
			{
				if (temp.gameObject == item.gameObject)
				{
					item = null;
				}
			}
		}
	}
}
