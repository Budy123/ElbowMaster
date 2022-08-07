using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyStateBase
{
    public abstract void Begin(Enemy enemy);
    public abstract void End(Enemy enemy);
    public abstract void OnTriggerEnter(Enemy enemy, Collider coll);
    public abstract void OnTriggerExit(Enemy enemy, Collider coll);
    public abstract void Update(Enemy enemy);
}
