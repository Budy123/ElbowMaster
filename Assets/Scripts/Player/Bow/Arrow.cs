using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : ItemObject
{
#if UNITY_EDITOR
	[UnityEditor.CustomEditor(typeof(Arrow))] private class ArrowInspector : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			UnityEditor.EditorGUILayout.HelpBox("이 스크립트는 화살 오브젝트에 배치하는 스크립트 입니다.", UnityEditor.MessageType.None);
			base.OnInspectorGUI();
		}
	}
#endif
	[SerializeField] private bool isShooting; public bool IsShooting
	{
		get { return isShooting; }
		set
		{
			isShooting = value;

			//화살이 발사된 상황이라면
			if (isShooting)
			{
				RB.isKinematic = false; //물리적인 충돌이 일어남
				RB.useGravity = true; //중력을 적용함
			}
		}
	}
	[SerializeField] private WeakPointType elementType; public WeakPointType ElementType
	{
		get { return elementType; }
		set
		{
			elementType = value;

			//화살의 모습을 변경하는 로직
			//화살의 속성이 일반 화살 또는 속성 화살로 변경되었다면
			if (elementType == WeakPointType.normal || elementType == WeakPointType.fire || elementType == WeakPointType.water || elementType == WeakPointType.thunder)
			{
				transform.GetChild(0).gameObject.SetActive(true); //일반 화살, 속성 화살에 쓰이는 모델링을 활성화함
				transform.GetChild(1).gameObject.SetActive(false); //조합 화살에 쓰이는 모델링을 비활성화함
				transform.GetChild(2).gameObject.SetActive(false); //조합 화살에 쓰이는 모델링을 비활성화함

				//화살의 속성이 일반 화살로 변경되었다면
				if (elementType == WeakPointType.normal)
				{
					transform.GetChild(0).GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1); //기본 화살에 해당하는 색상으로 변경함
					transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
					transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
					transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
				}
				//화살의 속성이 불 화살로 변경되었다면
				else if (elementType == WeakPointType.fire)
				{
					transform.GetChild(0).GetComponent<MeshRenderer>().material.color = new Color(1, 0, 0, 1); //불 화살에 해당하는 색상으로 변경함
					transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
					transform.GetChild(0).GetChild(0).GetComponent<ParticleSystem>().Play();
					transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
					transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
				}
				//화살의 속성이 물 화살로 변경되었다면
				else if (elementType == WeakPointType.water)
				{
					transform.GetChild(0).GetComponent<MeshRenderer>().material.color = new Color(0, 0, 1, 1); //물 화살에 해당하는 색상으로 변경함
					transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
					transform.GetChild(0).GetChild(1).gameObject.SetActive(true);
					transform.GetChild(0).GetChild(1).GetComponent<ParticleSystem>().Play();
					transform.GetChild(0).GetChild(2).gameObject.SetActive(false);
				}
				//화살의 속성이 전기 화살로 변경되었다면
				else if (elementType == WeakPointType.thunder)
				{
					transform.GetChild(0).GetComponent<MeshRenderer>().material.color = new Color(0, 1, 0, 1); //전기 화살에 해당하는 색상으로 변경함
					transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
					transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
					transform.GetChild(0).GetChild(2).gameObject.SetActive(true);
					transform.GetChild(0).GetChild(2).GetComponent<ParticleSystem>().Play();
				}
			}
			//화살의 속성이 조합 화살로 변경되었다면
			else
			{
				transform.GetChild(0).gameObject.SetActive(false); //일반 화살, 속성 화살에 쓰이는 모델링을 비활성화함
				transform.GetChild(1).gameObject.SetActive(true); //조합 화살에 쓰이는 모델링을 활성화함
				transform.GetChild(2).gameObject.SetActive(true); //조합 화살에 쓰이는 모델링을 활성화함

				//화살의 속성이 폭발 화살로 변경되었다면
				if (elementType == WeakPointType.explosion)
				{
					transform.GetChild(1).GetComponent<MeshRenderer>().material.color = new Color(1, 0, 0, 1); //불 화살에 해당하는 색상으로 변경함
					transform.GetChild(1).GetChild(0).gameObject.SetActive(true);
					transform.GetChild(1).GetChild(0).GetComponent<ParticleSystem>().Play();
					transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
					transform.GetChild(1).GetChild(2).gameObject.SetActive(false);
					transform.GetChild(2).GetComponent<MeshRenderer>().material.color = new Color(0, 1, 0, 1); //전기 화살에 해당하는 색상으로 변경함
					transform.GetChild(2).GetChild(0).gameObject.SetActive(false);
					transform.GetChild(2).GetChild(1).gameObject.SetActive(false);
					transform.GetChild(2).GetChild(2).gameObject.SetActive(true);
					transform.GetChild(2).GetChild(2).GetComponent<ParticleSystem>().Play();
					transform.GetChild(3).GetComponent<MeshRenderer>().material.color = new Color(1, 0, 0, 0.25f); //이펙트의 색상을 폭발 화살에 해당하는 색상으로 변경함
					transform.GetChild(3).GetChild(0).gameObject.SetActive(true);
					transform.GetChild(3).GetChild(1).gameObject.SetActive(false);
					transform.GetChild(3).GetChild(2).gameObject.SetActive(false);
				}
				//화살의 속성이 증기 화살로 변경되었다면
				else if (elementType == WeakPointType.steam)
				{
					transform.GetChild(1).GetComponent<MeshRenderer>().material.color = new Color(1, 0, 0, 1); //불 화살에 해당하는 색상으로 변경함
					transform.GetChild(1).GetChild(0).gameObject.SetActive(true);
					transform.GetChild(1).GetChild(0).GetComponent<ParticleSystem>().Play();
					transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
					transform.GetChild(1).GetChild(2).gameObject.SetActive(false);
					transform.GetChild(2).GetComponent<MeshRenderer>().material.color = new Color(0, 0, 1, 1); //물 화살에 해당하는 색상으로 변경함
					transform.GetChild(2).GetChild(0).gameObject.SetActive(false);
					transform.GetChild(2).GetChild(1).gameObject.SetActive(true);
					transform.GetChild(2).GetChild(1).GetComponent<ParticleSystem>().Play();
					transform.GetChild(2).GetChild(2).gameObject.SetActive(false);
					transform.GetChild(3).GetComponent<MeshRenderer>().material.color = new Color(0, 0, 1, 0.25f); //이펙트의 색상을 증기 화살에 해당하는 색상으로 변경함
					transform.GetChild(3).GetChild(0).gameObject.SetActive(false);
					transform.GetChild(3).GetChild(1).gameObject.SetActive(true);
					transform.GetChild(3).GetChild(2).gameObject.SetActive(false);
				}
				//화살의 속성이 전기폭풍 화살로 변경되었다면
				else if (elementType == WeakPointType.lightningStorm)
				{
					transform.GetChild(1).GetComponent<MeshRenderer>().material.color = new Color(0, 0, 1, 1); //물 화살에 해당하는 색상으로 변경함
					transform.GetChild(1).GetChild(0).gameObject.SetActive(false);
					transform.GetChild(1).GetChild(1).gameObject.SetActive(true);
					transform.GetChild(1).GetChild(1).GetComponent<ParticleSystem>().Play();
					transform.GetChild(1).GetChild(2).gameObject.SetActive(false);
					transform.GetChild(2).GetComponent<MeshRenderer>().material.color = new Color(0, 1, 0, 1); //전기 화살에 해당하는 색상으로 변경함
					transform.GetChild(2).GetChild(0).gameObject.SetActive(false);
					transform.GetChild(2).GetChild(1).gameObject.SetActive(false);
					transform.GetChild(2).GetChild(2).gameObject.SetActive(true);
					transform.GetChild(2).GetChild(2).GetComponent<ParticleSystem>().Play();
					transform.GetChild(3).GetComponent<MeshRenderer>().material.color = new Color(0, 1, 0, 0.25f); //이펙트의 색상을 전기폭풍 화살에 해당하는 색상으로 변경함
					transform.GetChild(3).GetChild(0).gameObject.SetActive(false);
					transform.GetChild(3).GetChild(1).gameObject.SetActive(false);
					transform.GetChild(3).GetChild(2).gameObject.SetActive(true);
				}
			}
		}
	}
	public float damage; //화살 데미지
	public float burnTime; //불 화살 효과 지속시간
	public float burnDamageCoef; // 불 화살 도트 뎀 (곱 연산)
	public float slowTime; //물 화살 효과 지속시간
	public float slowSpeed; //물 화살 효과
	public float stunTime; //전기 화살 효과 지속시간
	public float repulsiveForce; //증기 화살 반발력
	public float effectRange; //조합화살 효과 범위

	private GameObject[] models = new GameObject[3];
	private GameObject effect;

	private bool isActive;

	// sounds
	[System.Serializable]
	public struct ArrowSound
	{
		public AudioClip clip;
		public WeakPointType type;
	}
	[SerializeField] private AudioClip[] hitTarget = new AudioClip[2];
	private SoundManager.SoundData[] hitTargetSD = new SoundManager.SoundData[2];
	[HideInInspector] public SoundManager.SoundData idleSD;
	[HideInInspector] public SoundManager.SoundData hitSD;
	protected override void Awake()
    {
		base.Awake();

        for(int i= 0; i < models.Length; i++)
        {
			models[i] = transform.GetChild(i).gameObject;
		}
		effect = transform.GetChild(models.Length).gameObject;

		// sound
		for (int i = 0; i < hitTarget.Length; i++)
		{
			hitTargetSD[i] = SoundManager.Instance.ClipToSD(hitTarget[i], gameObject);
		}
	}

	protected override void Update()
	{
		base.Update();

		if (FindObjectOfType<Shop>().gameObject.activeSelf == true)
		{
			string itemName;
			if (elementType.Equals(WeakPointType.fire)) { itemName = "fireArrow"; }
			else if (elementType.Equals(WeakPointType.water)) { itemName = "waterArrow"; }
			else { itemName = "thunderArrow"; }
			inventory.Item[itemName].Count += 1;
			Destroy(gameObject);
		}
	}

	public void ModelActive(bool isActive)
    {
		for (int i = 0; i < models.Length; i++)
		{
			models[i].SetActive(isActive);
		}
	}

	public void EffectActive(bool isActive)
	{
		effect.SetActive(isActive);
	}

    private void OnEnable()
    {
        if (idleSD != null)
        {
			SoundManager.Instance.Play(idleSD);
        }
		isActive = true;

	}

    protected override void OnDisable()
	{
		base.OnDisable();

		ElementType = WeakPointType.normal; //화살의 속성을 일반 화살로 변경
		ModelActive(false);
		models[0].SetActive(true);
		EffectActive(false); //조합 화살의 스킬 이펙트를 비활성화함
		models[0].GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1, 1); //기본 화살에 해당하는 색상으로 변경함

		if (idleSD != null)
		{
			SoundManager.Instance.Stop(idleSD);
		}
	}

    protected override void OnTriggerEnter(Collider other)
	{
		base.OnTriggerEnter(other);

		//화살이 땅에 충돌한 상황이라면
		if (IsGrounded && isActive)
		{
			RB.velocity = Vector3.zero; //화살의 속도를 0으로 만듬
			isActive = false;

			if(IsShooting)
			{
				if (elementType.Equals(WeakPointType.explosion) 
					|| elementType.Equals(WeakPointType.steam) 
					|| elementType.Equals(WeakPointType.lightningStorm))
				{
					//스킬이 발동되지 않은 상태라면
					if (!effect.activeSelf)
					{
						effect.SetActive(true); //스킬 이펙트를 활성화함
						effect.transform.localScale = new Vector3(effectRange * 2, effectRange * 2, effectRange * 2); //스킬 이펙트의 크기를 조정함
						effect.transform.GetChild(0).GetComponent<ParticleSystem>().Play();
						effect.transform.GetChild(1).GetComponent<ParticleSystem>().Play();
						effect.transform.GetChild(2).GetComponent<ParticleSystem>().Play();
					}
				}

				// sound
				if(other.CompareTag("Enemy") || other.CompareTag("EnemyAttack"))
                {
					SoundManager.Instance.Play(hitTargetSD[0]);
					transform.GetChild(4).gameObject.SetActive(true);
					transform.GetChild(4).GetComponent<ParticleSystem>().Play();
					transform.GetChild(5).gameObject.SetActive(false);
				}
                else if(other.CompareTag("Map"))
                {
					SoundManager.Instance.Play(hitTargetSD[1]);
					transform.GetChild(4).gameObject.SetActive(false);
					transform.GetChild(5).gameObject.SetActive(true);
					transform.GetChild(5).GetComponent<ParticleSystem>().Play();
				}

                if (hitSD != null)
                {
					SoundManager.Instance.Play(hitSD);
				}
			}
			else
			{
				if (!elementType.Equals(WeakPointType.normal))
				{
					string itemName;
					if (elementType.Equals(WeakPointType.fire)) { itemName = "fireArrow"; }
					else if (elementType.Equals(WeakPointType.water)) { itemName = "waterArrow"; }
					else { itemName = "thunderArrow"; }

					inventory.Item[itemName].Count += 1;
				}
			}

			Destroy(gameObject, 1.0f);
		}
	}

	protected override void OnCollisionEnter(Collision collision)
	{
		base.OnCollisionEnter(collision);

		//화살이 땅에 충돌한 상황이라면
		if (IsGrounded && isActive)
		{
			RB.velocity = Vector3.zero; //화살의 속도를 0으로 만듬
			isActive = false;
			DebugLogs.GameLog(IsShooting);
			if (IsShooting)
			{
				if (elementType.Equals(WeakPointType.explosion)
					|| elementType.Equals(WeakPointType.steam)
					|| elementType.Equals(WeakPointType.lightningStorm))
				{
					//스킬이 발동되지 않은 상태라면
					DebugLogs.GameLog(effect.activeSelf);
					if (!effect.activeSelf)
					{
						effect.SetActive(true); //스킬 이펙트를 활성화함
						effect.transform.localScale = new Vector3(effectRange * 2, effectRange * 2, effectRange * 2); //스킬 이펙트의 크기를 조정함
						effect.transform.GetChild(0).GetComponent<ParticleSystem>().Play();
						effect.transform.GetChild(1).GetComponent<ParticleSystem>().Play();
						effect.transform.GetChild(2).GetComponent<ParticleSystem>().Play();
					}
				}
				// sound
				if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("EnemyAttack"))
				{
					SoundManager.Instance.Play(hitTargetSD[0]);
					transform.GetChild(4).gameObject.SetActive(true);
					transform.GetChild(4).GetComponent<ParticleSystem>().Play();
					transform.GetChild(5).gameObject.SetActive(false);
				}
				else if (collision.gameObject.CompareTag("Map"))
				{
					SoundManager.Instance.Play(hitTargetSD[1]);
					transform.GetChild(4).gameObject.SetActive(false);
					transform.GetChild(5).gameObject.SetActive(true);
					transform.GetChild(5).GetComponent<ParticleSystem>().Play();
				}
				if (hitSD != null)
				{
					SoundManager.Instance.Play(hitSD);
				}
			}
			else
			{
				if(!elementType.Equals(WeakPointType.normal))
				{
					string itemName;
					if (elementType.Equals(WeakPointType.fire)) { itemName = "fireArrow"; }
					else if (elementType.Equals(WeakPointType.water)) { itemName = "waterArrow"; }
					else { itemName = "thunderArrow"; }

					inventory.Item[itemName].Count += 1;
				}
			}

			Destroy(gameObject, 1.0f);
		}
	}
}
