using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRageState : EnemyStateBase
{
    public override void Begin(Enemy enemy)
    {
        SoundManager.Instance.Play(((Enemy_Ghoul)enemy).monsterGhoulRage[0]);
        Enemy_Ghoul _enemy = enemy as Enemy_Ghoul;
        if (_enemy == null)
            DebugLogs.GameError("Enemy is not Ghoul");
        else
            _enemy.ChangeState(_enemy.RunState);
    }

    public override void End(Enemy enemy)
    {
    }

    public override void OnTriggerEnter(Enemy enemy, Collider coll)
    {
        //충돌한 오브젝트가 화살이었다면
        if (coll.CompareTag("Arrow") || coll.CompareTag("ArrowSkill") || coll.CompareTag("Item"))
        {
            Transform obj = coll.CompareTag("ArrowSkill") ? coll.transform.parent : coll.transform;
            enemy.ChangeState(enemy.HitState);
            if (coll.CompareTag("Item"))
            {
                Item item = obj.GetComponent<Item>();
                if (item == null)
                    item = obj.parent.GetComponent<Item>();
                enemy.ProcHitItem(item, enemy.transform.position);
            }
            else
            {
                Arrow arrow = obj.GetComponent<Arrow>();

                //화살이 발사된 상태라면
                if (arrow.IsShooting)
                {
                    if (enemy.collisionObject == null || !enemy.collisionObject.Equals(arrow.gameObject))
                    {
                        enemy.HitDamage
                        ((int)(arrow.damage * enemy.damageSetup.WeakPointSystem(enemy.weakPointType, arrow.ElementType)),
                        arrow.transform.position);

                        enemy.ProcHitArrow(arrow, coll.tag);

                        arrow.ModelActive(false);
                    } 
                }
            }
        }
    }

    public override void OnTriggerExit(Enemy enemy, Collider coll)
    {
    }

    public override void Update(Enemy enemy)
    {
    }
}
