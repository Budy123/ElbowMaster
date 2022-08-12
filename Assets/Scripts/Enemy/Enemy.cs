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

    // Enemy Status
    [SerializeField] protected int maxHealthPoint = 100;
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
    public float decayTime = 0.5f;

    // reference
    [SerializeField] private Animator anim;
    private Rigidbody rb;
    public Transform hpBarGauge; //HP바 게이지 이미지
    [SerializeField] private Transform hpBarBackground; //HP바 배경 이미지
    private Transform player;
    [HideInInspector] public Player playerScript;
    public Transform target;
    [HideInInspector] public EnemySpawner spawner;
    [HideInInspector] public EnemySpawner.EnemyType type;
    public DamageSetup damageSetup;
    public Item Decoy
    {
        get
        {
            return decoy;
        }
        set
        {
            decoy = value;
            SetTarget();
        }
    }
    private Item decoy;
    [SerializeField] private GameObject damageTextPrefab;
    public GameObject[] attackCollider;
    [HideInInspector] public GameObject collisionObject;

    // sound
    public struct EnemySound
    {
        public SoundManager.SoundData sd;
        public EnemySpawner.EnemyType type;
    }
    public List<SoundManager.SoundData> enemyWalk;
    //private Dictionary<EnemySpawner.EnemyType, SoundManager.SoundData> enemyWalkSD = new Dictionary<EnemySpawner.EnemyType, SoundManager.SoundData>();

    private void Awake()
    {
        anim = transform.GetChild(0).GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
		currentState = idleState;

        /*for (int i = 0; i < enemyWalk.Length; i++)
        {
            enemyWalkSD.Add(enemyWalk[i].type, SoundManager.Instance.ClipToSD(enemyWalk[i].clip, 1, true, true));
        }*/
    }

    private void Start()
    {
        player = GameManager.instance.controlManager.FindDevice(DeviceType.HMD).transform;
        playerScript = player.parent.parent.parent.GetComponent<Player>();

        ChangeState(idleState);
	}

    private void OnEnable()
    {
        hpBarBackground.gameObject.SetActive(false);
		currentHealthPoint = maxHealthPoint;

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        slowSpeed = 0;

        Decoy = null;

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
        Vector3 hmdPos = player.transform.position;

        hpBarBackground.gameObject.SetActive(true);

        hpBarGauge.localScale = new Vector3(hpRatio, hpBarGauge.localScale.y, hpBarGauge.localScale.z);
        hpBarGauge.localPosition = new Vector3(hpRatio * 0.5f - 0.5f, hpBarGauge.localPosition.y, hpBarGauge.localPosition.z);
        hpBarBackground.rotation = Quaternion.LookRotation(hpBarBackground.position - hmdPos);
    }

    public void SetTarget()
    {
        target = Decoy != null ? Decoy.transform : player;
    }

    public void MoveToTarget(bool walkIsForward = true)
    {
        // 속도 및 이동 방향 설정
        float speed = GetSpeed();
        Vector3 movePos = Vector3.forward * speed * Time.deltaTime;
        movePos = walkIsForward ? movePos : -movePos;

        SetDirectionToTarget();

        transform.Translate(movePos);
    }

    public void SetDirectionToTarget()
    {
        // 방향 설정
        Vector3 noYTargetVec = new Vector3(target.position.x, transform.position.y, target.position.z);
        transform.LookAt(noYTargetVec);
    }

    public void HitDamage(int damage, Vector3 hitPos)
    {
        CurrentHealthPoint -= damage; // 데미지를 받음
        SetHPUI();
        Instantiate(damageTextPrefab, hitPos, Quaternion.identity).GetComponent<DisplayDamage>().Text = damage.ToString();
    }

    public void ProcHitArrow(Arrow arrow, string tag)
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
                float pow = 20f;
                Vector3 vec = transform.position - arrow.transform.position;
                if(tag.Equals("Arrow"))
                    rb.AddForce(-transform.forward * pow, ForceMode.Impulse);
                else
                    rb.AddForce(vec.normalized * (pow / vec.magnitude), ForceMode.Impulse);
                break;
        }
        collisionObject = arrow.gameObject;
    }

    public void ProcHitItem(Item item, Vector3 hitPos)
    {
        GrabableObject go = item.GetComponent<GrabableObject>();

        switch (item.itemType)
        {
            case ItemType.decoy:
                if (go.isThrowing)
                {
                    Decoy = item;
                }
                break;
            case ItemType.dagger:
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
   /* public void AnimationEnded()
    {
        spawner.DeadEnemy(type, gameObject, decayTime);
    }*/

    private void Update()
    {
        currentState.Update(this);

        if (Decoy != null && !Decoy.gameObject.activeSelf)
            Decoy = null;
    }
    
    //불화살 데미지
    IEnumerator Burn(Arrow arrow, float loopTime, float burnTime)
    {
        float flowTime = 0;
        while(flowTime < burnTime)
        {
            HitDamage((int)(arrow.damage * arrow.burnDamageConf * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType)), transform.position);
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
        ChangeState(idleState);
    }

    private void OnTriggerEnter(Collider other)
    {
        currentState.OnTriggerEnter(this, other);
    }
}
