using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Game Data/Item Database")]
public class ItemDatabase : ScriptableObject
{
    [Header("All Items")]
    public List<ItemData> allItems = new List<ItemData>();

    // 상자 등급에 맞는 아이템 범위 반환
    public ItemData GetRandomItemByChestGrade(ChestGrade grade)
    {
        List<ItemData> pool = new List<ItemData>();

        foreach (ItemData item in allItems)
        {
            if (IsInGradeRange(item.rarity, grade))
                pool.Add(item);
        }

        if (pool.Count == 0)
        {
            Debug.LogWarning($"[ItemDatabase] {grade} 등급에 해당하는 아이템이 없습니다.");
            return null;
        }

        return pool[Random.Range(0, pool.Count)];
    }

    // 상자 등급 → 드롭 가능 아이템 등급 범위 매핑
    private bool IsInGradeRange(ItemRarity rarity, ChestGrade grade)
    {
        switch (grade)
        {
            case ChestGrade.Normal:
                return rarity == ItemRarity.Common || rarity == ItemRarity.Uncommon;
            case ChestGrade.Rare:
                return rarity == ItemRarity.Uncommon || rarity == ItemRarity.Rare;
            case ChestGrade.Boss:
                return rarity == ItemRarity.Rare || rarity == ItemRarity.Epic || rarity == ItemRarity.Legendary;
            default:
                return false;
        }
    }
}
