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

	public GameObject ArrowPrefab;
	private GameObject Arrow;

	// Start is called before the first frame update
	void Start()
	{
		OriginPosition = this.transform.localPosition;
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
				this.transform.position = controller.transform.position;
			
				if (Arrow == null)
				{
					Arrow = Instantiate(ArrowPrefab);
				}
				if (Arrow != null)
				{
					Arrow.GetComponent<Rigidbody>().isKinematic = true;
					Arrow.transform.position = transform.position;
					Arrow.transform.LookAt(transform.parent.position);
				}
			}
			else if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == false)
			{
				if (Arrow != null)
				{
					Arrow.GetComponent<Rigidbody>().isKinematic = false;
					Arrow.GetComponent<Rigidbody>().AddForce((transform.parent.position - transform.position) * 1000.0f);
					Arrow.GetComponent<Rigidbody>().isKinematic = true;
					Arrow.GetComponent<Rigidbody>().useGravity = true;
					Destroy(Arrow, 10.0f);
					Arrow = null;
				}

				transform.localPosition = OriginPosition;
			}
		}
		else if (controller == null)
		{
			if (Arrow != null)
			{
				Arrow.GetComponent<Rigidbody>().isKinematic = false;
				Arrow.GetComponent<Rigidbody>().AddForce((transform.parent.position - transform.position) * 1000.0f);
				Arrow.GetComponent<Rigidbody>().isKinematic = true;
				Arrow.GetComponent<Rigidbody>().useGravity = true;
				Destroy(Arrow, 10.0f);
				Arrow = null;
			}

			transform.localPosition = OriginPosition;
		}

		StringGripTop.position = (StringTop.position + StringMiddleTop.position) / 2;
		StringGripTop.LookAt(StringTop);
		StringGripTop.localScale = new Vector3(0.01f, 0.01f, Vector3.Distance(StringTop.position, StringMiddleTop.position));

		StringGripBottom.position = (StringBottom.position + StringMiddleBottom.position) / 2;
		StringGripBottom.LookAt(StringBottom);
		StringGripBottom.localScale = new Vector3(0.01f, 0.01f, Vector3.Distance(StringBottom.position, StringMiddleBottom.position));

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
			if (controller == null)
			{
				controller = other.GetComponent<XRControllerManager>();
			}
		}
	}
	private void OnTriggerExit(Collider other)
	{
		//벗어난 오브젝트가 Controller라면
		if (other.CompareTag("GameController") == true)
		{
			if (other.gameObject == controller.gameObject)
			{
				controller = null;
			}
		}
	}
}
