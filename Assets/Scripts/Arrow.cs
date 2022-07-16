using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
	public WeakPointType ElementType = WeakPointType.normal;
	private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
	{
		if (rb.useGravity == true)
		{
			if (other.CompareTag("GameController") == false && other.CompareTag("Bow") == false)
			{
				rb.velocity = Vector3.zero;
				rb.useGravity = false;
				rb.isKinematic = true;
			}
		}
	}
}
