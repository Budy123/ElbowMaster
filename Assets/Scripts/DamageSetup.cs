using UnityEngine;

// 좀비 생성시 사용할 셋업 데이터
[CreateAssetMenu(menuName = "Scriptable/DamageSetup", fileName = "Damage Setup")]
public class DamageSetup : ScriptableObject
{
	public float normalAndNormalDamage = 0.0f;
	public float normalAndFireDamage = 0.0f;
	public float normalAndIceDamage = 0.0f;
	public float iceAndNormalDamage = 0.0f;
	public float iceAndFireDamage = 0.0f;
	public float iceAndIceDamage = 0.0f;
	public float fireAndNormalDamage = 0.0f;
	public float fireAndFireDamage = 0.0f;
	public float fireAndIceDamage = 0.0f;
}