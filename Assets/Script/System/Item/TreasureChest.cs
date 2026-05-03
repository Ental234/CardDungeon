using UnityEngine;

public class TreasureChest : MonoBehaviour, IInteractable
{
    [Header("Settings")]
    public ChestGrade grade = ChestGrade.Normal;
    public int dropCount = 1;
    public float dropSpread = 0.8f;
    public float destroyDelay = 2f; // 열린 후 사라지기까지 시간

    [Header("References")]
    public ItemDatabase itemDatabase;
    public GameObject droppedItemPrefab;

    [Header("Visuals")]
    public Sprite openedSprite; // 열린 상자 스프라이트

    private bool isOpened = false;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Interact()
    {
        if (isOpened) return;
        Open();
    }

    public string GetPromptText()
    {
        return isOpened ? "" : "F  열기";
    }

    private void Open()
    {
        isOpened = true;

        // 스프라이트 교체
        if (openedSprite != null && spriteRenderer != null)
            spriteRenderer.sprite = openedSprite;

        // 아이템 드롭
        for (int i = 0; i < dropCount; i++)
        {
            ItemData item = itemDatabase?.GetRandomItemByChestGrade(grade);
            if (item == null) continue;

            // 상자 주변 랜덤 위치에 스폰
            Vector2 randomOffset = Random.insideUnitCircle * dropSpread;
            Vector2 spawnPos = (Vector2)transform.position + randomOffset;

            GameObject obj = Instantiate(droppedItemPrefab, spawnPos, Quaternion.identity);
            DroppedItem dropped = obj.GetComponent<DroppedItem>();
            if (dropped != null) dropped.Initialize(item);
        }

        Destroy(gameObject, destroyDelay);
    }
}
