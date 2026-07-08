public class CraftManager
{
    public static void Craft(ReceiptData receipt, Inventory inventory)
    {
        if (CanCraft(receipt, inventory))
        {
            foreach (Ingredient ingredient in receipt.ListOfIngredients)
            {
                inventory.RemoveItem(ingredient.ItemData, ingredient.Amount);
            }
            inventory.AddItem(receipt.ResultItem);
        }
    }

    private static bool CanCraft(ReceiptData receipt, Inventory inventory)
    {
        foreach (Ingredient ingredient in receipt.ListOfIngredients)
        {
            if (!inventory.HasItem(ingredient.ItemData, ingredient.Amount))
            {
                return false;
            }
        }
        return true;
    }
}
