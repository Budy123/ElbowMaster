using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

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
	[HideInInspector]
	public Arrow arrowScript;
	private GrabableObject arrowGO;
	private Rigidbody arrowRigid;
	[SerializeField]
	private float arrowSize;

	//[SerializeField]private SoundPlayer sound;
	[SerializeField] private SoundManager.SoundData bowReadySound;
	[SerializeField] private SoundManager.SoundData bowPullSound;
	[SerializeField] private SoundManager.SoundData bowPullCancelSound;
	[SerializeField] private SoundManager.SoundData bowShootSound;


	void Start()
	{
		bow = transform.parent.gameObject;
		//pullData = sound.ClipToSD(sound.audioClipList[1]);
	}

	// Update is called once per frame
	void Update()
	{
		if (arrow != null && arrow.gameObject.activeSelf == false)
		{
			arrowRigid = null;
			arrowGO = null;
			arrowScript = null;
			arrow = null; //화살의 관리를 종료함
		}

		//활 시위에 화살이 접촉했다면
		if (arrow != null)
		{
			//활 시위에 화살이 걸리게 만듬
			arrow.transform.position = transform.position;
			arrow.transform.LookAt(transform.parent.position);
			
		}

		//히트박스에 컨트롤러가 접촉되어있고, 그립버튼이 눌려있다면
		if (controller != null && 
			(controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive || controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive))
		{
			if (controller.GetComponent<TouchObject>().touchObject == null)
			{
				if (Vector3.Distance(bow.transform.position, transform.position) < arrowSize)
				{
					//활 시위를 컨트롤러의 위치와 같게함(활 시위를 당김)
					this.transform.position = controller.transform.position;
					//if (pullData.usingSource == null)
						//SoundManager.Instance.Play(pullData);
				}
			}
		}
		//히트박스에 컨트롤러가 없거나 그립버튼이 안눌려있다면
		else
		{
			Vector3 origin = OriginPosition.localPosition;
			Vector3 grab = transform.localPosition;

			origin.x = (float)Math.Round(origin.x, 3);
			origin.y = (float)Math.Round(origin.y, 3);
			origin.z = (float)Math.Round(origin.z, 3);
			grab.x = (float)Math.Round(grab.x, 3);
			grab.y = (float)Math.Round(grab.y, 3);
			grab.z = (float)Math.Round(grab.z, 3);

			float distance = Vector3.Distance(origin, grab);
			//SoundManager.Instance.Stop(pullData);
			if (origin.z - grab.z < -0.1f)
            {
				if (distance <= 0.1f)
				{
					//SoundManager.Instance.Play(bowPullCancelSound);
					Destroy(arrow);
				}
			}
            else
            {
				if (distance > 0.1f)
				{
					//활 시위에 화살이 걸려있다면
					if (arrow != null)
					{
						arrowGO.isHolding = false; //거치 상태를 해제함
						arrowScript.IsHolding = false; //거치 상태를 해제함
						arrowScript.IsShooting = true; //발사 상태로 변경
						arrowScript.IsThrowing = true; //던져진 상태로 변경
						arrowScript.RB.AddForce((bow.transform.position - transform.position) * 40.0f, ForceMode.Impulse); //화살을 날려보냄
						arrowScript.RB.AddRelativeTorque(Vector3.right * 40f, ForceMode.Acceleration); //화살을 날려보냄
						Destroy(arrow, 10.0f); //날려보낸 화살을 10초 뒤 삭제함
						arrowRigid = null;
						arrowGO = null;
						arrowScript = null;
						arrow = null; //화살의 관리를 종료함
						SoundManager.Instance.Play(bowShootSound);
						//SoundManager.Instance.Play(sound.ClipToSD(sound.audioClipList[2]));
					}
				}
			}

			//활 시위를 원위치 시킴
			transform.position = OriginPosition.position;
		}

		StringGripTop.position = (StringTop.position + StringMiddleTop.position) * 0.5f;
		StringGripTop.LookAt(StringTop);
		StringGripTop.localScale = new Vector3(0.001f, 0.001f, Vector3.Distance(StringTop.position, StringMiddleTop.position));

		StringGripBottom.position = (StringBottom.position + StringMiddleBottom.position) * 0.5f;
		StringGripBottom.LookAt(StringBottom);
		StringGripBottom.localScale = new Vector3(0.001f, 0.001f, Vector3.Distance(StringBottom.position, StringMiddleBottom.position));
	}

	private void OnTriggerEnter(Collider other)
	{
		//충돌한 오브젝트가 Controller라면
		if (other.CompareTag("GameController"))
		{
			if (controller == null)
			{
				controller = other.GetComponent<XRControllerManager>();
				bowPullSound.loop = true;
				SoundManager.Instance.Play(bowPullSound);
			}
		}

		//충돌한 오브젝트가 Arrow라면
		if (other.CompareTag("Arrow"))
		{
			Transform temp = other.transform;
			while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }

			Arrow tempArrow = temp.GetComponent<Arrow>();
			if (!tempArrow.IsShooting)
			{
				//관리중인 화살이 없다면
				if (arrow == null)
				{
					//화살의 관리를 시작
					arrow = temp.gameObject;
					arrowScript = arrow.GetComponent<Arrow>();
					arrowGO = arrow.GetComponent<GrabableObject>();
					arrowRigid = arrow.GetComponent<Rigidbody>();
					arrowGO.isHolding = true; //거치 상태로 변경함
					arrowScript.IsHolding = true;
					SoundManager.Instance.Play(bowReadySound);
				}
				//관리중인 화살이 있다면
				else
				{
					if (arrow != temp.gameObject)//충돌한 화살이 관리중인 화살과 다른 오브젝트라면
					{
						if ((arrowScript.ElementType.Equals(WeakPointType.fire) && tempArrow.ElementType.Equals(WeakPointType.thunder)) ||
							(arrowScript.ElementType.Equals(WeakPointType.thunder) && tempArrow.ElementType.Equals(WeakPointType.fire))) //두 화살간의 속성이 불-전기 라면
						{
							arrowScript.ElementType = WeakPointType.explosion;

							Destroy(temp.gameObject);
						}
						else if ((arrowScript.ElementType.Equals(WeakPointType.fire) && tempArrow.ElementType.Equals(WeakPointType.water)) ||
							(arrowScript.ElementType.Equals(WeakPointType.water) && tempArrow.ElementType.Equals(WeakPointType.fire))) //두 화살간의 속성이 불-물 이라면
						{
							arrowScript.ElementType = WeakPointType.steam;

							Destroy(temp.gameObject);
						}
						else if ((arrowScript.ElementType.Equals(WeakPointType.water) && tempArrow.ElementType.Equals(WeakPointType.thunder)) ||
							(arrowScript.ElementType.Equals(WeakPointType.thunder) && tempArrow.ElementType.Equals(WeakPointType.water))) //두 화살간의 속성이 물-전기 라면
						{
							arrowScript.ElementType = WeakPointType.lightningStorm;

							Destroy(temp.gameObject);
						}
					}
				}
				///SoundManager.Instance.Play(sound.ClipToSD(sound.audioClipList[0]));
			}
		}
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
					SoundManager.Instance.Stop(bowPullSound);
				}
			}
		}
	}
}