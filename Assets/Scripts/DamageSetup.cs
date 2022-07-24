using UnityEngine;

public enum WeakPointType
{
	normal,
	fire,
	water,
	thunder,
	explosion,
	steam,
	lightningStorm
}

// 좀비 생성시 사용할 셋업 데이터
[CreateAssetMenu(menuName = "Scriptable/DamageSetup", fileName = "Damage Setup")]
public class DamageSetup : ScriptableObject
{
	//normal
	public float normalAndNormalDamage = 1;
	public float normalAndFireDamage = 1;
	public float normalAndWaterDamage = 1;
	public float normalAndThunderDamage = 1;
	//fire
	public float fireAndNormalDamage = 1;
	public float fireAndFireDamage = 1;
	public float fireAndWaterDamage = 1;
	public float fireAndThunderDamage = 1;
	//water
	public float waterAndNormalDamage = 1;
	public float waterAndFireDamage = 1;
	public float waterAndWaterDamage = 1;
	public float waterAndThunderDamage = 1;
	//thunder
	public float thunderAndNormalDamage = 1;
	public float thunderAndFireDamage = 1;
	public float thunderAndWaterDamage = 1;
	public float thunderAndThunderDamage = 1;
	//special
	public float explosionDamage = 1;
	public float steamDamage = 1;
	public float lightningStormDamage = 1;
	//default
	public float defaultDamage = 1;

	public float WeakPointSystem(WeakPointType weakType, WeakPointType elementType)
	{
		float multiplyDamage = 1;

		//normal
		if (weakType == WeakPointType.normal && elementType == WeakPointType.normal)
		{
			multiplyDamage = normalAndNormalDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.normal && elementType == WeakPointType.fire)
		{
			multiplyDamage = normalAndFireDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.normal && elementType == WeakPointType.water)
		{
			multiplyDamage = normalAndWaterDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.normal && elementType == WeakPointType.thunder)
		{
			multiplyDamage = normalAndThunderDamage * multiplyDamage;
		}
		//fire
		else if (weakType == WeakPointType.fire && elementType == WeakPointType.normal)
		{
			multiplyDamage = fireAndNormalDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.fire && elementType == WeakPointType.fire)
		{
			multiplyDamage = fireAndFireDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.fire && elementType == WeakPointType.water)
		{
			multiplyDamage = fireAndWaterDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.fire && elementType == WeakPointType.thunder)
		{
			multiplyDamage = fireAndThunderDamage * multiplyDamage;
		}
		//water
		else if (weakType == WeakPointType.water && elementType == WeakPointType.normal)
		{
			multiplyDamage = waterAndNormalDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.water && elementType == WeakPointType.fire)
		{
			multiplyDamage = waterAndFireDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.water && elementType == WeakPointType.water)
		{
			multiplyDamage = waterAndWaterDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.water && elementType == WeakPointType.thunder)
		{
			multiplyDamage = waterAndThunderDamage * multiplyDamage;
		}
		//thunder
		else if (weakType == WeakPointType.thunder && elementType == WeakPointType.normal)
		{
			multiplyDamage = thunderAndNormalDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.thunder && elementType == WeakPointType.fire)
		{
			multiplyDamage = thunderAndFireDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.thunder && elementType == WeakPointType.water)
		{
			multiplyDamage = thunderAndWaterDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.thunder && elementType == WeakPointType.thunder)
		{
			multiplyDamage = thunderAndThunderDamage * multiplyDamage;
		}
		//special
		else if (weakType == WeakPointType.explosion || elementType == WeakPointType.explosion)
		{
			multiplyDamage = explosionDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.steam || elementType == WeakPointType.steam)
		{
			multiplyDamage = steamDamage * multiplyDamage;
		}
		else if (weakType == WeakPointType.lightningStorm || elementType == WeakPointType.lightningStorm)
		{
			multiplyDamage = lightningStormDamage * multiplyDamage;
		}
		//default
		else
		{
			multiplyDamage = defaultDamage * multiplyDamage;
		}

		return multiplyDamage;
	}
}

