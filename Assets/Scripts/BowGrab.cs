using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BowGrab : MonoBehaviour
{
	//컨트롤러의 정보를 받아오기 위한 변수
	private XRControllerManager controller; 

	// Start is called before the first frame update
	void Start()
	{
		
	}

	// Update is called once per frame
	void Update()
	{
		//BowGrab에 컨트롤러가 닿았다면
		if (controller != null)
		{
			//BowGrab에 닿아있는 컨트롤러의 Grab 버튼이 눌려있다면
			if (controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
			{
				gameObject.GetComponent<SphereCollider>().enabled = false;

				//BowGrab의 부모 오브젝트인 Bow의 위치를 컨트롤러의 위치와 같게 함
				transform.parent.gameObject.transform.position = controller.transform.position;
				transform.parent.gameObject.transform.rotation = controller.transform.rotation;
				transform.parent.GetChild(1).GetComponent<SphereCollider>().enabled = true;
			}
			else
			{
				controller = null;
			}
		}
		else
		{
			gameObject.GetComponent<SphereCollider>().enabled = true;
			transform.parent.GetChild(1).GetComponent<SphereCollider>().enabled = false;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		//충돌한 오브젝트가 Controller라면
		if (other.CompareTag("GameController"))
		{
			controller = other.gameObject.GetComponent<XRControllerManager>();
		}
	}
	private void OnTriggerExit(Collider other)
	{
		//벗어난 오브젝트가 Controller라면
		if (other.CompareTag("GameController"))
		{
			controller = null;
		}
	}
}
