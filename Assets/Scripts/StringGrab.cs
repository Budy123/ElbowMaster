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
	private Transform StringGrabTop;
	private Transform StringGrabBottom;

	public GameObject ArrowPrefab;
	private GameObject Arrow;

	// Start is called before the first frame update
	void Start()
	{
		OriginPosition = this.transform.localPosition;
		StringGrabTop = this.transform.GetChild(1).GetChild(0);
		StringGrabBottom = this.transform.GetChild(1).GetChild(1);
	}

	// Update is called once per frame
	void Update()
	{
		//StringGrab에 컨트롤러가 닿았다면
		if (controller != null)
		{
			//StringGrab에 닿아있는 컨트롤러의 Grab 버튼이 눌려있다면
			if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
			{
				gameObject.GetComponent<SphereCollider>().enabled = false;

				this.transform.position = controller.transform.position;

				if (Arrow == null)
				{
					Arrow = Instantiate(ArrowPrefab);
				}
				if (Arrow != null)
				{
					Arrow.transform.position = transform.position;
					Arrow.transform.LookAt(transform.parent.GetChild(0).position);
				}
			}
			else
			{
				controller = null;

				transform.localPosition = OriginPosition;

				if (Arrow != null)
				{
					Arrow.GetComponent<Rigidbody>().isKinematic = false;
					Arrow.GetComponent<Rigidbody>().AddForce((transform.parent.GetChild(0).position - transform.position) * 100.0f * Time.deltaTime);
					Arrow.GetComponent<Rigidbody>().useGravity = true;
					Arrow = null;
				}
			}
		}
		else
		{
			gameObject.GetComponent<SphereCollider>().enabled = true;
		}

		//StringTop의 위치 지정
		this.transform.GetChild(0).position = (StringTop.position + StringGrabTop.position) / 2;
		//StringTop의 각도 조절
		this.transform.GetChild(0).LookAt(StringTop);
		//StringTop의 길이 조절
		this.transform.GetChild(0).localScale = new Vector3(0.01f, 0.01f, Vector3.Distance(StringTop.position, StringGrabTop.position));

		//StringBottom의 위치 지정
		this.transform.GetChild(2).position = (StringBottom.position + StringGrabBottom.position) / 2;
		//StringBottom의 각도 조절
		this.transform.GetChild(2).LookAt(StringBottom);
		//StringBottom의 길이 조절
		this.transform.GetChild(2).localScale = new Vector3(0.01f, 0.01f, Vector3.Distance(StringBottom.position, StringGrabBottom.position));

		//if (transform.localPosition.z > OriginPosition.z)
		//{
		//	this.transform.localPosition = OriginPosition;
		//}
	}

	private void OnTriggerEnter(Collider other)
	{
		//충돌한 오브젝트가 Controller라면
		if (other.CompareTag("GameController") == true)
		{
			controller = other.GetComponent<XRControllerManager>();
		}
	}
	private void OnTriggerExit(Collider other)
	{
		//벗어난 오브젝트가 Controller라면
		if (other.CompareTag("GameController") == true)
		{
			controller = null;
		}
	}
}
