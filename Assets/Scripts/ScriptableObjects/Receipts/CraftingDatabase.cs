using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Receipts/CraftingDatabase")]
public class CraftingDatabase : ScriptableObject
{
    public List<ReceiptData> Recipes;
}
