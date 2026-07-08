using UnityEngine;

[CreateAssetMenu(menuName = "Items/Food")]
public class FoodItemData : ItemData
{
    public int HealAmount;

    public override void Use(PlayerController player)
    {
        player.Heal(HealAmount);
    }
}