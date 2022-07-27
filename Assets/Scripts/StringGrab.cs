using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StringGrab : MonoBehaviour
{
	//컨트롤러의 정보를 받아오기 위한 변수
	private XRControllerManager controller;

	private GameObject bow;
	[SerializeField]
	private Transform OriginPosition;
	[SerializeField]
	private Transform StringTop;
	[SerializeField]
	private Transform StringBottom;
	[SerializeField]
	private Transform StringGripTop;
	[SerializeField]
	private Transform StringGripBottom;
	[SerializeField]
	private Transform StringMiddleTop;
	[SerializeField]
	private Transform StringMiddleBottom;

	public GameObject arrowPrefab;
	private GameObject arrow;
	[SerializeField]
	private float arrowSize;

	// Start is called before the first frame update
	void Start()
	{
		bow = transform.parent.gameObject;
	}

	// Update is called once per frame
	void Update()
	{
		//활 시위에 화살이 접촉했다면
		if (arrow != null)
		{
			//활 시위에 화살이 걸리게 만듬
			arrow.transform.position = transform.position;
			arrow.transform.LookAt(transform.parent.position);
		}

		//히트박스에 컨트롤러가 접촉되어있고, 그립버튼이 눌려있다면
		if (controller != null && controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
		{
			if(Vector3.Distance(bow.transform.position, transform.position) < arrowSize)
			{
				//활 시위를 컨트롤러의 위치와 같게함(활 시위를 당김)
				this.transform.position = controller.transform.position;
			}
		}
		//히트박스에 컨트롤러가 없거나 그립버튼이 안눌려있다면
		if (controller == null || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == false)
		{
			if (Vector3.Distance(OriginPosition.position, transform.position) <= 0.1f)
			{
				if ((OriginPosition.localPosition - transform.localPosition).z < 0)
				{
					Destroy(arrow);
				}
			}
			else if (Vector3.Distance(OriginPosition.position, transform.position) > 0.1f)
			{
				//활 시위에 화살이 걸려있다면
				if (arrow != null)
				{
					arrow.GetComponent<Arrow>().isShooting = true; //발사 상태로 변경
					arrow.GetComponent<GrabableObject>().isHolding = false; //거치 상태를 해제함
					arrow.GetComponent<GrabableObject>().isThrowing = true;
					arrow.GetComponent<Rigidbody>().isKinematic = false;
					arrow.GetComponent<Rigidbody>().useGravity = true;
					arrow.GetComponent<Rigidbody>().AddForce((bow.transform.position - transform.position) * 1000.0f); //화살을 날려보냄
					Destroy(arrow, 10.0f); //날려보낸 화살을 10초 뒤 삭제함
					arrow = null; //화살의 관리를 종료함
				}
			}

			//활 시위를 원위치 시킴
			transform.position = OriginPosition.position;
		}

		StringGripTop.position = (StringTop.position + StringMiddleTop.position) / 2;
		StringGripTop.LookAt(StringTop);
		StringGripTop.localScale = new Vector3(0.01f, 0.01f, Vector3.Distance(StringTop.position, StringMiddleTop.position));

		StringGripBottom.position = (StringBottom.position + StringMiddleBottom.position) / 2;
		StringGripBottom.LookAt(StringBottom);
		StringGripBottom.localScale = new Vector3(0.01f, 0.01f, Vector3.Distance(StringBottom.position, StringMiddleBottom.position));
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

			if (temp.GetComponent<Arrow>().isShooting == false)
			{
				//관리중인 화살이 없다면
				if (arrow == null)
				{
					//화살의 관리를 시작
					arrow = temp.gameObject;
					arrow.GetComponent<GrabableObject>().isHolding = true; //거치 상태로 변경함
				}
				//관리중인 화살이 있다면
				else if (arrow != null)
				{
					if (arrow != temp.gameObject)
					{
						if ((arrow.GetComponent<Arrow>().ElementType == WeakPointType.fire && temp.GetComponent<Arrow>().ElementType == WeakPointType.thunder) ||
							(arrow.GetComponent<Arrow>().ElementType == WeakPointType.thunder && temp.GetComponent<Arrow>().ElementType == WeakPointType.fire))
						{
							arrow.GetComponent<Arrow>().ElementType = WeakPointType.explosion;
							arrow.GetComponent<Arrow>().isChanged = true;
							Destroy(temp.gameObject);
						}
						else if ((arrow.GetComponent<Arrow>().ElementType == WeakPointType.fire && temp.GetComponent<Arrow>().ElementType == WeakPointType.water) ||
							(arrow.GetComponent<Arrow>().ElementType == WeakPointType.water && temp.GetComponent<Arrow>().ElementType == WeakPointType.fire))
						{
							arrow.GetComponent<Arrow>().ElementType = WeakPointType.steam;
							arrow.GetComponent<Arrow>().isChanged = true;
							Destroy(temp.gameObject);
						}
						else if ((arrow.GetComponent<Arrow>().ElementType == WeakPointType.water && temp.GetComponent<Arrow>().ElementType == WeakPointType.thunder) ||
							(arrow.GetComponent<Arrow>().ElementType == WeakPointType.thunder && temp.GetComponent<Arrow>().ElementType == WeakPointType.water))
						{
							arrow.GetComponent<Arrow>().ElementType = WeakPointType.lightningStorm;
							arrow.GetComponent<Arrow>().isChanged = true;
							Destroy(temp.gameObject);
						}
					}
				}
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
	}
}
