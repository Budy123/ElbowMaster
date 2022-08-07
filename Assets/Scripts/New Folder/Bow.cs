using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bow : MonoBehaviour
{
	private XRControllerManager controller; //컨트롤러의 정보를 받아오기 위한 변수

	[SerializeField]
	private Transform OriginPosition;
	[SerializeField]
	private Transform StringTop;
	[SerializeField]
	private Transform StringBottom;
	[SerializeField]
	private Transform StringGripTop;
	[SerializeField]
	private Transform StringGripMiddle;
	[SerializeField]
	private Transform StringGripBottom;
	[SerializeField]
	private Transform StringMiddleTop;
	[SerializeField]
	private Transform StringMiddleBottom;

	private ItemObject arrow; //화살의 관리를 위한 변수
	private float arrowSize; //화살의 사이즈

	// Start is called before the first frame update
	void Start()
	{
	}

	// Update is called once per frame
	void Update()
	{
		if (arrow != null && arrow.gameObject.activeSelf == false)
		{
			arrow = null;
		}

		//활 시위에 화살이 접촉했다면
		if (arrow != null)
		{
			if (!arrow.IsHolding) { arrow.IsHolding = true; } //화살을 거치된 상태로 변경
			//활 시위에 화살이 걸리게 만듬
			arrow.transform.position = StringGripMiddle.position;
			arrow.transform.LookAt(transform.position);
		}

		//히트박스에 컨트롤러가 접촉되어있다면 //그립버튼이 눌려있다면 //활을 잡고 있는 손과 활 시위를 당기고 있는 손 사이의 거리가, 화살의 길이보다 적다면
		if (controller != null && (controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive)
			&& Vector3.Distance(transform.position, StringGripMiddle.position) < arrowSize)
		{
			//활 시위를 컨트롤러의 위치와 같게함(활 시위를 당김)
			StringGripMiddle.position = controller.transform.position;
		}
		else
		{
			if (arrow.IsHolding) { arrow.IsHolding = false; } //화살이 거치된 상태를 해제
			if (!arrow.IsThrowing) { arrow.IsThrowing = true; } //화살이 던져진 상태로 변경
			arrow.RB.AddForce(transform.position - StringGripMiddle.position); // 화살을 날려보냄
			arrow = null; //화살의 관리를 종료함

			//활 시위의 위치를 원래대로 되돌림
			StringGripMiddle.position = OriginPosition.position;
		}

		SetStringPosition();
	}

	private void SetStringPosition()
	{
		StringGripTop.position = (StringTop.position + StringMiddleTop.position) * 0.5f;
		StringGripTop.LookAt(StringTop);
		StringGripTop.localScale = new Vector3(0.01f, 0.01f, Vector3.Distance(StringTop.position, StringMiddleTop.position));

		StringGripBottom.position = (StringBottom.position + StringMiddleBottom.position) * 0.5f;
		StringGripBottom.LookAt(StringBottom);
		StringGripBottom.localScale = new Vector3(0.01f, 0.01f, Vector3.Distance(StringBottom.position, StringMiddleBottom.position));
	}

	private void OnTriggerEnter(Collider other)
	{
		//충돌한 오브젝트가 컨트롤러라면
		if (other.CompareTag("GameController"))
		{
			controller = other.GetComponent<XRControllerManager>(); //컨트롤러의 관리를 시작함

			//컨트롤러가 화살을 관리하고 있었다면
			if(controller.GetComponent<ObjectGrab>().GrabObject != null)
			{
				arrow = controller.GetComponent<ObjectGrab>().GrabObject; //화살의 관리를 시작함
				arrow.IsHolding = true; //화살을 거치된 상태로 변경함
				controller.GetComponent<ObjectGrab>().GrabObject = null; //컨트롤러가 관리중이던 화살의 관리를 종료함
			}
		}
	}
	private void OnCollisionEnter(Collision collision)
	{
		//충돌한 오브젝트가 컨트롤러라면
		if (collision.gameObject.CompareTag("GameController"))
		{
			controller = collision.gameObject.GetComponent<XRControllerManager>(); //컨트롤러의 관리를 시작함

			//컨트롤러가 화살을 관리하고 있었다면
			if (controller.GetComponent<ObjectGrab>().GrabObject != null)
			{
				arrow = controller.GetComponent<ObjectGrab>().GrabObject; //화살의 관리를 시작함
				arrow.IsHolding = true; //화살을 거치된 상태로 변경함
				controller.GetComponent<ObjectGrab>().GrabObject = null; //컨트롤러가 관리중이던 화살의 관리를 종료함
			}
		}
	}
}
