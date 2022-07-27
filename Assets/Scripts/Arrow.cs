using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
	[System.Serializable]
	public class Elements
    {
		public string name;
		public GameObject prefab;
		public WeakPointType type;
    }
	public WeakPointType ElementType = WeakPointType.normal;
	public int damage;
	public float burnTime;
	public float slowTime;
	public float slowSpeed;
	public float stunTime;
	[HideInInspector]
	public bool isShooting = false;
	[HideInInspector]
	public Vector3 collisionPosition = Vector3.zero;
	[HideInInspector]
	public bool isChanged = false;
	private bool isSkillActivate = false;
	private Rigidbody rb;
	public Elements[] elementPrefabs;
	public Dictionary<WeakPointType, GameObject> elements;
	public Elements[] visibleFusionArrowRanges;
	public Dictionary<WeakPointType, GameObject> arrowRanges;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
		elements = new Dictionary<WeakPointType, GameObject>();
		arrowRanges = new Dictionary<WeakPointType, GameObject>();

		SetElementPrefabs();
    }

	private void SetElementPrefabs()
    {
		for(int i = 0; i < elementPrefabs.Length; i++)
        {
			elements.Add(elementPrefabs[i].type, elementPrefabs[i].prefab);
        }

		for(int i = 0; i < visibleFusionArrowRanges.Length; i++)
        {
			arrowRanges.Add(visibleFusionArrowRanges[i].type, visibleFusionArrowRanges[i].prefab);
        }
    }

	private void Update()
	{
		//화살의 속성이 바뀌었다면
		if(isChanged)
		{
			Destroy(transform.GetChild(0).gameObject);
            if (elements.ContainsKey(ElementType))
            {
				Instantiate(elements[ElementType], transform);
            }
			isChanged = false;
		}

		if(isShooting)
		{
			if (collisionPosition != Vector3.zero)
			{
				transform.LookAt(collisionPosition);
			}
			else
			{
				transform.LookAt(rb.velocity);
			}
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		//화살이 발사된 상태라면
		if (isShooting)
		{
			//화살과 충돌한 물체가 컨트롤러가 아니라면 or 활이 아니라면
			if (!collision.gameObject.CompareTag("GameController")&& !collision.gameObject.CompareTag("Bow"))
			{
				collisionPosition = rb.velocity;
				rb.velocity = Vector3.zero; //화살의 속도를 0으로 만듬
				rb.useGravity = false; //중력을 적용하지 않음
				rb.isKinematic = true; //물리적인 충돌을 일으키지 않도록 함

				//스킬을 발동한 상태가 아니었다면
				if(!isSkillActivate)
				{
					if (arrowRanges.ContainsKey(ElementType))
					{
						Destroy(Instantiate(arrowRanges[ElementType], transform), 1.0f);
						isSkillActivate = true;
					}
				}
			}
		}
	}
}
