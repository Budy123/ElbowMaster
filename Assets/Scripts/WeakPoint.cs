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
	private int BurnCount = 0;
	private int SlowCount = 0;
	private int StunCount = 0;

	public float WeakPointSystem(WeakPointType weakType, WeakPointType elementType)
	{
		float multiplyDamage = 1.0f;
		if (isCriticalPoint == true)
		{
			multiplyDamage = 2.0f;
		}

		//normal
		if (weakType == WeakPointType.normal && elementType == WeakPointType.normal)
		{
			multiplyDamage = damageSetup.normalAndNormalDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.normal && elementType == WeakPointType.fire)
		{
			multiplyDamage = damageSetup.normalAndFireDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.normal && elementType == WeakPointType.water)
		{
			multiplyDamage = damageSetup.normalAndWaterDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.normal && elementType == WeakPointType.thunder)
		{
			multiplyDamage = damageSetup.normalAndThunderDamage * multiplyDamage;
		}
		//fire
		else if (weakType == WeakPointType.fire && elementType == WeakPointType.normal)
		{
			multiplyDamage = damageSetup.fireAndNormalDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.fire && elementType == WeakPointType.fire)
		{
			multiplyDamage = damageSetup.fireAndFireDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.fire && elementType == WeakPointType.water)
		{
			multiplyDamage = damageSetup.fireAndWaterDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.fire && elementType == WeakPointType.thunder)
		{
			multiplyDamage = damageSetup.fireAndThunderDamage * multiplyDamage;
		}
		//water
		else if (weakType == WeakPointType.water && elementType == WeakPointType.normal)
		{
			multiplyDamage = damageSetup.waterAndNormalDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.water && elementType == WeakPointType.fire)
		{
			multiplyDamage = damageSetup.waterAndFireDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.water && elementType == WeakPointType.water)
		{
			multiplyDamage = damageSetup.waterAndWaterDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.water && elementType == WeakPointType.thunder)
		{
			multiplyDamage = damageSetup.waterAndThunderDamage * multiplyDamage;
		}
		//thunder
		else if (weakType == WeakPointType.thunder && elementType == WeakPointType.normal)
		{
			multiplyDamage = damageSetup.thunderAndNormalDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.thunder && elementType == WeakPointType.fire)
		{
			multiplyDamage = damageSetup.thunderAndFireDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.thunder && elementType == WeakPointType.water)
		{
			multiplyDamage = damageSetup.thunderAndWaterDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.thunder && elementType == WeakPointType.thunder)
		{
			multiplyDamage = damageSetup.thunderAndThunderDamage * multiplyDamage;
		}
		//default
		else
		{
			multiplyDamage = damageSetup.defaultDamage * multiplyDamage;
		}

		return multiplyDamage;
	}

	public void Burn()
	{
		Enemy parentObject = transform.parent.GetComponent<Enemy>();
		parentObject.currentHealth = parentObject.currentHealth - (50 * WeakPointSystem(weakPointType, WeakPointType.fire));
		
		if (parentObject.currentHealth < 0.0f)
		{
			parentObject.currentHealth = 0.0f;
			Destroy(parentObject.gameObject);
		}

		if (BurnCount < 5)
		{
			BurnCount = BurnCount + 1;
			Invoke("Burn", 1.0f);
		}
	}

	public void Slow()
	{
	}

	public void Stun()
	{

	}

	//private void OnTriggerEnter(Collider other)
	//{
	//	if (other.CompareTag("Arrow") == true)
	//	{
	//		Enemy parentObject = transform.parent.GetComponent<Enemy>();
	//		parentObject.currentHealth = parentObject.currentHealth - (50 * WeakPointSystem(weakPointType, other.transform.parent.parent.GetComponent<Arrow>().ElementType));
	//		
	//		if (parentObject.currentHealth < 0.0f)
	//		{
	//			parentObject.currentHealth = 0.0f;
	//			Destroy(parentObject.gameObject);
	//		}
	//	}
	//}
}
