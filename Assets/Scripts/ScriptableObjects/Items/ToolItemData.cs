using UnityEngine;

[CreateAssetMenu(menuName = "Items/Tool")]
public class ToolItemData : ItemData
{
    public override bool Use(PlayerController player)
    {
        Debug.Log($"{Name} нельзя использовать");
        return false;
    }
}
