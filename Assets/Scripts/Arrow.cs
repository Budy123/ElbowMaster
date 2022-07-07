using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
	public WeakPointType ElementType = WeakPointType.normal;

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
			if (other.CompareTag("GameController") == false && other.name != "Bow" && other.name != "BowTop" && other.name != "BowMiddle" && other.name != "BowBottom" && other.name != "StringGripMiddle")
			{
				this.gameObject.GetComponent<Rigidbody>().velocity = Vector3.zero;
				this.gameObject.GetComponent<Rigidbody>().useGravity = false;
				this.gameObject.GetComponent<Rigidbody>().isKinematic = true;
			}
		}
	}
}
