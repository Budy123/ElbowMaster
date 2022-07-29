using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mouth : MonoBehaviour
{
	private Player playerCharacter;
	private Item item = null;
	private float drinkingTime;

	void Start()
	{
		Transform temp = transform.parent;
		while (temp.parent != null) { temp = temp.parent; }
		playerCharacter = temp.GetComponent<Player>();
	}

	void Update()
	{
		if(item != null)
		{
			if(Vector3.Dot(Vector3.up, transform.forward) > -Mathf.Cos(45.0f)) //고개가 숙여저있지 않다면
			{
				if (Vector3.Dot(Quaternion.AngleAxis(transform.rotation.y, Vector3.up) * (Quaternion.AngleAxis(-135.0f, Vector3.right) * Vector3.forward), item.transform.forward) > Mathf.Cos(60.0f))
				{
					drinkingTime += Time.deltaTime;

					if(drinkingTime >= 2.0)
					{
						if (item.itemType.Equals(ItemType.HP_Potion))
						{
							playerCharacter.CurrentHealthPoint += item.restoreHealthPoint;
							item.RemoveItem(item.gameObject);
							item = null;
						}
						else if (item.itemType.Equals(ItemType.holy_Water))
						{
							playerCharacter.isInvincible = true;
							StartCoroutine(InvincibleTimeOver(playerCharacter, item.invincibleTime));
							item.RemoveItem(item.gameObject);
							item = null;
						}
						drinkingTime = 0.0f;
					}
				}
			}
		}

		if(item == null || Vector3.Dot(Vector3.up, transform.forward) <= -Mathf.Cos(45.0f) ||
			Vector3.Dot(Quaternion.AngleAxis(transform.rotation.y, Vector3.up) * (Quaternion.AngleAxis(-135.0f, Vector3.right) * Vector3.forward), item.transform.forward) <= Mathf.Cos(45.0f))
		{
			drinkingTime = 0.0f;
		}
	}

	IEnumerator InvincibleTimeOver(Player player, float time)
	{
		yield return new WaitForSeconds(time);
		player.isInvincible = false;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Item") == true)
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null)
			{
				if (temp.parent.GetComponent<ObjectPool>() != null)
				{
					break;
				}
				else
				{
					temp = temp.parent;
				}
			}

			if (item == null)
			{
				item = temp.GetComponent<Item>();
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Item"))
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null)
			{
				if (temp.parent.GetComponent<ObjectPool>() != null)
				{
					break;
				}
				else
				{
					temp = temp.parent;
				}
			}

			if (item != null)
			{
				if (item.gameObject.Equals(temp.gameObject))
				{
					item = null;
				}
			}
		}
	}
}
