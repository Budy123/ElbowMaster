using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
	public DamageSetup damageSetup;
	public WeakPointType weakPointType;
	public int maxHealthPoint = 100;
	private int currentHealthPoint;
	[HideInInspector] public EnemySpawner spawner;
	[HideInInspector] public EnemySpawner.EnemyType type;

	public bool isDied;

	public int CurrentHealthPoint
	{
		get { return currentHealthPoint; }
		set
		{
			if (value > maxHealthPoint)
			{
				currentHealthPoint = maxHealthPoint; //현재 생명력이 최대 생명력을 넘지 못하도록 만듬
			}
			else if (value <= 0 && !isDied)
			{
				currentHealthPoint = 0; //현재 생명력이 0 아래로 내려가지 않도록 만듬
				isDied = true;
				if (spawner == null) DebugLogs.GameLog("Error + " + type);
				spawner.DeadEnemy(type, gameObject);
				//Destroy(gameObject, 2.0f);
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
	public float minmumDistance = 0.5f;
	public float runDistance = 10.0f;
	//public float transDealy = 0.1f;
	private float walkAnimationSpeed;
	private bool isStun = false;
	private Item decoy = null;

	[SerializeField]
	private GameObject healthPointBar; //HP바 이미지
	[SerializeField]
	private GameObject damageTextPrefab;
	public GameObject[] attackCollider;
	//private Transform playerCharacterPosition;
	private Animator thisGameObjectAnimator;
	private Rigidbody rb;

	void Start()
	{
		walkAnimationSpeed = walkSpeed;
		thisGameObjectAnimator = transform.GetChild(0).GetComponent<Animator>();
	}

    private void OnEnable()
    {
		if (rb == null)
			rb = GetComponent<Rigidbody>();
		rb.velocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;
		CurrentHealthPoint = maxHealthPoint;
		slowSpeed = 0;
		isStun = false;
		decoy = null;
		healthPointBar.transform.parent.gameObject.SetActive(false);
		isDied = false;
	}

    private void Update()
    {
		gameObject.SetActive(true);

		if (decoy != null && !decoy.gameObject.activeSelf)
		{
			decoy = null;
		}

		if (transform.position.y > 0)
		{
			rb.freezeRotation = false;
		}
		else
		{
			rb.freezeRotation = true;
			transform.rotation = Quaternion.identity;
		}
	}

    void FixedUpdate()
	{
		healthPointBar.transform.localScale = new Vector3((float)currentHealthPoint / maxHealthPoint, healthPointBar.transform.localScale.y, healthPointBar.transform.localScale.z);
		healthPointBar.transform.localPosition = new Vector3(((float)currentHealthPoint / maxHealthPoint / 2) - 0.5f, healthPointBar.transform.localPosition.y, healthPointBar.transform.localPosition.z);
		EnemyArtificialIntelligence();
	}

	//몬스터 AI
	private void EnemyArtificialIntelligence()
	{
		float moveSpeed = walkSpeed;
		if (GameManager.instance.controlManager == null)
		{
			return;
		}
	
		if (!CurrentHealthPoint.Equals(maxHealthPoint))
		{
			healthPointBar.transform.parent.gameObject.SetActive(true);
			healthPointBar.transform.parent.rotation = Quaternion.LookRotation(healthPointBar.transform.parent.position - GameManager.instance.controlManager.FindDevice(DeviceType.HMD).transform.position);
		}

		if (!slowSpeed.Equals(0))
		{
			moveSpeed *= slowSpeed;
		}

		//몬스터의 체력이 0 보다 크다면
		if (CurrentHealthPoint > 0)
		{
			//마비 상태가 아니라면
			if (!isStun)
			{
				Transform target = GameManager.instance.controlManager.FindDevice(DeviceType.HMD).transform;
				if (decoy != null)
				{
					target = decoy.transform;
				}

				Vector3 noYTargetVec = new Vector3(target.position.x, transform.position.y, target.position.z);

				transform.LookAt(noYTargetVec);
				for (int i = 0; i < attackCollider.Length; i = i + 1) { attackCollider[i].tag = "Enemy"; }

				float distance = Vector3.Distance(noYTargetVec, transform.position);

				// 플레이어와의 거리가 너무 가깝다면
				if (distance < minmumDistance)
				{
					moveSpeed *= runSpeed;
					transform.Translate(-Vector3.forward * moveSpeed * Time.fixedDeltaTime);
					if (type == EnemySpawner.EnemyType.Normal)
					{
						thisGameObjectAnimator.SetFloat("MoveSpeed", moveSpeed / (walkAnimationSpeed * 6.25f));
						thisGameObjectAnimator.SetBool("isRun", true);
						thisGameObjectAnimator.SetBool("isWalk", false);
						thisGameObjectAnimator.SetBool("isAttack", false);
						thisGameObjectAnimator.SetBool("isDead", false);
					}
					else if (type == EnemySpawner.EnemyType.Special)
					{
						transform.GetChild(0).GetComponent<Animation>().Play("Run");
					}
				}
				//플레이어가 몬스터의 공격 범위 안에 들어와있다면
				else if (distance <= attackDistance)
				{
					if (type == EnemySpawner.EnemyType.Normal)
					{
						thisGameObjectAnimator.SetBool("isAttack", true);
						thisGameObjectAnimator.SetBool("isDead", false);
						thisGameObjectAnimator.SetBool("isWalk", false);
						thisGameObjectAnimator.SetBool("isRun", false);
					}
					else if (type == EnemySpawner.EnemyType.Special)
					{
						transform.GetChild(0).GetComponent<Animation>().Play("Attack1");
					}

					for (int i = 0; i < attackCollider.Length; i = i + 1) { attackCollider[i].tag = "EnemyAttack"; }
				}
				//플레이어가 몬스터의 공격 범위 바깥에 있다면
				else if (distance > attackDistance)
				{
					//플레이어가 달리기 범위 안에 있다면 or 몬스터가 공격을 당했다면
					if (distance <= runDistance || !CurrentHealthPoint.Equals(maxHealthPoint))
					{
						moveSpeed *= runSpeed;
						if (type == EnemySpawner.EnemyType.Normal)
						{
							thisGameObjectAnimator.SetFloat("MoveSpeed", moveSpeed / (walkAnimationSpeed * 6.25f));
							thisGameObjectAnimator.SetBool("isRun", true);
							thisGameObjectAnimator.SetBool("isWalk", false);
							thisGameObjectAnimator.SetBool("isAttack", false);
							thisGameObjectAnimator.SetBool("isDead", false);
						}
						else if (type == EnemySpawner.EnemyType.Special)
						{
							transform.GetChild(0).GetComponent<Animation>().Play("Run");
						}

					}
					//플레이어가 달리기 범위 바깥에 있다면
					else if (distance > runDistance)
					{
						if (type == EnemySpawner.EnemyType.Normal)
						{
							thisGameObjectAnimator.SetFloat("MoveSpeed", moveSpeed / walkAnimationSpeed);
							thisGameObjectAnimator.SetBool("isWalk", true);
							thisGameObjectAnimator.SetBool("isAttack", false);
							thisGameObjectAnimator.SetBool("isDead", false);
							thisGameObjectAnimator.SetBool("isRun", false);
						}
						else if (type == EnemySpawner.EnemyType.Special)
						{
							transform.GetChild(0).GetComponent<Animation>().Play("Walk");
						}
					}

					transform.Translate(Vector3.forward * moveSpeed * Time.fixedDeltaTime);
				}
			}
			//마비 상태라면
			else if (isStun)
			{
				if (type == EnemySpawner.EnemyType.Normal)
				{
					thisGameObjectAnimator.SetBool("isAttack", false);
					thisGameObjectAnimator.SetBool("isDead", false);
					thisGameObjectAnimator.SetBool("isWalk", false);
					thisGameObjectAnimator.SetBool("isRun", false);
				}
				else if (type == EnemySpawner.EnemyType.Special)
				{
					transform.GetChild(0).GetComponent<Animation>().Play("Idle");
				}
			}
		}
		//몬스터의 체력이 0보다 작거나 같다면
		else if (CurrentHealthPoint <= 0)
		{
			if (type == EnemySpawner.EnemyType.Normal)
			{
				thisGameObjectAnimator.SetBool("isDead", true);
				thisGameObjectAnimator.SetBool("isAttack", false);
				thisGameObjectAnimator.SetBool("isWalk", false);
				thisGameObjectAnimator.SetBool("isRun", false);
			}
			else if (type == EnemySpawner.EnemyType.Special)
			{
				transform.GetChild(0).GetComponent<Animation>().Play("Death");
			}
		}
	}

	//불화살 데미지
	IEnumerator Burn(Arrow arrow, float time)
	{
		yield return new WaitForSeconds(time);
		int previousHealthPoint = CurrentHealthPoint;
		CurrentHealthPoint -= (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType));
		Instantiate(damageTextPrefab, transform.position, Quaternion.identity).GetComponent<DisplayDamage>().Text = "" + (previousHealthPoint - CurrentHealthPoint);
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
		if (other.CompareTag("Arrow"))
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }
			Arrow arrow = temp.GetComponent<Arrow>();

			//화살이 발사된 상태라면
			if (arrow.IsShooting)
			{
				int previousHealthPoint = CurrentHealthPoint;
				CurrentHealthPoint -= (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType)); //화살의 데미지를 받음
				Instantiate(damageTextPrefab, other.transform.position, Quaternion.identity).GetComponent<DisplayDamage>().Text = "" + (previousHealthPoint - CurrentHealthPoint);

				//화살이 불화살이었다면
				if (arrow.ElementType.Equals(WeakPointType.fire))
				{
					for (int i = 0; i < arrow.burnTime; i = i + 1)
					{
						StartCoroutine(Burn(arrow, i)); //1초에 한 번씩 데미지를 줌
					}
				}
				//화살이 물화살이었다면
				else if (arrow.ElementType.Equals(WeakPointType.water))
				{
					slowSpeed = arrow.slowSpeed; //이동 속도를 느리게 만듬
					StartCoroutine(SlowTimeOver(arrow.slowTime)); //일정 시간 후 디버프 해제
				}
				//화살이 전기화살이었다면
				else if (arrow.ElementType.Equals(WeakPointType.thunder))
				{
					isStun = true; //AI를 정지시킴
					StartCoroutine(StunTimeOver(arrow.stunTime)); //일정 시간 후 디버프 해제
				}

				arrow.transform.GetChild(0).gameObject.SetActive(false);
			}
		}
		//화살의 스킬 범위에 충돌했다면
		else if (other.CompareTag("ArrowSkill"))
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }
			Arrow arrow = temp.GetComponent<Arrow>();

			int previousHealthPoint = CurrentHealthPoint;
			CurrentHealthPoint -= (int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType)); // 화살의 데미지를 받음
			Instantiate(damageTextPrefab, other.transform.position, Quaternion.identity).GetComponent<DisplayDamage>().Text = "" + (previousHealthPoint - CurrentHealthPoint);

			// 화살이 증기화살이었다면
			if (arrow.ElementType.Equals(WeakPointType.steam))
			{ 
				transform.GetComponent<Rigidbody>().AddForce((transform.position - arrow.transform.position).normalized * 50f, ForceMode.Acceleration); // 스킬 범위의 중심을 기준으로 일정 거리만큼 밀쳐짐
			}
			// 화살이 전기폭풍화살이었다면
			else if (arrow.ElementType.Equals(WeakPointType.lightningStorm))
			{ 
				isStun = true; //AI를 정지시킴
				StartCoroutine(StunTimeOver(arrow.stunTime)); //일정 시간 후 디버프 해제
			}
			// 폭발은 고려하지 않음
		}
		//충돌한 오브젝트가 아이템이었다면
		if(other.CompareTag("Item"))
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }
			Item item = temp.GetComponent<Item>();
			GrabableObject go = item.GetComponent<GrabableObject>();


			//아이템이 미끼였다면
			if (item.itemType.Equals(ItemType.decoy) && go.isThrowing)
			{
				decoy = item;
			}
			//아이템이 단검이었다면
			else if (item.itemType.Equals(ItemType.dagger))
			{
				CurrentHealthPoint -= item.damage; //단검의 데미지를 입음
				Instantiate(damageTextPrefab, other.transform.position, Quaternion.identity).GetComponent<DisplayDamage>().Text = "" + item.damage;
				
				if (go.isThrowing) //단검이 던져진 상태였다면
				{
					item.RemoveItem(item.gameObject); //단검을 소멸시킴
				}
				else
				{
					item.RemoveItem(item.gameObject, 1.0f);
				}
			}
		}

        
	}
}
