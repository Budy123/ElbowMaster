using UnityEngine;

public class Shop : MonoBehaviour
{
	[SerializeField] private EnemySpawner spawner;

	[SerializeField] private TMPro.TextMeshPro displayMoney;
	[SerializeField] private int[] itemPrice;
	[SerializeField] private GameObject[] displayItem;
	[SerializeField] private TMPro.TextMeshPro[] displayPrice;
	[SerializeField] private string[] displayDesc;
	[SerializeField] private TMPro.TextMeshPro displayItemName;
	[SerializeField] private TMPro.TextMeshPro displayItemDesc;
	[SerializeField] private Player playerCharacter;

	[HideInInspector] public int itemSelection = -1;
	private bool isClicked = false;
	private XRControllerManager controller;

	[SerializeField] private SoundManager.SoundData systemRoundStart;
	[SerializeField] private SoundManager.SoundData systemRoundEnd;
	[SerializeField] private SoundManager.SoundData systemShopBuy;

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
			displayItemDesc.text = displayDesc[itemSelection].Replace("\\n", "\n");
		}
	}

	private void OnEnable()
	{
		SoundManager.Instance.Play(systemRoundEnd);
	}

	private void OnDisable()
	{
		spawner.WaveStart();
		SoundManager.Instance.Play(systemRoundStart);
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
							if(!playerCharacter.GetComponent<Inventory>().Item["fireArrow"].isMax())
							{
								playerCharacter.GetComponent<Inventory>().Item["fireArrow"].Count++;
								SoundManager.Instance.Play(systemShopBuy);
								playerCharacter.CurrentMoney -= itemPrice[itemSelection];
							}
							break;
						case 1:
							if (!playerCharacter.GetComponent<Inventory>().Item["waterArrow"].isMax())
							{
								playerCharacter.GetComponent<Inventory>().Item["waterArrow"].Count++;
								SoundManager.Instance.Play(systemShopBuy);
								playerCharacter.CurrentMoney -= itemPrice[itemSelection];
							}
							break;
						case 2:
							if (!playerCharacter.GetComponent<Inventory>().Item["thunderArrow"].isMax())
							{
								playerCharacter.GetComponent<Inventory>().Item["thunderArrow"].Count++;
								SoundManager.Instance.Play(systemShopBuy);
								playerCharacter.CurrentMoney -= itemPrice[itemSelection];
							}
							break;
						case 3:
							if (playerCharacter.CurrentHealthPoint < playerCharacter.maxHealthPoint)
							{
								playerCharacter.CurrentHealthPoint = playerCharacter.maxHealthPoint;
								SoundManager.Instance.Play(systemShopBuy);
								playerCharacter.CurrentMoney -= itemPrice[itemSelection];
							}
							break;
						case 4:
							if (!playerCharacter.GetComponent<Inventory>().Item["HP_Potion"].isMax())
							{
								playerCharacter.GetComponent<Inventory>().Item["HP_Potion"].Count++;
								SoundManager.Instance.Play(systemShopBuy);
								playerCharacter.CurrentMoney -= itemPrice[itemSelection];
							}
							break;
						case 5:
							if (!playerCharacter.GetComponent<Inventory>().Item["HolyWater"].isMax())
							{
								playerCharacter.GetComponent<Inventory>().Item["HolyWater"].Count++;
								SoundManager.Instance.Play(systemShopBuy);
								playerCharacter.CurrentMoney -= itemPrice[itemSelection];
							}
							break;
						case 6:
							if (!playerCharacter.GetComponent<Inventory>().Item["Decoy"].isMax())
							{
								playerCharacter.GetComponent<Inventory>().Item["Decoy"].Count++;
								SoundManager.Instance.Play(systemShopBuy);
								playerCharacter.CurrentMoney -= itemPrice[itemSelection];
							}
							break;
						case 7:
							if (!playerCharacter.GetComponent<Inventory>().Item["Dagger"].isMax())
							{
								playerCharacter.GetComponent<Inventory>().Item["Dagger"].Count++;
								SoundManager.Instance.Play(systemShopBuy);
								playerCharacter.CurrentMoney -= itemPrice[itemSelection];
							}
							break;
					}
				}
			}

			controller = tempController;

			isClicked = true;
		}
	}
}
