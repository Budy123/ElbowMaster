using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
	public DamageSetup damageSetup;
	public int maxHealthPoint = 100;
	private int currentHealthPoint;
	public int CurrentHealthPoint
	{
		get { return currentHealthPoint; }
		set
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
	public WeakPointType weakPointType;
	private Transform playerCharacterPosition;

	// Start is called before the first frame update
	void Start()
	{
		currentHealthPoint = maxHealthPoint;
		playerCharacterPosition = FindObjectOfType<Player>().transform;
	}

	// Update is called once per frame
	void Update()
	{
		
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Arrow") == true)
		{
			Arrow arrow = other.transform.parent.parent.GetComponent<Arrow>();
			CurrentHealthPoint = CurrentHealthPoint - (arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType));
			
			if (CurrentHealthPoint <= 0)
			{
				Destroy(gameObject);
			}
		}
		else if (other.CompareTag("ArrowSkill") == true)
		{
			Arrow arrow = other.transform.parent.parent.GetComponent<Arrow>();

			if (arrow.ElementType == WeakPointType.explosion)
			{
				CurrentHealthPoint = CurrentHealthPoint - (arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType));
			}
			else if (arrow.ElementType == WeakPointType.steam)
			{
			}
			else if (arrow.ElementType == WeakPointType.lightningStorm)
			{

			}

			if (CurrentHealthPoint <= 0)
			{
				Destroy(gameObject);
			}
		}
	}
}
