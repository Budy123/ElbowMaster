using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHitState : EnemyStateBase
{
    public override void Begin(Enemy enemy)
    {
        
    }

    public override void End(Enemy enemy)
    {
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
