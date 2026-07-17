using UnityEngine;

[CreateAssetMenu(menuName = "Items/Building")]
public class BuildingItemData : ItemData
{
    public GameObject BuildingPrefab;
    public override bool Use(PlayerController player)
    {
        player.BuildingPlacementController.StartPlacement(BuildingPrefab, this, player.Inventory);
        return false;
    }
}
