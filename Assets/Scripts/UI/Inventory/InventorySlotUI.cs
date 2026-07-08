using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMPro.TextMeshProUGUI amountText;

    public void Set(ItemData item, int amount)
    {
        if (item == null || amount <= 0)
        {
            icon.enabled = false;
            amountText.text = "";
            return;
        }

        icon.enabled = true;
        icon.sprite = item.Icon;

        Debug.Log($"Setting slot UI: {item.Name} x{amount}");

        amountText.text = amount > 0 ? amount.ToString() : "";
    }
}