using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum WeakPointType
{
	normal,
	fire,
	water,
	thunder,
	explosion,
	steam,
	lightningStorm
}

[System.Serializable]
public class EnemyWeakPoint
{
	[SerializeField]
	public Vector3 weakPos = Vector3.zero;
	[SerializeField]
	public WeakPointType weakType = WeakPointType.normal;
	[SerializeField]
	public bool critical = false;
}

[ExecuteInEditMode]
public class Enemy : MonoBehaviour
{
	public WeakPoint weakPointPrefab;
	public DamageSetup damageSetup;
	[SerializeField]
	public List<EnemyWeakPoint> weakPointList;
	public float maxHealth = 100.0f;
	[HideInInspector]
	public float currentHealth;

	// Start is called before the first frame update
	void Start()
	{
		for (int i = 0; i < weakPointList.Count; i = i + 1)
		{
			WeakPoint temp = Instantiate(weakPointPrefab, transform);
			temp.transform.localPosition = weakPointList[i].weakPos;
			temp.weakPointType = weakPointList[i].weakType;
			temp.isCriticalPoint = weakPointList[i].critical;
			temp.damageSetup = damageSetup;
		}

		currentHealth = maxHealth;
	}

	// Update is called once per frame
	void Update()
	{
		int Count = weakPointList.Count >= transform.childCount ? weakPointList.Count : transform.childCount;

		for (int i = 0; i < Count; i = i + 1)
		{
			try
			{
				if(transform.GetChild(i) == null)
				{

				}
			}
			catch
			{
				if (weakPointList.Count > i)
				{
					Instantiate(weakPointPrefab, transform);
				}
			}

			if(weakPointList.Count <= i)
			{
				DestroyImmediate(this.transform.GetChild(0).gameObject);
			}

			try
			{
				transform.GetChild(i).transform.localPosition = weakPointList[i].weakPos;
				transform.GetChild(i).GetComponent<WeakPoint>().weakPointType = weakPointList[i].weakType;
				transform.GetChild(i).GetComponent<WeakPoint>().isCriticalPoint = weakPointList[i].critical;
				transform.GetChild(i).GetComponent<WeakPoint>().damageSetup = damageSetup;
			}
			catch
			{

			}
		}
	}
}
