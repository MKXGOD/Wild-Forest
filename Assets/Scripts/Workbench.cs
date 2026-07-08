using UnityEngine;

public class Workbench : MonoBehaviour, IInteractable
{
    [SerializeField] private CraftingDatabase craftingDatabase;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private WorkbenchDialog workbenchDialog;

    public void Interact()
    {
        if (workbenchDialog.gameObject.activeSelf) return;
        
        workbenchDialog.gameObject.SetActive(true);
        var recipes = craftingDatabase.Recipes.ToArray();
        var inventory = playerController.Inventory;
        workbenchDialog.Init(recipes, inventory);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            workbenchDialog.gameObject.SetActive(false);
        }
    }
}
