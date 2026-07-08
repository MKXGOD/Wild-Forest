using UnityEngine;

[CreateAssetMenu(menuName = "Receipts/Receipt")]
public class ReceiptData : ScriptableObject
{
    public string Name;
    public Ingredient[] ListOfIngredients;
    public ItemData ResultItem;
}

[System.Serializable]
public class Ingredient
{
    public ItemData ItemData;
    public int Amount;
}
