using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
	public WeakPointType ElementType = WeakPointType.normal;
	[HideInInspector]
	public bool isShooting = false;
	[HideInInspector]
	public bool isChanged = false;
	private Rigidbody rb;
	public GameObject[] elementPrefabs;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

	private void Update()
	{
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
		if (isShooting == true)
		{
			if (collision.gameObject.CompareTag("GameController") == false && collision.gameObject.CompareTag("Bow") == false)
			{
				rb.velocity = Vector3.zero;
				rb.useGravity = false;
				rb.isKinematic = true;
			}
		}
	}
}
