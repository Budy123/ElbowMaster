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

				Destroy(gameObject, 2.0f);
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
	[HideInInspector]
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

	//몬스터 AI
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
			else if(isStun == true)
			{
				thisGameObjectAnimator.SetBool("isAttack", false);
				thisGameObjectAnimator.SetBool("isDead", false);
				thisGameObjectAnimator.SetBool("isWalk", false);
				thisGameObjectAnimator.SetBool("isRun", false);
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

	//불화살 데미지
	IEnumerator Burn(Arrow arrow, float time)
	{
		yield return new WaitForSeconds(time);
		CurrentHealthPoint = CurrentHealthPoint - (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType));
	}

	//물화살 디버프 해제
	IEnumerator SlowTimeOver(float time)
	{
		yield return new WaitForSeconds(time);
		slowSpeed = 0;
	}

	//전기화살, 전기폭풍화살 디버프 해제
	IEnumerator StunTimeOver(float time)
	{
		yield return new WaitForSeconds(time);
		isStun = false;
	}

	private void OnTriggerEnter(Collider other)
	{
		//충돌한 오브젝트가 화살이었다면
		if (other.CompareTag("Arrow") == true)
		{
			Arrow arrow = other.transform.parent.parent.GetComponent<Arrow>();
			CurrentHealthPoint = CurrentHealthPoint - (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType)); //화살의 데미지를 받음

			//화살이 발사된 상태라면
			if(arrow.isShooting == true)
			{
				//화살이 불화살이었다면
				if (arrow.ElementType == WeakPointType.fire)
				{
					for (int i = 0; i < arrow.burnTime; i = i + 1)
					{
						StartCoroutine(Burn(arrow, i)); //1초에 한 번씩 데미지를 줌
					}
				}
				//화살이 물화살이었다면
				else if (arrow.ElementType == WeakPointType.water)
				{
					slowSpeed = arrow.slowSpeed; //이동 속도를 느리게 만듬
					StartCoroutine(SlowTimeOver(arrow.slowTime)); //일정 시간 후 디버프 해제
				}
				//화살이 전기화살이었다면
				else if (arrow.ElementType == WeakPointType.thunder)
				{
					isStun = true; //AI를 정지시킴
					StartCoroutine(StunTimeOver(arrow.stunTime)); //일정 시간 후 디버프 해제
				}
			}
		}
		//화살의 스킬 범위에 충돌했다면
		else if (other.CompareTag("ArrowSkill") == true)
		{
			Arrow arrow = other.transform.parent.parent.GetComponent<Arrow>();
			
			//화살이 폭발화살이었다면
			if (arrow.ElementType == WeakPointType.explosion)
			{
				CurrentHealthPoint = CurrentHealthPoint - (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType)); //화살의 데미지를 받음
			}
			//화살이 증기화살이었다면
			else if (arrow.ElementType == WeakPointType.steam)
			{
				CurrentHealthPoint = CurrentHealthPoint - (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType)); //화살의 데미지를 받음
				transform.GetComponent<Rigidbody>().AddForce((transform.position - arrow.transform.position) * 1000.0f); //스킬 범위의 중심을 기준으로 일정 거리만큼 밀쳐짐
			}
			//화살이 전기폭풍화살이었다면
			else if (arrow.ElementType == WeakPointType.lightningStorm)
			{
				CurrentHealthPoint = CurrentHealthPoint - (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType)); //화살의 데미지를 받음
				isStun = true; //AI를 정지시킴
				StartCoroutine(StunTimeOver(arrow.stunTime)); //일정 시간 후 디버프 해제
			}
		}
		//충돌한 오브젝트가 아이템이었다면
		if(other.CompareTag("Item") == true)
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null) { temp = temp.parent; }

			Item item = temp.GetComponent<Item>();

			//아이템이 미끼였다면
			if (item.itemType == ItemType.decoy)
			{
				decoy = item;
			}
			//아이템이 단검이었다면
			else if (item.itemType == ItemType.dagger)
			{
				CurrentHealthPoint = CurrentHealthPoint - item.damage; //단검의 데미지를 입음
				if (item.GetComponent<GrabableObject>().isThrowing == true) //단검이 던져진 상태였다면
				{
					Destroy(item.gameObject); //단검을 소멸시킴
				}
			}
		}
	}
}
