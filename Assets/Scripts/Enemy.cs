using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
	public DamageSetup damageSetup;
	public WeakPointType weakPointType;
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
	public int damage = 1;
	public float walkSpeed = 0.3f;
	public float runSpeed = 3.75f;
	public float slowSpeed = 0;
	public float attackDistance = 1.0f;
	public float runDistance = 10.0f;
	private float walkAnimationSpeed;
	private bool isStun = false;
	private Item decoy = null;

	public GameObject[] attackCollider;
	private Transform playerCharacterPosition;
	private Animator thisGameObjectAnimator;

	// Start is called before the first frame update
	void Start()
	{
		currentHealthPoint = maxHealthPoint;
		walkAnimationSpeed = walkSpeed;
		playerCharacterPosition = FindObjectOfType<Player>().transform;
		thisGameObjectAnimator = transform.GetChild(0).GetComponent<Animator>();
	}

	// Update is called once per frame
	void FixedUpdate()
	{
		EnemyArtificialIntelligence();
	}

	private void EnemyArtificialIntelligence()
	{
		float moveSpeed = walkSpeed;

		if (slowSpeed != 0)
		{
			moveSpeed = slowSpeed;
		}

		if (CurrentHealthPoint > 0)
		{
			if (isStun == false)
			{
				Transform target = playerCharacterPosition;
				if (decoy != null)
				{
					target = decoy.transform;
				}

				transform.LookAt(new Vector3(target.position.x, transform.position.y, target.position.z));
				for (int i = 0; i < attackCollider.Length; i = i + 1) { attackCollider[i].tag = "Enemy"; }

				if (Vector3.Distance(target.position, transform.position) <= attackDistance) //플레이어가 몬스터의 공격 범위 안에 들어와있다면
				{
					thisGameObjectAnimator.SetBool("isAttack", true);
					thisGameObjectAnimator.SetBool("isDead", false);
					thisGameObjectAnimator.SetBool("isWalk", false);
					thisGameObjectAnimator.SetBool("isRun", false);

					for (int i = 0; i < attackCollider.Length; i = i + 1) { attackCollider[i].tag = "EnemyAttack"; }
				}
				else if (Vector3.Distance(target.position, transform.position) > attackDistance) //플레이어가 몬스터의 공격 범위 바깥에 있다면
				{
					if (Vector3.Distance(target.position, transform.position) <= runDistance || CurrentHealthPoint != maxHealthPoint) //플레이어가 달리기 범위 안에 있다면 or 몬스터가 공격을 당했다면
					{
						thisGameObjectAnimator.SetBool("isRun", true);
						thisGameObjectAnimator.SetBool("isWalk", false);
						thisGameObjectAnimator.SetBool("isAttack", false);
						thisGameObjectAnimator.SetBool("isDead", false);
						moveSpeed = moveSpeed * runSpeed;
						thisGameObjectAnimator.SetFloat("MoveSpeed", moveSpeed / (walkAnimationSpeed * 12.5f));
					}
					else if (Vector3.Distance(target.position, transform.position) > runDistance) //플레이어가 달리기 범위 바깥에 있다면
					{
						thisGameObjectAnimator.SetBool("isWalk", true);
						thisGameObjectAnimator.SetBool("isAttack", false);
						thisGameObjectAnimator.SetBool("isDead", false);
						thisGameObjectAnimator.SetBool("isRun", false);
						thisGameObjectAnimator.SetFloat("MoveSpeed", moveSpeed / walkAnimationSpeed);
					}

					transform.Translate(Vector3.forward * moveSpeed * Time.fixedDeltaTime);
				}
			}
		}
		else if (CurrentHealthPoint <= 0)
		{
			thisGameObjectAnimator.SetBool("isDead", true);
			thisGameObjectAnimator.SetBool("isAttack", false);
			thisGameObjectAnimator.SetBool("isWalk", false);
			thisGameObjectAnimator.SetBool("isRun", false);
		}
	}

	IEnumerator Burn(Arrow arrow, float time)
	{
		yield return new WaitForSeconds(time);
		CurrentHealthPoint = CurrentHealthPoint - (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType));
	}

	IEnumerator SlowTimeOver(float time)
	{
		yield return new WaitForSeconds(time);
		slowSpeed = 0;
	}

	IEnumerator StunTimeOver(float time)
	{
		yield return new WaitForSeconds(time);
		isStun = false;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Arrow") == true)
		{
			Arrow arrow = other.transform.parent.parent.GetComponent<Arrow>();
			CurrentHealthPoint = CurrentHealthPoint - (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType));

			if (arrow.ElementType == WeakPointType.fire)
			{
				for(int i = 0; i < arrow.burnTime; i = i + 1)
				{
					StartCoroutine(Burn(arrow, i));
				}
			}
			else if (arrow.ElementType == WeakPointType.water)
			{
				slowSpeed = arrow.slowSpeed;
				StartCoroutine(SlowTimeOver(arrow.slowTime));
			}
			else if (arrow.ElementType == WeakPointType.thunder)
			{
				isStun = true;
				StartCoroutine(StunTimeOver(arrow.stunTime));
			}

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
				CurrentHealthPoint = CurrentHealthPoint - (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType));
			}
			else if (arrow.ElementType == WeakPointType.steam)
			{
				CurrentHealthPoint = CurrentHealthPoint - (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType));
				transform.GetComponent<Rigidbody>().AddForce((transform.position - arrow.transform.position) * 1000.0f);
			}
			else if (arrow.ElementType == WeakPointType.lightningStorm)
			{
				CurrentHealthPoint = CurrentHealthPoint - (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType));
				isStun = true;
				StartCoroutine(StunTimeOver(arrow.stunTime));
			}

			if (CurrentHealthPoint <= 0)
			{
				Destroy(gameObject);
			}
		}

		if(other.CompareTag("Item") == true)
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null) { temp = temp.parent; }

			Item item = temp.GetComponent<Item>();

			if (item.itemType == ItemType.decoy)
			{
				decoy = item;
			}
			else if (item.itemType == ItemType.dagger)
			{
				CurrentHealthPoint = CurrentHealthPoint - item.damage;
				if(item.GetComponent<GrabableObject>().isThrowing == true)
				{
					Destroy(item.gameObject);
				}
			}
		}
	}
}
