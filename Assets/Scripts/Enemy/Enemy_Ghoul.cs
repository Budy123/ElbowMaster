using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Ghoul : Enemy
{ 
    public List<SoundManager.SoundData> monsterGhoulRage;
    public List<SoundManager.SoundData> monsterGhoulRageIdle;

    public float runDistance = 10.0f;
    public float runSpeed = 3.75f;

    protected readonly EnemyRunState runState = new EnemyRunState();
    public EnemyRunState RunState { get { return runState; } }

    protected readonly EnemyRageState rageState = new EnemyRageState();
    public EnemyRageState RageState { get { return rageState; } }

    [SerializeField] private Animation ghoulAnim;

    public bool isRaged;

    protected override void Awake()
    {
        base.Awake();
        attackState = new Enemy_Ghoul_AttackState();
        walkState = new Enemy_Ghoul_WalkState();
        stunState = new Enemy_Ghoul_StunState();
    }

    protected override void ChangeAnimation(EnemyStateBase curState, EnemyStateBase nextState)
    {
        string curParam = GetStateParameterName(curState);
        string nextParam = GetStateParameterName(nextState);

        if (!curParam.Equals(""))
            ghoulAnim.Stop(curParam);
        if (!nextParam.Equals(""))
            ghoulAnim.Play(nextParam);
    }

    public override float GetSpeed()
    {
        return currentState.Equals(runState) ? base.GetSpeed() * runSpeed : base.GetSpeed();
    }

    protected override string GetStateParameterName(EnemyStateBase state)
    {
        string parameterName = "";
        if (state.Equals(WalkState))
            parameterName = "Walk";
        else if (state.Equals(AttackState))
            parameterName = "Attack1";
        else if (state.Equals(DeadState))
            parameterName = "Death";
        else if (state.Equals(runState))
            parameterName = "Run";

        return parameterName;
        
    }

    public bool IsInRunRange() { return GetTargetDistance() <= runDistance; }
    public bool IsNotMaxHP() { return CurrentHealthPoint < maxHealthPoint; }
}
