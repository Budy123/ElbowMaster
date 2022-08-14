using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDeadState : EnemyStateBase
{
    public override void Begin(Enemy enemy)
    {
        SoundManager.Instance.MGEPlay(enemy.deadSoundKey);
        enemy.spawner.DeadEnemy(enemy.type, enemy.gameObject, enemy.decayTime);
        enemy.playerScript.CurrentMoney += enemy.gold;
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
    }
}
