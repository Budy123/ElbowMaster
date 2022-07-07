using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WeakPoint : MonoBehaviour
{
	[SerializeField]
	public WeakPointType weakPointType = WeakPointType.normal;
	[SerializeField]
	public bool isCriticalPoint = false;
	[HideInInspector]
	public DamageSetup damageSetup;

	private float WeakPointSystem(WeakPointType weakType, WeakPointType elementType)
	{
		float multiplyDamage = 1.0f;
		if (isCriticalPoint == true)
		{
			multiplyDamage = 2.0f;
		}

		if (weakType == WeakPointType.normal && elementType == WeakPointType.normal)
		{
			multiplyDamage = damageSetup.normalAndNormalDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.normal && elementType == WeakPointType.fire)
		{
			multiplyDamage = damageSetup.normalAndFireDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.normal && elementType == WeakPointType.ice)
		{
			multiplyDamage = damageSetup.normalAndIceDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.ice && elementType == WeakPointType.normal)
		{
			multiplyDamage = damageSetup.iceAndNormalDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.ice && elementType == WeakPointType.fire)
		{
			multiplyDamage = damageSetup.iceAndFireDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.ice && elementType == WeakPointType.ice)
		{
			multiplyDamage = damageSetup.iceAndIceDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.fire && elementType == WeakPointType.normal)
		{
			multiplyDamage = damageSetup.fireAndNormalDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.fire && elementType == WeakPointType.fire)
		{
			multiplyDamage = damageSetup.fireAndFireDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.fire && elementType == WeakPointType.ice)
		{
			multiplyDamage = damageSetup.fireAndIceDamage * multiplyDamage;
		}

		return multiplyDamage;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Finish") == true)
		{
			Enemy parentObject = transform.parent.GetComponent<Enemy>();
			parentObject.currentHealth = parentObject.currentHealth - (50 * WeakPointSystem(weakPointType, other.GetComponent<Arrow>().ElementType));

			if (parentObject.currentHealth < 0.0f)
			{
				parentObject.currentHealth = 0.0f;
				Destroy(parentObject.gameObject);
			}
		}
	}
}
