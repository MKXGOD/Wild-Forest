using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IngredientSlot : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI amount;

    public void Init(Ingredient ingredient)
    {
        icon.sprite = ingredient.ItemData.Icon;
        amount.text = ingredient.Amount.ToString();
    }
}
