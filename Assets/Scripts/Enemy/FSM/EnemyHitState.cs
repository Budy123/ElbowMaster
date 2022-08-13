using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHitState : EnemyStateBase
{
    private string soundKey;
    public override void Begin(Enemy enemy)
    {
        soundKey = SoundManager.Instance.RandomCyclePlay(enemy.monsterZombieHurt, new SoundManager.Range<float>(0.5f, 1f), true);
    }

    public override void End(Enemy enemy)
    {
        SoundManager.Instance.RandomCycleStop(soundKey);
    }

    public override void OnTriggerEnter(Enemy enemy, Collider coll)
    {
        
    }

    public override void OnTriggerExit(Enemy enemy, Collider coll)
    {
    }

    public override void Update(Enemy enemy)
    {
        if(enemy.IsAlive())
        {
            enemy.ChangeState(enemy.PrevState);
        }
        else
        {
            enemy.ChangeState(enemy.deadState);
        }
    }
}
