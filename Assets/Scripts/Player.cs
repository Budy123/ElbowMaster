using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
	[HideInInspector]
	public bool isInvincible = false;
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
	//UI
	public GameObject healthPointBar; //HP바 이미지
	public TMPro.TextMeshPro healthPointText; //HP바 텍스트
	public GameObject experiencePointBar; //EXP바 이미지
	public TMPro.TextMeshPro experiencePointText; //EXP바 텍스트

	private float originalHealthPointBarScaleY;
	private float originalHealthPointBarPositionY;
	private float originalExperiencePointBarScaleY;
	private float originalExperiencePointBarPositionY;

	public XRControllerManager controller;
	public XRControlManager controlManager;
	public Transform hmd;
	public float speed;

	void Start()
	{
		CurrentHealthPoint = maxHealthPoint;
		originalHealthPointBarScaleY = healthPointBar.transform.localScale.y;
		originalHealthPointBarPositionY = healthPointBar.transform.localPosition.y;
		originalExperiencePointBarScaleY = experiencePointBar.transform.localScale.y;
		originalExperiencePointBarPositionY = experiencePointBar.transform.localPosition.y;
	}

	void Update()
	{
		//HP바
		healthPointBar.transform.localScale = new Vector3(healthPointBar.transform.localScale.x,
			originalHealthPointBarScaleY * (CurrentHealthPoint / (float)maxHealthPoint), healthPointBar.transform.localScale.z);
		healthPointBar.transform.localPosition = new Vector3(healthPointBar.transform.localPosition.x,
			((((CurrentHealthPoint / (float)maxHealthPoint) / 2) - 0.5f) * originalHealthPointBarScaleY) + originalHealthPointBarPositionY, healthPointBar.transform.localPosition.z);
		healthPointText.text = "" + CurrentHealthPoint;
		//EXP바
		experiencePointBar.transform.localScale = new Vector3(experiencePointBar.transform.localScale.x,
			originalExperiencePointBarScaleY * (CurrentExperiencePoint / (float)maxExperiencePoint), experiencePointBar.transform.localScale.z);
		experiencePointBar.transform.localPosition = new Vector3(experiencePointBar.transform.localPosition.x,
			((((CurrentExperiencePoint / (float)maxExperiencePoint) / 2) - 0.5f) * originalExperiencePointBarScaleY) + originalExperiencePointBarPositionY, experiencePointBar.transform.localPosition.z);
		experiencePointText.text = "Lv." + CurrentLevel + " " + CurrentExperiencePoint;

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
