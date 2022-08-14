using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quiver : MonoBehaviour
{
	[System.Serializable]
	public class ArrowData : Bag.ItemData
    {
		public WeakPointType type;
    }

	private XRControllerManager controller;
	private TouchObject controllerTouch;
	public GameObject arrowSelectionUI;
	private WeakPointType arrowElement = WeakPointType.normal; public WeakPointType ArrowElement
	{
		get { return arrowElement; }
		set 
		{
			arrowElement = value;

			SoundManager.Instance.Play(UI_InventorySelect);
		}
	}
	public GameObject arrowPrefab;
	private GameObject arrow;
	private Arrow arrowScript;
	private GrabableObject arrowGO;
	[SerializeField] private TMPro.TextMeshPro nameText;
	[SerializeField] private ArrowData[] arrows;
	[SerializeField]
	private StringGrab LSG;
	[SerializeField]
	private StringGrab RSG;

	[SerializeField]
	private Inventory inventory;

	// sound
	private const int elementArrowCount = 3;
	[SerializeField] private Arrow.ArrowSound[] arrowPullout = new Arrow.ArrowSound[elementArrowCount];
	private Dictionary<WeakPointType, SoundManager.SoundData> arrowPulloutSD = new Dictionary<WeakPointType, SoundManager.SoundData>();

	[SerializeField] private Arrow.ArrowSound[] idle = new Arrow.ArrowSound[2];
	private Dictionary<WeakPointType, SoundManager.SoundData> idleSD = new Dictionary<WeakPointType, SoundManager.SoundData>();

	[SerializeField] private Arrow.ArrowSound[] hit = new Arrow.ArrowSound[3];
	private Dictionary<WeakPointType, SoundManager.SoundData> hitSD = new Dictionary<WeakPointType, SoundManager.SoundData>();
	[SerializeField] private SoundManager.SoundData UI_InventorySelect;

	[SerializeField] private GameObject shop;

	private void Start()
    {
		for (int i = 0; i < elementArrowCount; i++)
		{
			arrowPulloutSD.Add(arrowPullout[i].type, SoundManager.Instance.ClipToSD(arrowPullout[i].clip, null, true));
		}

		// sound
		for (int i = 0; i < idle.Length; i++)
		{
			idleSD.Add(idle[i].type, SoundManager.Instance.ClipToSD(idle[i].clip, null, true, 1, true, true));
		}
		for (int i = 0; i < hit.Length; i++)
		{
			hitSD.Add(hit[i].type, SoundManager.Instance.ClipToSD(hit[i].clip, null, true));
		}
	}

    private void ColorChange(float targetAlpha, float defaultAlpha = 0f, int target = -1)
	{
		for (int i = 0; i < arrows.Length; i++)
		{
			if (target.Equals(i) || target.Equals(-1))
			{
				arrows[i].slotColor.a = targetAlpha;
			}
			else
			{
				arrows[i].slotColor.a = defaultAlpha;
			}

			arrows[i].slectionUISlot.color = arrows[i].slotColor;
		}
	}

	void Update()
	{
		if (arrow != null && arrow.gameObject.activeSelf == false)
		{
			arrow = null;
		}

		StringGrab SG;
		if (!Option.Instance.IsRight)
		{
			SG = LSG;
		}
		else
		{
			SG = RSG;
		}

		//히트박스에 컨트롤러가 닿아있다면
		if (controller != null)
		{
			if (controllerTouch.touchBow == null)
			{
				//화살 종류 표시해주는 UI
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

				int rangeIndex = (int)range;
				ColorChange(0.75f, 0.25f, rangeIndex);
				if (ArrowElement != arrows[rangeIndex].type) { ArrowElement = arrows[rangeIndex].type; }
				nameText.text = arrows[rangeIndex].name;
			}

			//화살 꺼내기
			//화살통에 닿아있는 컨트롤러의 그립버튼이 눌렸다면
			if (controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive)
			{
				//화살통에 화살이 접촉되어있지 않고, 손에 아무것도 닿아있지 않은 상황이라면
				if (arrow == null && controllerTouch.touchObject == null && controllerTouch.touchBow == null)
				{
					//뽑으려고 하는 화살이 일반 화살이라면
					if (arrowElement.Equals(WeakPointType.normal))
					{
						//만약 활 시위에 화살이 걸려있지 않다면
						if (SG.arrowScript == null)
						{
							//인벤토리에 일반 화살이 1개 이상 남아있다면
							if (inventory.Item["normalArrow"].Count > 0)
							{
								arrow = Instantiate(arrowPrefab); //화살을 새로 생성함
								arrowScript = arrow.GetComponent<Arrow>();
								arrowGO = arrow.GetComponent<GrabableObject>();
								arrowGO.controller = controller;
								controllerTouch.touchObject = arrowGO;
								arrow.transform.position = controller.controllerObject.transform.GetChild(0).transform.position;
								arrow.transform.rotation = controller.controllerObject.transform.GetChild(0).transform.rotation;
								arrowScript.ElementType = arrowElement; //화살의 속성을 설정함
								arrowScript.shop = shop;

								arrowElement = WeakPointType.normal;
							}
						}
					}
					//뽑으려고 하는 화살이 일반 화살이 아니라면
					else
					{
						//만약 활 시위에 화살이 걸려있지 않다면 or 
						//활 시위에 걸린 화살이 일반 화살이 아니라면 //활 시위에 걸린 화살이 조합화살이 아니라면 //활 시위에 걸린 화살과 뽑으려고 하는 화살이 동일한 종류가 아니라면
						if (SG.arrowScript == null || (SG.arrowScript.ElementType != WeakPointType.normal &&
						SG.arrowScript.ElementType != WeakPointType.explosion && SG.arrowScript.ElementType != WeakPointType.steam &&
						SG.arrowScript.ElementType != WeakPointType.lightningStorm && SG.arrowScript.ElementType != arrowElement))
						{
							string itemName;
							//뽑으려고 하는 화살이 불 화살이라면
							if (arrowElement.Equals(WeakPointType.fire)) {itemName = "fireArrow";}
							//뽑으려고 하는 화살이 물 화살이라면
							else if (arrowElement.Equals(WeakPointType.water)) { itemName = "waterArrow"; }
							//뽑으려고 하는 화살이 전기 화살이라면
							else { itemName = "thunderArrow"; }

							//뽑으려고 하는 화살이 인벤토리에 1개 이상 남아있다면
							if (inventory.Item[itemName].Count > 0)
							{
								arrow = Instantiate(arrowPrefab); //화살을 새로 생성함
								arrowScript = arrow.GetComponent<Arrow>();
								arrowScript.inventory = inventory;
								arrowGO = arrow.GetComponent<GrabableObject>();
								arrowGO.controller = controller;
								controllerTouch.touchObject = arrowGO;
								arrow.transform.position = controller.controllerObject.transform.GetChild(0).transform.position;
								arrow.transform.rotation = controller.controllerObject.transform.GetChild(0).transform.rotation;
								arrowScript.ElementType = arrowElement; //화살의 속성을 설정함
								arrowScript.shop = shop;

								if (hitSD.ContainsKey(arrowElement))
                                {
									hitSD[arrowElement].targetObj = arrow;
									arrowScript.hitSD = hitSD[arrowElement];
								}

                                if (idleSD.ContainsKey(arrowElement))
								{
									idleSD[arrowElement].targetObj = arrow;
									arrowScript.idleSD = idleSD[arrowElement];
								}

								arrowPulloutSD[arrowElement].targetObj = arrow;
								SoundManager.Instance.Play(arrowPulloutSD[arrowElement]);

								arrowElement = WeakPointType.normal;

								inventory.Item[itemName].Count -= 1;
							}
						}
					}
				}
			}
		}
		//히트박스에 컨트롤러가 없다면
		else if (controller == null)
		{
			arrowSelectionUI.SetActive(false);
			arrow = null;
			arrowGO = null;
			arrowScript = null;
			ColorChange(0.75f, 0.25f, 0);
			arrowElement = arrows[0].type;
			nameText.text = arrows[0].name;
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
				controllerTouch = other.GetComponent<TouchObject>();
			}
		}

		//충돌한 오브젝트가 Arrow라면
		//if (other.CompareTag("Arrow"))
		//{
		//	Transform temp = other.transform;
		//	while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }
		//
		//	if (arrow == null)
		//	{
		//		arrow = temp.gameObject;
		//		arrowScript = arrow.GetComponent<Arrow>();
		//		arrowGO = arrow.GetComponent<GrabableObject>();
		//	}
		//}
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

		//벗어난 오브젝트가 Arrow라면
		//if (other.CompareTag("Arrow"))
		//{
		//	Transform temp = other.transform;
		//	while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }
		//
		//	if (arrow != null)
		//	{
		//		if (temp.gameObject.Equals(arrow.gameObject))
		//		{
		//			arrow = null;
		//			arrowGO = null;
		//			arrowScript = null;
		//		}
		//	}
		//}
	}
}
