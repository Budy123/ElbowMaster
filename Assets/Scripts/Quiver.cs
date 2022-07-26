using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quiver : MonoBehaviour
{
	private XRControllerManager controller;
	public GameObject arrowSelectionUI;
	private WeakPointType arrowElement = WeakPointType.normal;
	public GameObject arrowPrefab;
	private GameObject arrow;

	void Update()
	{
		//히트박스에 컨트롤러가 닿아있다면
		if (controller != null)
		{
			if (arrow != null && (arrow.GetComponent<Arrow>().isShooting == true || arrow.GetComponent<GrabableObject>().isHolding == true))
			{
				//화살 종류 표시해주는 UI
				arrowSelectionUI.SetActive(false);
			}
			else
			{
				arrowSelectionUI.SetActive(true);
			}
			arrowSelectionUI.transform.localRotation = Quaternion.LookRotation(arrowSelectionUI.transform.localPosition - Vector3.zero);

			//화살 종류 선택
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
					arrowSelectionUI.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.75f);
					arrowSelectionUI.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1, 0.25f, 0.25f, 0.25f);
					arrowSelectionUI.transform.GetChild(2).GetComponent<SpriteRenderer>().color = new Color(0.25f, 0.5f, 1, 0.25f);
					arrowSelectionUI.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.25f, 0.25f);
					arrowSelectionUI.transform.GetChild(4).GetChild(0).GetComponent<TMPro.TextMeshPro>().text = "normal";
					arrowElement = WeakPointType.normal;
				}
				//조이스틱이 오른쪽으로 향해있다면
				else if (range < 2)
				{
					arrowSelectionUI.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.25f);
					arrowSelectionUI.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1, 0.25f, 0.25f, 0.75f);
					arrowSelectionUI.transform.GetChild(2).GetComponent<SpriteRenderer>().color = new Color(0.25f, 0.5f, 1, 0.25f);
					arrowSelectionUI.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.25f, 0.25f);
					arrowSelectionUI.transform.GetChild(4).GetChild(0).GetComponent<TMPro.TextMeshPro>().text = "fire";
					arrowElement = WeakPointType.fire;
				}
				//조이스틱이 아래쪽으로 향해있다면
				else if (range < 3)
				{
					arrowSelectionUI.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.25f);
					arrowSelectionUI.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1, 0.25f, 0.25f, 0.25f);
					arrowSelectionUI.transform.GetChild(2).GetComponent<SpriteRenderer>().color = new Color(0.25f, 0.5f, 1, 0.75f);
					arrowSelectionUI.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.25f, 0.25f);
					arrowSelectionUI.transform.GetChild(4).GetChild(0).GetComponent<TMPro.TextMeshPro>().text = "water";
					arrowElement = WeakPointType.water;
				}
				//조이스틱이 왼쪽으로 향해있다면
				else if (range < 4)
				{
					arrowSelectionUI.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.25f);
					arrowSelectionUI.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color(1, 0.25f, 0.25f, 0.25f);
					arrowSelectionUI.transform.GetChild(2).GetComponent<SpriteRenderer>().color = new Color(0.25f, 0.5f, 1, 0.25f);
					arrowSelectionUI.transform.GetChild(3).GetComponent<SpriteRenderer>().color = new Color(0.5f, 1, 0.25f, 0.75f);
					arrowSelectionUI.transform.GetChild(4).GetChild(0).GetComponent<TMPro.TextMeshPro>().text = "thunder";
					arrowElement = WeakPointType.thunder;
				}
			}

			//화살 꺼내기
			//화살통에 닿아있는 컨트롤러의 그립버튼이 눌렸다면
			if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
			{
				//화살통에 화살이 접촉되어있지 않고, 손에 아무것도 닿아있지 않은 상황이라면
				if (arrow == null && controller.GetComponent<TouchObject>().touchObject == null)
				{
					arrow = Instantiate(arrowPrefab); //화살을 새로 생성함
					arrow.transform.position = controller.controllerObject.transform.GetChild(0).transform.position;
					arrow.transform.rotation = controller.controllerObject.transform.GetChild(0).transform.rotation;
					arrow.GetComponent<Arrow>().ElementType = arrowElement; //화살의 속성을 설정함
					arrow.GetComponent<Arrow>().isChanged = true;
				}
			}
			//화살 꺼내기 취소
			//화살통에 닿아있는 컨트롤러의 그립버튼이 떼어졌다면
			else if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == false)
			{
				//화살통에 화살이 닿아있고 발사된 상태가 아니라면
				if (arrow != null && arrow.GetComponent<Arrow>().isShooting == false && arrow.GetComponent<GrabableObject>().isHolding == false)
				{
					Destroy(arrow);
					arrow = null;
				}
			}
		}
		//히트박스에 컨트롤러가 없다면
		else if (controller == null)
		{
			arrowSelectionUI.SetActive(false);
			arrow = null;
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

		//충돌한 오브젝트가 Arrow라면
		if (other.CompareTag("Arrow") == true)
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null) { temp = temp.parent; }

			if (arrow == null)
			{
				arrow = temp.gameObject;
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

		//벗어난 오브젝트가 Arrow라면
		if (other.CompareTag("Arrow") == true)
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null) { temp = temp.parent; }

			if (arrow != null)
			{
				if (temp.gameObject == arrow.gameObject)
				{
					arrow = null;
				}
			}
		}
	}
}
