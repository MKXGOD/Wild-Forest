using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class ReceipSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI receiptName;
    [SerializeField] private Image resultImage;
    [SerializeField] private GameObject ingredientsContainer;
    [SerializeField] private IngredientSlot ingredientSlotPrefab;

    private ReceiptData receiptData;
    private Inventory inventory;

    public void Init(ReceiptData receipt, Inventory inventory)
    {
        receiptName.text = receipt.Name;
        resultImage.sprite = receipt.ResultItem.Icon;

        receiptData = receipt;
        this.inventory = inventory;

        foreach (var ingredient in receipt.ListOfIngredients)
        {
            var ingredientSlot = Instantiate(ingredientSlotPrefab, ingredientsContainer.transform);
            ingredientSlot.Init(ingredient);
        }
    }

    public void Craft()
    {
        CraftManager.Craft(receiptData, inventory);
    }
}
