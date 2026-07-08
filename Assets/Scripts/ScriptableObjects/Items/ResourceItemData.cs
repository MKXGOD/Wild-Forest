using UnityEngine;

[CreateAssetMenu(menuName = "Items/Resource")]
public class ResourceItemData : ItemData
{
    public override void Use(PlayerController player)
    {
        Debug.Log($"{Name} нельзя использовать");
    }
}