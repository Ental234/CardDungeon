using UnityEngine;

public abstract class ItemData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemName;
    [TextArea] public string description;
    public Sprite icon;
    public ItemType itemType;
    public ItemRarity rarity = ItemRarity.Common;
}
