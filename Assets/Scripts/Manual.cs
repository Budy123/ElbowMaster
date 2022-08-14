using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Manual : MonoBehaviour
{
	[System.Serializable] public class ManualText
	{
		public Sprite[] sprite;
		public string[] Text;
	}

	[HideInInspector] public int selection = -1;
	[HideInInspector] public int currentPage = 1; 
	[HideInInspector] public int maxPage = 0;

	[SerializeField] private SpriteRenderer displayImage;
	[SerializeField] private TMPro.TextMeshPro displayText;
	[SerializeField] private TMPro.TextMeshPro displayCurrentPage;
	[SerializeField] private TMPro.TextMeshPro displayMaxPage;

	[SerializeField] private ManualText controllerManual;
	[SerializeField] private ManualText moveManual;
	[SerializeField] private ManualText inventoryManual;
	[SerializeField] private ManualText bowManual;
	[SerializeField] private ManualText arrowManual;
	[SerializeField] private ManualText specialArrowManual;
	[SerializeField] private ManualText itemManual;
	[SerializeField] private ManualText gameManual;

	// Update is called once per frame
	void Update()
	{
		if(selection >= 0)
		{
			if(selection == 0)
			{
				if(controllerManual.sprite.Length > 0 && controllerManual.sprite[currentPage - 1] != null) { displayImage.sprite = controllerManual.sprite[currentPage - 1]; }
				if (controllerManual.Text.Length > 0) { displayText.text = controllerManual.Text[currentPage - 1].Replace("\\n", "\n"); }
				displayCurrentPage.text = currentPage + "/";
				displayMaxPage.text = controllerManual.Text.Length + "";
				maxPage = controllerManual.Text.Length - 1;
			}
			else if (selection == 1)
			{
				if (moveManual.sprite.Length > 0 && moveManual.sprite[currentPage - 1] != null) { displayImage.sprite = moveManual.sprite[currentPage - 1]; }
				if (moveManual.Text.Length > 0) { displayText.text = moveManual.Text[currentPage - 1].Replace("\\n", "\n"); }
				displayCurrentPage.text = currentPage + "/";
				displayMaxPage.text = moveManual.Text.Length + "";
				maxPage = moveManual.Text.Length - 1;
			}
			else if (selection == 2)
			{
				if (inventoryManual.sprite.Length > 0 && inventoryManual.sprite[currentPage - 1] != null) { displayImage.sprite = inventoryManual.sprite[currentPage - 1]; }
				if (inventoryManual.Text.Length > 0) { displayText.text = inventoryManual.Text[currentPage - 1].Replace("\\n", "\n"); }
				displayCurrentPage.text = currentPage + "/";
				displayMaxPage.text = inventoryManual.Text.Length + "";
				maxPage = inventoryManual.Text.Length - 1;
			}
			else if (selection == 3)
			{
				if (bowManual.sprite.Length > 0 && bowManual.sprite[currentPage - 1] != null) { displayImage.sprite = bowManual.sprite[currentPage - 1]; }
				if (bowManual.Text.Length > 0) { displayText.text = bowManual.Text[currentPage - 1].Replace("\\n", "\n"); }
				displayCurrentPage.text = currentPage + "/";
				displayMaxPage.text = bowManual.Text.Length + "";
				maxPage = bowManual.Text.Length - 1;
			}
			else if (selection == 4)
			{
				if (arrowManual.sprite.Length > 0 && arrowManual.sprite[currentPage - 1] != null) { displayImage.sprite = arrowManual.sprite[currentPage - 1]; }
				if (arrowManual.Text.Length > 0) { displayText.text = arrowManual.Text[currentPage - 1].Replace("\\n", "\n"); }
				displayCurrentPage.text = currentPage + "/";
				displayMaxPage.text = arrowManual.Text.Length + "";
				maxPage = arrowManual.Text.Length - 1;
			}
			else if (selection == 5)
			{
				if (specialArrowManual.sprite.Length > 0 && specialArrowManual.sprite[currentPage - 1] != null) { displayImage.sprite = specialArrowManual.sprite[currentPage - 1]; }
				if (specialArrowManual.Text.Length > 0) { displayText.text = specialArrowManual.Text[currentPage - 1].Replace("\\n", "\n"); }
				displayCurrentPage.text = currentPage + "/";
				displayMaxPage.text = specialArrowManual.Text.Length + "";
				maxPage = specialArrowManual.Text.Length - 1;
			}
			else if (selection == 6)
			{
				if (itemManual.sprite.Length > 0 && itemManual.sprite[currentPage - 1] != null) { displayImage.sprite = itemManual.sprite[currentPage - 1]; }
				if (itemManual.Text.Length > 0) { displayText.text = itemManual.Text[currentPage - 1].Replace("\\n", "\n"); }
				displayCurrentPage.text = currentPage + "/";
				displayMaxPage.text = itemManual.Text.Length + "";
				maxPage = itemManual.Text.Length - 1;
			}
			else if (selection == 7)
			{
				if (gameManual.sprite.Length > 0 && gameManual.sprite[currentPage - 1] != null) { displayImage.sprite = gameManual.sprite[currentPage - 1]; }
				if (gameManual.Text.Length > 0) { displayText.text = gameManual.Text[currentPage - 1].Replace("\\n", "\n"); }
				displayCurrentPage.text = currentPage + "/";
				displayMaxPage.text = gameManual.Text.Length + "";
				maxPage = gameManual.Text.Length - 1;
			}
		}
	}
}
