using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private InventorySlotUI[] slotUIs;
    [SerializeField] private PlayerController player;

    private Inventory inventory;

    private void Awake()
    {
        inventory = player.Inventory;
        inventory.OnChanged += Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            var slot = inventory.GetSlot(i);

            if (slot == null)
            {
                slotUIs[i].Set(null, 0);
                continue;
            }

            slotUIs[i].Set(slot.Item, slot.Amount);
        }
    }
}