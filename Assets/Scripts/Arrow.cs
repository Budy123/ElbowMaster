using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
	// Start is called before the first frame update
	void Start()
	{
		
	}

	// Update is called once per frame
	void Update()
	{
		
	}

	private void OnTriggerEnter(Collider other)
	{
		if (gameObject.GetComponent<Rigidbody>().useGravity == true)
		{
			this.gameObject.GetComponent<Rigidbody>().velocity = Vector3.zero;
			this.gameObject.GetComponent<Rigidbody>().useGravity = false;
			this.gameObject.GetComponent<Rigidbody>().isKinematic = true;
			this.transform.parent = other.transform;

			Destroy(this.gameObject, 10.0f);
		}
	}
}
