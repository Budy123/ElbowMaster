using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Ghoul_AttackState : EnemyAttackState
{
    public override void Update(Enemy enemy)
    {
        base.Update(enemy);
        Enemy_Ghoul _enemy = enemy as Enemy_Ghoul;
        if (_enemy != null)
        {
            if (_enemy.isRaged)
            {
                _enemy.ChangeState(_enemy.runState);
            }
            else
            {
                if (_enemy.IsInRunRange() || _enemy.IsNotMaxHP())
                {
                    _enemy.ChangeState(_enemy.rageState);
                    _enemy.isRaged = true;
                }
            }
        }
    }
}
