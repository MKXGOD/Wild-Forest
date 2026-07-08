using UnityEngine;

public abstract class ItemData : ScriptableObject
{
    public string Id;
    public string Name;
    public Sprite Icon;
    public bool IsStackable;
    public int MaxStackSize = 99;

    public abstract void Use(PlayerController player);
}
