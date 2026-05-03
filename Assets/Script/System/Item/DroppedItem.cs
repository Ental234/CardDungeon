using UnityEngine;

public class DroppedItem : MonoBehaviour, IInteractable
{
    private ItemData itemData;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Initialize(ItemData data)
    {
        this.itemData = data;
        if (spriteRenderer != null && data.icon != null)
            spriteRenderer.sprite = data.icon;
    }

    public void Interact()
    {
        if (itemData == null) return;
        if (InventorySystem.Instance == null) return;

        if (InventorySystem.Instance.AddItem(itemData))
            Destroy(gameObject);
    }

    public string GetPromptText() => $"F  {itemData?.itemName} 줍기";
}
