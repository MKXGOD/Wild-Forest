using UnityEngine;

[CreateAssetMenu(menuName = "Items/Tool")]
public class ToolItemData : ItemData
{
    public override void Use(PlayerController player)
    {
        Debug.Log($"{Name} нельзя использовать");
    }
}
