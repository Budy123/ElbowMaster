using UnityEngine;

// 좀비 생성시 사용할 셋업 데이터
[CreateAssetMenu(menuName = "Scriptable/DamageSetup", fileName = "Damage Setup")]
public class DamageSetup : ScriptableObject
{
	//normal
	public float normalAndNormalDamage = 1.0f;
	public float normalAndFireDamage = 1.0f;
	public float normalAndWaterDamage = 1.0f;
	public float normalAndThunderDamage = 1.0f;
	//fire
	public float fireAndNormalDamage = 1.0f;
	public float fireAndFireDamage = 1.0f;
	public float fireAndWaterDamage = 1.0f;
	public float fireAndThunderDamage = 1.0f;
	//water
	public float waterAndNormalDamage = 1.0f;
	public float waterAndFireDamage = 1.0f;
	public float waterAndWaterDamage = 1.0f;
	public float waterAndThunderDamage = 1.0f;
	//thunder
	public float thunderAndNormalDamage = 1.0f;
	public float thunderAndFireDamage = 1.0f;
	public float thunderAndWaterDamage = 1.0f;
	public float thunderAndThunderDamage = 1.0f;
	//default
	public float defaultDamage = 1.0f;
}