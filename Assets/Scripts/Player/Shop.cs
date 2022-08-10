using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shop : MonoBehaviour
{
	[SerializeField] private EnemySpawner s;

	[SerializeField] private TMPro.TextMeshPro displayMoney;
	[SerializeField] private int[] itemPrice;
	[SerializeField] private GameObject[] displayItem;
	[SerializeField] private TMPro.TextMeshPro[] displayPrice;
	[SerializeField] private TMPro.TextMeshPro displayItemName;
	[SerializeField] private Player playerCharacter;

	[HideInInspector] public int itemSelection = -1;
	private bool isClicked = false;
	private XRControllerManager controller;
	// Start is called before the first frame update
	void Start()
	{
		playerCharacter = FindObjectOfType<Player>();

		for (int i = 0; i < itemPrice.Length; i = i + 1)
		{
			displayPrice[i].text = itemPrice[i] + "G";
		}
	}

	// Update is called once per frame
	void Update()
	{
		if(controller != null && !controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive && !controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive)
		{
			isClicked = false;
			controller = null;
		}

		if(itemSelection >= 0)
		{
			if(itemSelection == 0)
			{
				displayItemName.text = "Fire Arrow";
				displayItem[0].SetActive(true);
				displayItem[1].SetActive(false);
				displayItem[2].SetActive(false);
				displayItem[3].SetActive(false);
				displayItem[4].SetActive(false);
				displayItem[5].SetActive(false);
				displayItem[6].SetActive(false);
			}
			else if(itemSelection == 1)
			{
				displayItemName.text = "Water Arrow";
				displayItem[0].SetActive(false);
				displayItem[1].SetActive(true);
				displayItem[2].SetActive(false);
				displayItem[3].SetActive(false);
				displayItem[4].SetActive(false);
				displayItem[5].SetActive(false);
				displayItem[6].SetActive(false);
			}
			else if (itemSelection == 2)
			{
				displayItemName.text = "Thunder Arrow";
				displayItem[0].SetActive(false);
				displayItem[1].SetActive(false);
				displayItem[2].SetActive(true);
				displayItem[3].SetActive(false);
				displayItem[4].SetActive(false);
				displayItem[5].SetActive(false);
				displayItem[6].SetActive(false);
			}
			else if (itemSelection == 3)
			{
				displayItemName.text = "Experience Point";
				displayItem[0].SetActive(false);
				displayItem[1].SetActive(false);
				displayItem[2].SetActive(false);
				displayItem[3].SetActive(false);
				displayItem[4].SetActive(false);
				displayItem[5].SetActive(false);
				displayItem[6].SetActive(false);
			}
			else if (itemSelection == 4)
			{
				displayItemName.text = "HP Potion";
				displayItem[0].SetActive(false);
				displayItem[1].SetActive(false);
				displayItem[2].SetActive(false);
				displayItem[3].SetActive(true);
				displayItem[4].SetActive(false);
				displayItem[5].SetActive(false);
				displayItem[6].SetActive(false);
			}
			else if (itemSelection == 5)
			{
				displayItemName.text = "Holy Water";
				displayItem[0].SetActive(false);
				displayItem[1].SetActive(false);
				displayItem[2].SetActive(false);
				displayItem[3].SetActive(false);
				displayItem[4].SetActive(true);
				displayItem[5].SetActive(false);
				displayItem[6].SetActive(false);
			}
			else if (itemSelection == 6)
			{
				displayItemName.text = "Decoy";
				displayItem[0].SetActive(false);
				displayItem[1].SetActive(false);
				displayItem[2].SetActive(false);
				displayItem[3].SetActive(false);
				displayItem[4].SetActive(false);
				displayItem[5].SetActive(true);
				displayItem[6].SetActive(false);
			}
			else
			{
				displayItemName.text = "Dagger";
				displayItem[0].SetActive(false);
				displayItem[1].SetActive(false);
				displayItem[2].SetActive(false);
				displayItem[3].SetActive(false);
				displayItem[4].SetActive(false);
				displayItem[5].SetActive(false);
				displayItem[6].SetActive(true);
			}
		}

		displayMoney.text = playerCharacter.CurrentMoney + "G";
	}

	private void OnDisable()
	{
		s.WaveStart();
	}

	public void BuyItem(XRControllerManager tempController)
	{
		if(!isClicked)
		{
			if (itemSelection >= 0)
			{
				if (itemPrice[itemSelection] < playerCharacter.CurrentMoney)
				{
					if (itemSelection == 0)
					{
						playerCharacter.GetComponent<Inventory>().Item["fireArrow"].Count++;
					}
					else if (itemSelection == 1)
					{
						playerCharacter.GetComponent<Inventory>().Item["waterArrow"].Count++;
					}
					else if (itemSelection == 2)
					{
						playerCharacter.GetComponent<Inventory>().Item["thunderArrow"].Count++;
					}
					else if (itemSelection == 3)
					{

					}
					else if (itemSelection == 4)
					{
						playerCharacter.GetComponent<Inventory>().Item["HP_Potion"].Count++;
					}
					else if (itemSelection == 5)
					{
						playerCharacter.GetComponent<Inventory>().Item["HolyWater"].Count++;
					}
					else if (itemSelection == 6)
					{
						playerCharacter.GetComponent<Inventory>().Item["Decoy"].Count++;
					}
					else
					{
						playerCharacter.GetComponent<Inventory>().Item["Dagger"].Count++;
					}

					playerCharacter.CurrentMoney -= itemPrice[itemSelection];
				}
			}

			controller = tempController;

			isClicked = true;
		}
	}
}
