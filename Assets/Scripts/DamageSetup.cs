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
	public int normalAndNormalDamage = 1;
	public int normalAndFireDamage = 1;
	public int normalAndWaterDamage = 1;
	public int normalAndThunderDamage = 1;
	//fire
	public int fireAndNormalDamage = 1;
	public int fireAndFireDamage = 1;
	public int fireAndWaterDamage = 1;
	public int fireAndThunderDamage = 1;
	//water
	public int waterAndNormalDamage = 1;
	public int waterAndFireDamage = 1;
	public int waterAndWaterDamage = 1;
	public int waterAndThunderDamage = 1;
	//thunder
	public int thunderAndNormalDamage = 1;
	public int thunderAndFireDamage = 1;
	public int thunderAndWaterDamage = 1;
	public int thunderAndThunderDamage = 1;
	//default
	public int defaultDamage = 1;

	public int WeakPointSystem(WeakPointType weakType, WeakPointType elementType)
	{
		int multiplyDamage = 1;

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
		//default
		else
		{
			multiplyDamage = defaultDamage * multiplyDamage;
		}

		return multiplyDamage;
	}
}

