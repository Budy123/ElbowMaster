using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mouth : MonoBehaviour
{
	[SerializeField]
	private GameObject EatBar;
	private Player playerCharacter;
	private Item item = null;
	private float drinkingTime;

	[SerializeField] private SoundManager.SoundData itemPotionDrink;
	[SerializeField] private SoundManager.SoundData itemPotionDrinkEnd;

	void Start()
	{
		Transform temp = transform.parent;
		while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }
		playerCharacter = temp.GetComponent<Player>();
	}

	void Update()
	{
		if (item != null && item.gameObject.activeSelf == false)
		{
			item = null;
		}

		if (item != null && Vector3.Dot(Vector3.up, transform.parent.forward) > -0.1f && //머리의 상하 각도
			Vector3.Dot(item.transform.up, Vector3.down) > -0.1f && //포션의 상하 각도
			Vector3.Dot(-item.transform.up, transform.parent.forward) > -0.1f) //포션의 좌우 각도
		{
			if (!EatBar.transform.parent.gameObject.activeSelf)
			{ 
				EatBar.transform.parent.gameObject.SetActive(true);
				SoundManager.Instance.Play(itemPotionDrink);
			}

			drinkingTime += Time.deltaTime;
			EatBar.transform.localScale = new Vector3(drinkingTime / 2.0f, EatBar.transform.localScale.y, EatBar.transform.localScale.z);
			EatBar.transform.localPosition = new Vector3((drinkingTime / 2.0f / 2) - 0.5f, EatBar.transform.localPosition.y, EatBar.transform.localPosition.z);

			if (drinkingTime >= 2.0f)
			{
				SoundManager.Instance.Stop(itemPotionDrink);
				SoundManager.Instance.Play(itemPotionDrinkEnd);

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
				EatBar.transform.parent.gameObject.SetActive(false);
				drinkingTime = 0.0f;
			}
		}
		else
		{
			EatBar.transform.parent.gameObject.SetActive(false);
			SoundManager.Instance.Stop(itemPotionDrink);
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
			Transform temp = other.transform;
			while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }

			if (item == null)
			{
				if (temp.GetComponent<Item>().itemType == ItemType.HP_Potion || temp.GetComponent<Item>().itemType == ItemType.holy_Water)
				{
					item = temp.GetComponent<Item>();
				}
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Item"))
		{
			Transform temp = other.transform.parent;
			while (temp.parent != null && temp.parent.GetComponent<ObjectPool>() == null) { temp = temp.parent; }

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
