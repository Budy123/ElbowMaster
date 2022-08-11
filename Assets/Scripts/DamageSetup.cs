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
		public struct WeakFactor //피격자
        {
			public WeakPointType preyer; //피격자의 속성
			public float factor; //피격자가 입는 데미지의 배수
        }
		public WeakPointType attacker; //공격자가 가질 수 있는 속성
		public WeakFactor[] factors; //피격자의 속성과 데미지 배수들을 저장한 배열
    }
	public MatchDamageConf[] typeMD; //공격자와 피격자의 상성을 저장한 배열

	public float WeakPointSystem(WeakPointType weakType, WeakPointType elementType) //데미지 배수 계산 시스템
	{
		DebugLogs.GameLog(weakType.ToString() + elementType.ToString());
		float multiplyDamage = 1;

		int attackerIndex = 0;
		bool isExist = false;
		for (attackerIndex = 0; attackerIndex < typeMD.Length; attackerIndex++) //공격자와 피격자의 상성을 저장한 배열의 길이만큼 반복
		{
            if (typeMD[attackerIndex].attacker.Equals(elementType))//상성 배열에 화살의 속성이 있는지 검사
			{
				isExist = true;
				break;
            }
        }

        if (isExist)//상성 배열에 화살의 속성이 있다면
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
		else//상성 배열에 화살의 속성이 없다면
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

		return multiplyDamage; //해당하는 데미지 배수를 반환
	}
}

