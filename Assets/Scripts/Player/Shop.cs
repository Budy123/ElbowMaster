using UnityEngine;

public class Shop : MonoBehaviour
{
	[SerializeField] private EnemySpawner spawner;

	[SerializeField] private TMPro.TextMeshPro displayMoney;
	[SerializeField] private int[] itemPrice;
	[SerializeField] private GameObject[] displayItem;
	[SerializeField] private TMPro.TextMeshPro[] displayPrice;
	[SerializeField] private TMPro.TextMeshPro displayItemName;
	[SerializeField] private Player playerCharacter;

	[HideInInspector] public int itemSelection = -1;
	private bool isClicked = false;
	private XRControllerManager controller;

	void Start()
	{
		playerCharacter = FindObjectOfType<Player>();

		for (int i = 0; i < itemPrice.Length; i = i + 1)
		{
			displayPrice[i].text = itemPrice[i] + "G";
		}

		displayMoney.text = playerCharacter.CurrentMoney + "G";
	}

	// Update is called once per frame
	void Update()
	{
		if (controller != null && !controller.XRButtons[UnityEngine.XR.CommonUsages.triggerButton].isActive && !controller.XRButtons[UnityEngine.XR.CommonUsages.gripButton].isActive)
		{
			isClicked = false;
			controller = null;
		}

		if (itemSelection >= 0)
		{
			switch (itemSelection)
			{
				case 0:
					displayItemName.text = "Fire Arrow";
					break;
				case 1:
					displayItemName.text = "Water Arrow";
					break;
				case 2:
					displayItemName.text = "Thunder Arrow";
					break;
				case 3:
					displayItemName.text = "Heal";
					break;
				case 4:
					displayItemName.text = "HP Potion";
					break;
				case 5:
					displayItemName.text = "Holy Water";
					break;
				case 6:
					displayItemName.text = "Decoy";
					break;
				case 7:
					displayItemName.text = "Dagger";
					break;
			}

			for (int i = 0; i < displayItem.Length; i++)
			{
				if(displayItem[i] != null)
                {
					displayItem[i].SetActive(false);
					if (itemSelection.Equals(i))
					{
						displayItem[i].SetActive(true);
					}
				}
			}

			displayMoney.text = playerCharacter.CurrentMoney + "G";
		}
	}
	private void OnDisable()
	{
		spawner.WaveStart();
	}

	public void BuyItem(XRControllerManager tempController)
	{
		if(!isClicked)
		{
			if (itemSelection >= 0)
			{
				if (itemPrice[itemSelection] <= playerCharacter.CurrentMoney)
				{
                    switch (itemSelection)
                    {
						case 0:
							playerCharacter.GetComponent<Inventory>().Item["fireArrow"].Count++;
							break;
						case 1:
							playerCharacter.GetComponent<Inventory>().Item["waterArrow"].Count++;
							break;
						case 2:
							playerCharacter.GetComponent<Inventory>().Item["thunderArrow"].Count++;
							break;
						case 3:
							playerCharacter.CurrentHealthPoint = playerCharacter.maxHealthPoint;
							break;
						case 4:
							playerCharacter.GetComponent<Inventory>().Item["HP_Potion"].Count++;
							break;
						case 5:
							playerCharacter.GetComponent<Inventory>().Item["HolyWater"].Count++;
							break;
						case 6:
							playerCharacter.GetComponent<Inventory>().Item["Decoy"].Count++;
							break;
						case 7:
							playerCharacter.GetComponent<Inventory>().Item["Dagger"].Count++;
							break;
					}

					playerCharacter.CurrentMoney -= itemPrice[itemSelection];
				}
			}

			controller = tempController;

			isClicked = true;
		}
	}
}
