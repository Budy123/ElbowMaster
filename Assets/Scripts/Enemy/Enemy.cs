using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
	// Enemy State
	protected EnemyStateBase currentState;
	public EnemyStateBase CurrentState { get { return currentState; } }
    protected EnemyStateBase prevState;
    public EnemyStateBase PrevState { get { return prevState; } }

    public readonly EnemyWalkState walkState = new EnemyWalkState();
	public readonly EnemyAttackState attackState = new EnemyAttackState();
    public readonly EnemyDeadState deadState = new EnemyDeadState();
    public readonly EnemyIdleState idleState = new EnemyIdleState();
    public readonly EnemyStunState stunState = new EnemyStunState();
    public readonly EnemyHitState hitState = new EnemyHitState();
    public readonly EnemyRunState runState = new EnemyRunState();
    public readonly EnemyRageState rageState = new EnemyRageState();

    // Enemy Status
    [SerializeField] private int maxHealthPoint = 100;
    public int CurrentHealthPoint
    {
        get { return currentHealthPoint; }
        set
        {
            currentHealthPoint = Mathf.Clamp(value, 0, maxHealthPoint);
        }
    }
    [SerializeField] private int currentHealthPoint;
	public float walkSpeed = 0.3f;
	[HideInInspector] public float slowSpeed = 0;
    public WeakPointType weakPointType;
    public int damage = 1;

    // Distance
    public float attackDistance = 1.0f;
	public float minimumDistance = 0.5f;
    //public float transDealy = 0.1f;

    // Time
    [SerializeField] private float decayTime = 0.5f;

    // reference
    private Animator anim;
    private Rigidbody rb;
    public Transform hpBarGauge; //HP바 게이지 이미지
    [SerializeField] private Transform hpBarBackground; //HP바 배경 이미지
    private Transform player;
    public Transform target;
    [HideInInspector] public EnemySpawner spawner;
    [HideInInspector] public EnemySpawner.EnemyType type;
    public DamageSetup damageSetup;
    private Item decoy
    {
        get
        {
            if (decoy != null && !decoy.gameObject.activeSelf)
                decoy = null;
            return decoy;
        }
        set
        {
            decoy = value;
        }
    }
    [SerializeField] private GameObject damageTextPrefab;
    public GameObject[] attackCollider;

    private void Awake()
    {
        anim = transform.GetChild(0).GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
		currentState = idleState;
    }

    private void Start()
    {
        player = GameManager.instance.controlManager.FindDevice(DeviceType.HMD).transform;

        ChangeState(idleState);
	}

    private void OnEnable()
    {
        hpBarBackground.gameObject.SetActive(false);
		currentHealthPoint = maxHealthPoint;

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        slowSpeed = 0;

        decoy = null;

        ChangeState(idleState);
    }

    // 기능
    public void ChangeState(EnemyStateBase state)
    {
        currentState.End(this);
        prevState = currentState;
        currentState = state;
        ChangeAnimation(prevState, currentState);
        currentState.Begin(this);
    }

    /// <summary>
    /// FSM에 따라 애니메이터 파라미터 이름을 반환하는 함수
    /// </summary>
    /// <param name="state">반환할 FSM 상태</param>
    /// <returns>파라미터 이름</returns>
    protected virtual string GetStateParameterName(EnemyStateBase state)
    {
        string parameterName = "";
        if (state.Equals(walkState))
            parameterName = "isWalk";
        else if (state.Equals(attackState))
            parameterName = "isAttack";
        else if (state.Equals(deadState))
            parameterName = "isDead";


        return parameterName;
    }

    /// <summary>
    /// 애니메이션 전환 함수
    /// </summary>
    /// <param name="curState">현재 상태</param>
    /// <param name="nextState">바뀔 상태</param>
    protected virtual void ChangeAnimation(EnemyStateBase curState, EnemyStateBase nextState)
    {
        string curParam = GetStateParameterName(curState);
        string nextParam = GetStateParameterName(nextState);

        if (!curParam.Equals(""))
            anim.SetBool(curParam, false);
        if (!nextParam.Equals(""))
            anim.SetBool(nextParam, true);
        anim.SetFloat("MoveSpeed", GetSpeed());
    }

    public void SetHPUI()
    {
        float hpRatio = (float)currentHealthPoint / maxHealthPoint;
        Vector3 hmdPos = GameManager.instance.controlManager.FindDevice(DeviceType.HMD).transform.position;

        hpBarBackground.gameObject.SetActive(true);

        hpBarGauge.localScale = new Vector3(hpRatio, hpBarGauge.localScale.y, hpBarGauge.localScale.z);
        hpBarGauge.localPosition = new Vector3(hpRatio * 0.5f - 0.5f, hpBarGauge.localPosition.y, hpBarGauge.localPosition.z);
        hpBarBackground.rotation = Quaternion.LookRotation(hpBarBackground.position - hmdPos);
    }

    public void SetTarget()
    {
        target = decoy != null ? decoy.transform : player;
    }

    public void MoveToTarget(bool walkIsForward = true)
    {
        // 목표 설정
        SetTarget();

        // 속도 및 이동 방향 설정
        float speed = GetSpeed();
        Vector3 movePos = Vector3.forward * speed * Time.deltaTime;
        movePos = walkIsForward ? movePos : -movePos;

        // 방향 설정
        Vector3 noYTargetVec = new Vector3(target.position.x, transform.position.y, target.position.z);
        transform.LookAt(noYTargetVec);

        transform.Translate(movePos);

        // run 고려
       /* // 플레이어와의 거리가 너무 가깝다면
        if (IsMinimumDistance())
        {
            //enemy.moveSpeed *= enemy.runSpeed;
            transform.Translate(movePos);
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

            transform.Translate(movePos);
        }*/
    }

    public void HitDamage(int damage, Vector3 hitPos)
    {
        CurrentHealthPoint -= damage; // 화살의 데미지를 받음
        Instantiate(damageTextPrefab, hitPos, Quaternion.identity).GetComponent<DisplayDamage>().Text = damage.ToString();
    }

    public void ProcHitArrow(Arrow arrow)
    {
        switch (arrow.ElementType)
        {
            case WeakPointType.fire:
                StartCoroutine(Burn(arrow, 1, arrow.burnTime));
                break;
            case WeakPointType.water:
                StartCoroutine(SlowTimeOver(arrow.slowSpeed, arrow.slowTime)); //일정 시간 후 디버프 해제
                break;
            case WeakPointType.thunder:
            case WeakPointType.lightningStorm:
                StartCoroutine(StunTimeOver(arrow.stunTime)); //일정 시간 후 디버프 해제
                break;
            case WeakPointType.steam:
                rb.AddForce((transform.position - arrow.transform.position).normalized * 50f, ForceMode.Acceleration);
                break;
        }
    }

    public void ProcHitItem(Item item, Vector3 hitPos)
    {
        GrabableObject go = item.GetComponent<GrabableObject>();

        switch (item.itemType)
        {
            case ItemType.dagger:
                if (go.isThrowing)
                {
                    decoy = item;
                }
                break;
            case ItemType.decoy:
                HitDamage(item.damage, hitPos);

                if (go.isThrowing) //단검이 던져진 상태였다면
                {
                    item.RemoveItem(item.gameObject); //단검을 소멸시킴
                }
                else
                {
                    item.RemoveItem(item.gameObject, 1.0f);
                }
                break;
        }
    }

    // Getter
    public virtual float GetSpeed()
    {
        float slow = slowSpeed.Equals(0) ? 1 : slowSpeed;
        return walkSpeed * slow;
    }
    public bool IsAlive() { return CurrentHealthPoint > 0; }
    public float GetTargetDistance() 
    {
        Vector3 enemyVec = new Vector3(transform.position.x, 0, transform.position.z);
        Vector3 targetVec = new Vector3(target.position.x, 0, target.position.z);
        return (enemyVec - targetVec).magnitude; 
    }
    public bool IsMinimumDistance() { return GetTargetDistance() < minimumDistance; }
    public bool IsInAttackRange() { return GetTargetDistance() <= attackDistance; }

    // Action
    public void AnimationEnded()
    {
        spawner.DeadEnemy(type, gameObject, decayTime);
    }

    private void Update()
    {
        currentState.Update(this);

        // 폭발에 날아가는 모양을 자연스럽게 하기 위한 임시방편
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
    
    //불화살 데미지
    IEnumerator Burn(Arrow arrow, float loopTime, float burnTime)
    {
        float flowTime = 0;
        while(flowTime < burnTime)
        {
            HitDamage((int)(arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType)), arrow.transform.position);
            yield return new WaitForSeconds(loopTime);
            flowTime += loopTime;
        }
    }

    //물화살 디버프 해제
    IEnumerator SlowTimeOver(float _slowSpeed, float _time)
    {
        slowSpeed = _slowSpeed;
        yield return new WaitForSeconds(_time);
        slowSpeed = 0;
    }

    //전기화살, 전기폭풍화살 디버프 해제
    IEnumerator StunTimeOver(float time)
    {
        ChangeState(stunState);
        yield return new WaitForSeconds(time);
        ChangeState(prevState);
    }

    private void OnTriggerEnter(Collider other)
    {
        currentState.OnTriggerEnter(this, other);
    }
}
