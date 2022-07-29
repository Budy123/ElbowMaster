using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisplayDamage : MonoBehaviour
{
	private string text;
	public string Text
	{
		get { return text; }
		set 
		{
			text = value;
			GetComponent<TMPro.TextMeshPro>().text = text; 
		}
	}

	// Start is called before the first frame update
	void Start()
	{
		Destroy(gameObject, 2.0f);
	}

	// Update is called once per frame
	void Update()
	{
		transform.position = transform.position + (Vector3.up * Time.deltaTime);
		transform.LookAt(GameManager.instance.controlManager.FindDevice(DeviceType.HMD).transform);
		//transform.rotation = Quaternion.LookRotation(GameManager.instance.controlManager.FindDevice(DeviceType.HMD).transform.position - transform.position);
	}
}
