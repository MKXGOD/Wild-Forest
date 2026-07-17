using UnityEngine;

public class Inventory
{
    private InventorySlot[] slots;

    public int Size => slots.Length;

    public System.Action OnChanged;

    public Inventory(int size)
    {
        slots = new InventorySlot[size];

        for (int i = 0; i < size; i++)
        {
            slots[i] = new InventorySlot();
        }
    }

    public int AddItem(ItemData item, int amount = 1)
    {
        int remaining = amount;
    
        // 1. добиваем стаки
        if (item.IsStackable)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                var slot = slots[i];
    
                if (slot.Item != item)
                    continue;
    
                int space = item.MaxStackSize - slot.Amount;
                if (space <= 0)
                    continue;
    
                int toAdd = Mathf.Min(space, remaining);
    
                slot.Amount += toAdd;
                remaining -= toAdd;

                
    
                if (remaining <= 0)
                {
                    OnChanged?.Invoke();
                    return 0;
                }
            }
        }
    
        // 2. кладем в пустые слоты
        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];
    
            if (!slot.IsEmpty)
                continue;
    
            int stack = item.IsStackable
                ? Mathf.Min(item.MaxStackSize, remaining)
                : 1;
    
            slot.Item = item;
            slot.Amount = stack;
    
            remaining -= stack;
    
            if (remaining <= 0)
            {
                OnChanged?.Invoke();
                return 0;
            }
        }

        // 3. что не влезло
        return remaining;
    }

    public void RemoveItem(ItemData item, int amount = 1)
    {
        int remaining = amount;

        for (int i = 0; i < slots.Length; i++)
        {
            var slot = slots[i];

            if (slot.Item != item)
                continue;

            int take = Mathf.Min(slot.Amount, remaining);

            slot.Amount -= take;
            remaining -= take;

            if (slot.Amount <= 0)
            {
                slot.Item = null;
                slot.Amount = 0;
            }

            if (remaining <= 0)
                return;
        }

        OnChanged?.Invoke();
    }

    public void UseItem(int index, PlayerController player)
    {
        var slot = GetSlot(index);
        if (slot == null || slot.IsEmpty)
            return;

        bool consumed = slot.Item.Use(player);

        if (consumed)
        {
            slot.Amount--;

            if (slot.Amount <= 0)
            {
                slot.Item = null;
                slot.Amount = 0;
            }
        }

        OnChanged?.Invoke();
    }

    public int GetTotalAmount(ItemData item)
    {
        int total = 0;

        foreach (var slot in slots)
        {
            if (slot.Item == item)
                total += slot.Amount;
        }

        return total;
    }

    public bool HasItem(ItemData item, int amount = 1)
    {
        return GetTotalAmount(item) >= amount;
    }

    public InventorySlot GetSlot(int index)
    {
        if (index < 0 || index >= slots.Length)
            return null;

        return slots[index];
    }
}
