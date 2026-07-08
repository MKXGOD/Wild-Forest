using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ItemPickup : MonoBehaviour
{
    [SerializeField] private ItemData ItemData;
    [SerializeField] private int Amount = 1;

    private SpriteRenderer spriteRenderer;

    public void Initialize(ItemData itemData, int amount)
    {
        ItemData = itemData;
        Amount = amount;

        if (ItemData != null)
        {
            GetComponent<SpriteRenderer>().sprite = ItemData.Icon;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerController>();
        if (player == null) return;
    
        int remaining = player.Inventory.AddItem(ItemData, Amount);
    
        if (remaining <= 0)
        {
            Destroy(gameObject);
        }
        else
        {
            Amount = remaining;
        }
    }
}
