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
	//special
	public float explosionDamage = 1;
	public float steamDamage = 1;
	public float lightningStormDamage = 1;
	//default
	public float defaultDamage = 1;

	[System.Serializable]
	public class MatchDamageConf
    {
		[System.Serializable]
		public struct WeakFactor
        {
			public WeakPointType preyer;
			public float factor;
        }
		public WeakPointType attacker;
		public WeakFactor[] factors;
    }
	public MatchDamageConf[] typeMD;

	public float WeakPointSystem(WeakPointType weakType, WeakPointType elementType)
	{
		float multiplyDamage = 1;

		int attackerIndex = 0;
		bool isExist = false;
		for (attackerIndex = 0; attackerIndex < typeMD.Length; attackerIndex++)
        {
            if (typeMD[attackerIndex].attacker.Equals(elementType))
            {
				isExist = true;
				break;
            }
        }

        if (isExist)
        {
			for (int preyerIndex = 0; preyerIndex < typeMD[attackerIndex].factors.Length; preyerIndex++)
			{
				if (typeMD[attackerIndex].factors[preyerIndex].preyer.Equals(weakType))
				{
					multiplyDamage *= typeMD[attackerIndex].factors[preyerIndex].factor;
					break;
				}
			}
		}
        else
        {
			// special
			if (elementType.Equals(WeakPointType.explosion))
			{
				multiplyDamage = explosionDamage * multiplyDamage;
			}
			else if (elementType.Equals(WeakPointType.steam))
			{
				multiplyDamage = steamDamage * multiplyDamage;
			}
			else if (elementType.Equals(WeakPointType.lightningStorm))
			{
				multiplyDamage = lightningStormDamage * multiplyDamage;
			}
			//default
			else
			{
				multiplyDamage = defaultDamage * multiplyDamage;
			}
		}
		

		return multiplyDamage;
	}
}

