using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackState : EnemyStateBase
{
    public override void Begin(Enemy enemy)
    {
        for (int i = 0; i < enemy.attackCollider.Length; i = i + 1) { enemy.attackCollider[i].tag = "EnemyAttack"; }
    }

    public override void End(Enemy enemy)
    {
        // 공격 콜라이더 태그 변경
        for (int i = 0; i < enemy.attackCollider.Length; i = i + 1) { enemy.attackCollider[i].tag = "Enemy"; }
    }

    public override void OnTriggerEnter(Enemy enemy, Collider coll)
    {
        //충돌한 오브젝트가 아이템 오브젝트라면
        if (coll.CompareTag("Arrow") || coll.CompareTag("ArrowSkill") || coll.CompareTag("Item"))
        {
            Transform obj = coll.CompareTag("ArrowSkill") ? coll.transform.parent : coll.transform;
            enemy.ChangeState(enemy.hitState);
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
                    enemy.HitDamage
                        ((int)(arrow.damage * enemy.damageSetup.WeakPointSystem(enemy.weakPointType, arrow.ElementType)),
                        arrow.transform.position);

                    enemy.ProcHitArrow(arrow, coll.tag);

                    arrow.ModelActive(false);
                }
            }
        }
    }

    public override void OnTriggerExit(Enemy enemy, Collider coll)
    {
    }

    public override void Update(Enemy enemy)
    {
        enemy.SetDirectionToTarget();
        if (!enemy.IsInAttackRange())
        {
            enemy.ChangeState(enemy.walkState);
            return;
        }
        if (enemy.IsMinimumDistance())
        {
            enemy.MoveToTarget(false);
        }
    }
}
