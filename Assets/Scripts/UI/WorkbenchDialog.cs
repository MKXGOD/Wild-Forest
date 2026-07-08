using System.Collections.Generic;
using UnityEngine;

public class WorkbenchDialog : MonoBehaviour
{
    [SerializeField] private ReceipSlot receiptSlotPrefab;
    [SerializeField] private Transform content;

    private List<ReceipSlot> _slots = new();

    public void Init(ReceiptData[] receipts, Inventory playerInventory)
    {
        // Пока только один слот, поэтому хардкод, что если есть слоты, то не создаем новые
        if (_slots.Count > 0)
        {
            return;
        }

        foreach (var receipt in receipts)
        {
            var slot = Instantiate(receiptSlotPrefab, content);
            slot.Init(receipt, playerInventory);
            _slots.Add(slot);
        }
    }
}
