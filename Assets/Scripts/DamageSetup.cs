using UnityEngine;

// 좀비 생성시 사용할 셋업 데이터
[CreateAssetMenu(menuName = "Scriptable/DamageSetup", fileName = "Damage Setup")]
public class DamageSetup : ScriptableObject
{
	//normal
	public float normalAndNormalDamage = 0.0f;
	public float normalAndFireDamage = 0.0f;
	public float normalAndWaterDamage = 0.0f;
	public float normalAndThunderDamage = 0.0f;
	//fire
	public float fireAndNormalDamage = 0.0f;
	public float fireAndFireDamage = 0.0f;
	public float fireAndWaterDamage = 0.0f;
	public float fireAndThunderDamage = 0.0f;
	//water
	public float waterAndNormalDamage = 0.0f;
	public float waterAndFireDamage = 0.0f;
	public float waterAndWaterDamage = 0.0f;
	public float waterAndThunderDamage = 0.0f;
	//thunder
	public float thunderAndNormalDamage = 0.0f;
	public float thunderAndFireDamage = 0.0f;
	public float thunderAndWaterDamage = 0.0f;
	public float thunderAndThunderDamage = 0.0f;
}