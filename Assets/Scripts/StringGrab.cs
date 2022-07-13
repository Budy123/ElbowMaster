using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StringGrab : MonoBehaviour
{
	//컨트롤러의 정보를 받아오기 위한 변수
	private XRControllerManager controller;

	private Vector3 OriginPosition;
	public Transform StringTop;
	public Transform StringBottom;
	public Transform StringGripTop;
	public Transform StringGripBottom;
	public Transform StringMiddleTop;
	public Transform StringMiddleBottom;

	public GameObject arrowPrefab;
	private GameObject arrow;

	// Start is called before the first frame update
	void Start()
	{
		//컨트롤러가 접촉하지 않았거나 그립버튼이 눌리지 않은 경우 활 시위를 원위치 시키기 위한 좌표
		OriginPosition = this.transform.localPosition;
	}

	// Update is called once per frame
	void Update()
	{
		//히트박스에 컨트롤러가 접촉되어있고, 그립버튼이 눌려있다면
		if (controller != null && controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
		{
			//활 시위를 컨트롤러의 위치와 같게함(활 시위를 당김)
			this.transform.position = controller.transform.position;
			
			//활 시위에 화살이 접촉했다면
			if (arrow != null)
			{
				//활 시위에 화살이 걸리게 만듬
				arrow.transform.position = transform.position;
				arrow.transform.LookAt(transform.parent.position);
			}
			
		}
		//히트박스에 컨트롤러가 없거나 그립버튼이 안눌려있다면
		if (controller == null || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == false)
		{
			//활 시위에 화살이 걸려있다면
			if (arrow != null)
			{
				arrow.GetComponent<GrabableObject>().isHolding = false;
				arrow.GetComponent<Rigidbody>().AddForce((OriginPosition - transform.position) * 1000.0f);
				arrow.GetComponent<Rigidbody>().useGravity = true;
				Destroy(arrow, 10.0f);
				arrow = null;
			}

			transform.localPosition = OriginPosition;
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
			if (arrow == null)
			{
				arrow = other.gameObject;
				arrow.GetComponent<GrabableObject>().isHolding = true;
				arrow.GetComponent<Rigidbody>().isKinematic = false;
				arrow.GetComponent<Rigidbody>().useGravity = false;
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
			if (arrow != null)
			{
				if (other.gameObject == arrow.gameObject)
				{
					arrow.GetComponent<GrabableObject>().isHolding = false;
					arrow = null;
				}
			}
		}
	}
}
