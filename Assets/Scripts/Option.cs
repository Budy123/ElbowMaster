using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Option : MonoBehaviour
{
	public static Option instance = null;

	private float volume = 1.0f;
	public float Volume
	{
		get { return volume; }
		set 
		{ 
			volume = value;

			if (value > 1.0f)
			{
				volume = 1.0f;
			}
			else if (value < 0)
			{
				volume = 0;
			}
			else
			{
				volume = value;
			}
		}

	}
	public bool isRight = true;

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			DontDestroyOnLoad(gameObject);
		}
		else
		{
			if (instance != this)
			{
				Destroy(this.gameObject);
			}
		}
	}
}
