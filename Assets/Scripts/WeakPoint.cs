using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeakPoint : MonoBehaviour
{
	public WeakPointType weakPointType = WeakPointType.normal;
	public DamageSetup damageSetup;
	public int criticalDamage;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Arrow") == true)
		{
			Arrow arrow = other.transform.parent.parent.GetComponent<Arrow>();

			Transform enemy = transform.parent;
			while (enemy.parent != null)
			{
				enemy = enemy.parent;
			}


			enemy.GetComponent<Enemy>().CurrentHealthPoint = enemy.GetComponent<Enemy>().CurrentHealthPoint - (criticalDamage * arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType));

			if (enemy.GetComponent<Enemy>().CurrentHealthPoint <= 0)
			{
				Destroy(enemy);
			}
		}
	}
}
