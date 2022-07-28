using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
	[HideInInspector]
	public bool isInvincible = false;
	[Space(5f)]
	[Header("Status")]
	//레벨
	public int maxLevel = 100000; //최대 레벨
	private int currentLevel = 1; //현재 레벨
	public int CurrentLevel
	{
		get { return currentLevel; }
		set
		{
			if (value > maxLevel)
			{
				currentLevel = maxLevel; //현재 레벨이 최대 생명력을 넘지 못하도록 만듬
			}
			else if (value < 1)
			{
				currentLevel = 1; //현재 레벨이 0 아래로 내려가지 않도록 만듬
			}
			else
			{
				currentLevel = value;
			}
		}
	}
	//생명력
	public int maxHealthPoint = 100; //최대 생명력
	private int currentHealthPoint = 0; //현재 생명력
	public int CurrentHealthPoint
	{
		get { return currentHealthPoint; }
		set
		{
			if(isInvincible == true)
			{
				if(value > currentHealthPoint)
				{
					currentHealthPoint = value;
					if (value > maxHealthPoint)
					{
						currentHealthPoint = maxHealthPoint;
					}
				}

				return;
			}
			if (isInvincible == false)
			{
				if (value > maxHealthPoint)
				{
					currentHealthPoint = maxHealthPoint; //현재 생명력이 최대 생명력을 넘지 못하도록 만듬
				}
				else if (value < 0)
				{
					currentHealthPoint = 0; //현재 생명력이 0 아래로 내려가지 않도록 만듬
				}
				else
				{
					currentHealthPoint = value;
				}
			}

			
		}
	}
	//경험치
	public int maxExperiencePoint = 100; //최대 경험치
	private int currentExperiencePoint = 0; //현재 경험치
	public int CurrentExperiencePoint
	{
		get { return currentExperiencePoint; }
		set 
		{
			if (value >= maxExperiencePoint) //현재 경험치가 최대 경험치를 넘었다면
			{
				CurrentLevel = CurrentLevel + 1; //레벨을 1 올림
				currentExperiencePoint = currentExperiencePoint - maxExperiencePoint; //현재 경험치에서 최대 경험치만큼 빼줌
				/*
				 * maxExperiencePoint = maxExperiencePoint * 1.1f; //경험치의 최대치를 늘림
				 * maxHealthPoint = maxHealthPoint * 1.1f; //생명력의 최대치를 늘림
				*/
			}
			else if (value < 0)
			{
				currentExperiencePoint = 0; //현재 경험치가 0 아래로 내려가지 않도록 만듬
			}
			else
			{
				currentExperiencePoint = value;
			}
		}
	}
	//소지금
	public int maxMoney = 10000; //최대 소지금
	private int currentMoney = 0; //현재 소지금
	public int CurrentMoney
	{
		get { return currentMoney; }
		set 
		{
			if (value > maxMoney)
			{ 
				currentMoney = maxMoney; //현재 소지금이 최대 돈을 넘지 못하도록 만듬
			}
			else if (value < 0)
			{ 
				currentMoney = 0; //현재 소지금이 0 아래로 내려가지 않도록 만듬
			}
			else
			{
				currentMoney = value;
			}
		}
	}

	[Space(5f)]
	[Header("Need for Bar UI Resize")]
	//UI
	[SerializeField]
	private GameObject leftHealthPointBar; //HP바 이미지
	[SerializeField]
	private TMPro.TextMeshPro leftHealthPointText; //HP바 텍스트
	[SerializeField]
	private GameObject leftExperiencePointBar; //EXP바 이미지
	[SerializeField]
	private TMPro.TextMeshPro leftExperiencePointText; //EXP바 텍스트
	[SerializeField]
	private GameObject rightHealthPointBar; //HP바 이미지
	[SerializeField]
	private TMPro.TextMeshPro rightHealthPointText; //HP바 텍스트
	[SerializeField]
	private GameObject rightExperiencePointBar; //EXP바 이미지
	[SerializeField]
	private TMPro.TextMeshPro rightExperiencePointText; //EXP바 텍스트

	//HP바의 원래 Y축 크기와 좌표를 기억하는 변수
	private float originalHealthPointBarScaleY;
	private float originalHealthPointBarPositionY;
	//EXP바의 원래 Y축 크기와 좌표를 기억하는 변수
	private float originalExperiencePointBarScaleY;
	private float originalExperiencePointBarPositionY;

	[Space(5f)]
	[Header("Need for Scene Changing")]
	[SerializeField]
	private GameObject quiver;
	[SerializeField]
	private GameObject bag;
	[SerializeField]
	private GameObject leftBow;
	[SerializeField]
	private GameObject rightBow;

	[Space(5f)]
	[Header("Need for Moving")]
	public XRControllerManager controller;
	public XRControlManager controlManager;
	public Transform hmd;
	public float speed;

	void Start()
	{
		CurrentHealthPoint = maxHealthPoint;
		originalHealthPointBarScaleY = leftHealthPointBar.transform.localScale.y;
		originalHealthPointBarPositionY = leftHealthPointBar.transform.localPosition.y;
		originalExperiencePointBarScaleY = leftExperiencePointBar.transform.localScale.y;
		originalExperiencePointBarPositionY = leftExperiencePointBar.transform.localPosition.y;
	}

	void Update()
	{
		ChangeUIBarSize();

		Vector3 vec = hmd.forward;
		vec = new Vector3(vec.x, 0, vec.z);
		Vector3 moveVec = Time.deltaTime * speed * vec;

		if (controller.XRButtons[UnityEngine.XR.CommonUsages.primaryButton].isActive)
		{
			moveVec *= -1;

			if ((transform.position + moveVec).magnitude < controlManager.moveRadius)
			{
				transform.Translate(moveVec);
			}
		}
		else if (controller.XRButtons[UnityEngine.XR.CommonUsages.secondaryButton].isActive)
		{
			if ((transform.position + moveVec).magnitude < controlManager.moveRadius)
			{
				transform.Translate(moveVec);
			}
		}

		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "MainScene")
		{
			quiver.SetActive(true);
			bag.SetActive(true);
			if(!Option.instance.IsRight)
			{
				if (leftBow.transform.parent.GetComponent<TouchObject>().touchObject != null && 
					leftBow.transform.parent.GetComponent<XRControllerManager>().XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
				{
					leftBow.SetActive(false);
				}
				else
				{
					leftBow.SetActive(true);
				}
				rightBow.SetActive(false);
			}
			else
			{
				if (rightBow.transform.parent.GetComponent<TouchObject>().touchObject != null && 
					rightBow.transform.parent.GetComponent<XRControllerManager>().XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive == true)
				{
					rightBow.SetActive(false);
				}
				else
				{
					rightBow.SetActive(true);
				}
				leftBow.SetActive(false);
			}
		}
		else
		{
			quiver.SetActive(false);
			bag.SetActive(false);
			leftBow.SetActive(false);
			rightBow.SetActive(false);
		}
	}

	private void ChangeUIBarSize()
	{
		GameObject tempHpBar;
		TMPro.TextMeshPro tempHpText;
		GameObject tempExpBar;
		TMPro.TextMeshPro tempExpText;
		if (!Option.instance.IsRight)
		{
			tempHpBar = leftHealthPointBar;
			tempHpText = leftHealthPointText;
			tempExpBar = leftExperiencePointBar;
			tempExpText = leftExperiencePointText;
		}
		else
		{
			tempHpBar = rightHealthPointBar;
			tempHpText = rightHealthPointText;
			tempExpBar = rightExperiencePointBar;
			tempExpText = rightExperiencePointText;
		}

		tempHpBar.transform.localScale = new Vector3(tempHpBar.transform.localScale.x,
			originalHealthPointBarScaleY * (CurrentHealthPoint / (float)maxHealthPoint), tempHpBar.transform.localScale.z);
		tempHpBar.transform.localPosition = new Vector3(tempHpBar.transform.localPosition.x,
			((((CurrentHealthPoint / (float)maxHealthPoint) / 2) - 0.5f) * originalHealthPointBarScaleY) + originalHealthPointBarPositionY, tempHpBar.transform.localPosition.z);
		tempHpText.text = "" + CurrentHealthPoint;

		tempExpBar.transform.localScale = new Vector3(tempExpBar.transform.localScale.x,
			originalExperiencePointBarScaleY * (CurrentExperiencePoint / (float)maxExperiencePoint), tempExpBar.transform.localScale.z);
		tempExpBar.transform.localPosition = new Vector3(tempExpBar.transform.localPosition.x,
			((((CurrentExperiencePoint / (float)maxExperiencePoint) / 2) - 0.5f) * originalExperiencePointBarScaleY) + originalExperiencePointBarPositionY, tempExpBar.transform.localPosition.z);
		tempExpText.text = "Lv." + CurrentLevel + " " + CurrentExperiencePoint;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("EnemyAttack"))
		{
			Transform enemy = other.transform.parent;
			while (enemy.parent != null)
			{
				enemy = enemy.parent;
			}

			Debug.Log(enemy.name);
			CurrentHealthPoint = CurrentHealthPoint - enemy.GetComponent<Enemy>().damage;
		}
	}
}
