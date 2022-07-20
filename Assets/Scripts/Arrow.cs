using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
	public WeakPointType ElementType = WeakPointType.normal;
	//[HideInInspector]
	public bool isShooting = false;
	[HideInInspector]
	public bool isChanged = false;
	private bool isSkillActivate = false;
	private Rigidbody rb;
	public GameObject[] elementPrefabs;
	public GameObject[] visibleFusionArrowRangePrefabs;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

	private void Update()
	{
		//화살의 속성이 바뀌었다면
		if(isChanged == true)
		{
			Destroy(transform.GetChild(0).gameObject);

			if (ElementType == WeakPointType.normal)
			{
				Instantiate(elementPrefabs[0], transform);
			}
			else if (ElementType == WeakPointType.fire)
			{
				Instantiate(elementPrefabs[1], transform);
			}
			else if (ElementType == WeakPointType.water)
			{
				Instantiate(elementPrefabs[2], transform);
			}
			else if (ElementType == WeakPointType.thunder)
			{
				Instantiate(elementPrefabs[3], transform);
			}
			else if (ElementType == WeakPointType.explosion)
			{
				Instantiate(elementPrefabs[4], transform);
			}
			else if (ElementType == WeakPointType.steam)
			{
				Instantiate(elementPrefabs[5], transform);
			}
			else if (ElementType == WeakPointType.lightningStorm)
			{
				Instantiate(elementPrefabs[6], transform);
			}
			isChanged = false;
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		//화살이 발사된 상태라면
		if (isShooting == true)
		{
			//화살과 충돌한 물체가 컨트롤러가 아니라면 or 활이 아니라면
			if (collision.gameObject.CompareTag("GameController") == false && collision.gameObject.CompareTag("Bow") == false)
			{
				rb.velocity = Vector3.zero; //화살의 속도를 0으로 만듬
				rb.useGravity = false; //중력을 적용하지 않음
				rb.isKinematic = true; //물리적인 충돌을 일으키지 않도록 함

				//스킬을 발동한 상태가 아니었다면
				if(isSkillActivate == false)
				{
					if (ElementType == WeakPointType.explosion)
					{
						Destroy(Instantiate(visibleFusionArrowRangePrefabs[0], transform), 1.0f);
						isSkillActivate = true;
					}
					else if (ElementType == WeakPointType.steam)
					{
						Destroy(Instantiate(visibleFusionArrowRangePrefabs[1], transform), 1.0f);
						isSkillActivate = true;
					}
					else if (ElementType == WeakPointType.lightningStorm)
					{
						Destroy(Instantiate(visibleFusionArrowRangePrefabs[2], transform), 1.0f);
						isSkillActivate = true;
					}
				}

				if (collision.gameObject.CompareTag("WeakPoint") == true)
				{
					Enemy parentObject = collision.gameObject.transform.parent.GetComponent<Enemy>();
					parentObject.currentHealth = parentObject.currentHealth - (50 * collision.gameObject.GetComponent<WeakPoint>().WeakPointSystem(collision.gameObject.GetComponent<WeakPoint>().weakPointType, ElementType));

					if (parentObject.currentHealth < 0.0f)
					{
						parentObject.currentHealth = 0.0f;
						Destroy(parentObject.gameObject);
					}
				}
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		//화살이 발사된 상태라면
		if (isShooting == true)
		{
			//화살과 충돌한 물체가 Enemy의 HitBox 였다면
			if (other.CompareTag("WeakPoint"))
			{
				if (ElementType == WeakPointType.normal)
				{
				}
				else if (ElementType == WeakPointType.fire)
				{
					other.GetComponent<WeakPoint>().Burn();
				}
				else if (ElementType == WeakPointType.water)
				{
					
				}
				else if (ElementType == WeakPointType.thunder)
				{
					
				}
				else if (ElementType == WeakPointType.explosion)
				{
					Enemy parentObject = other.transform.parent.GetComponent<Enemy>();
					parentObject.currentHealth = parentObject.currentHealth - 50 * other.GetComponent<WeakPoint>().WeakPointSystem(other.GetComponent<WeakPoint>().weakPointType, ElementType);

					if (parentObject.currentHealth < 0.0f)
					{
						parentObject.currentHealth = 0.0f;
						Destroy(parentObject.gameObject);
					}
				}
				else if (ElementType == WeakPointType.steam)
				{
					other.transform.parent.GetComponent<Rigidbody>().AddForce((other.transform.parent.position - transform.position) * 1000.0f);
				}
				else if (ElementType == WeakPointType.lightningStorm)
				{
				}
			}
		}
	}
}
