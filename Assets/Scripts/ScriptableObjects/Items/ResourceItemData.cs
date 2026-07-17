using UnityEngine;

[CreateAssetMenu(menuName = "Items/Resource")]
public class ResourceItemData : ItemData
{
    public override bool Use(PlayerController player)
    {
        Debug.Log($"{Name} нельзя использовать");
        return false;
    }
}