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

			Transform temp = transform.parent;
			while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }

			Enemy enemy = temp.GetComponent<Enemy>();
			enemy.CurrentHealthPoint = enemy.CurrentHealthPoint - (int)(criticalDamage * arrow.damage * damageSetup.WeakPointSystem(weakPointType, arrow.ElementType));
		}
	}
}