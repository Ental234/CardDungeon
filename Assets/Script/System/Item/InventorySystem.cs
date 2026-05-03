using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public static InventorySystem Instance;

    [Header("Settings")]
    public int maxSlots = 10;

    [Header("References")]
    public UnitStats playerStats;
    public GameObject droppedItemPrefab;

    // 인벤토리
    private List<ItemData> items = new List<ItemData>();

    // 장착 슬롯
    private EquipmentData equippedWeapon;
    private EquipmentData equippedArmor;
    private EquipmentData equippedAccessory;

    public List<ItemData> Items => items;
    public EquipmentData EquippedWeapon => equippedWeapon;
    public EquipmentData EquippedArmor => equippedArmor;
    public EquipmentData EquippedAccessory => equippedAccessory;

    public event System.Action OnInventoryChanged;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // 아이템 추가 (꽉 찼으면 드롭)
    public bool AddItem(ItemData item)
    {
        if (items.Count >= maxSlots)
        {
            DropItem(item, playerStats.transform.position);
            Debug.Log($"인벤토리가 꽉 찼습니다. {item.itemName} 드롭!");
            return false;
        }

        items.Add(item);
        OnInventoryChanged?.Invoke();
        return true;
    }

    public void RemoveItem(ItemData item)
    {
        items.Remove(item);
        OnInventoryChanged?.Invoke();
    }

    // 장비 장착
    public void EquipItem(EquipmentData equipment)
    {
        EquipmentData current = GetEquippedBySlot(equipment.slot);
        if (current == equipment) return; // 이미 장착된 아이템 중복 방지

        // 기존 장비 해제 후 인벤토리로 반환
        if (current != null)
        {
            current.OnUnequip(playerStats);
            AddItem(current);
        }

        // 인벤토리에서 제거 후 장착
        RemoveItem(equipment);
        SetEquippedBySlot(equipment.slot, equipment);
        equipment.OnEquip(playerStats);

        OnInventoryChanged?.Invoke();
        Debug.Log($"[장착] {equipment.itemName}");
    }

    // 장비 해제 → 인벤토리로
    public void UnequipItem(EquipmentSlot slot)
    {
        EquipmentData current = GetEquippedBySlot(slot);
        if (current == null) return;

        current.OnUnequip(playerStats);
        SetEquippedBySlot(slot, null);

        // 인벤토리 꽉 찼으면 드롭
        AddItem(current);

        OnInventoryChanged?.Invoke();
        Debug.Log($"[해제] {current.itemName}");
    }

    // 소비 아이템 사용
    public void UseConsumable(ConsumableData consumable)
    {
        consumable.Use(playerStats);
        RemoveItem(consumable);
        Debug.Log($"[사용] {consumable.itemName}");
    }

    // 월드에 아이템 드롭
    public void DropItem(ItemData item, Vector2 position)
    {
        if (droppedItemPrefab == null) return;

        GameObject obj = Instantiate(droppedItemPrefab, position, Quaternion.identity);
        DroppedItem dropped = obj.GetComponent<DroppedItem>();
        if (dropped != null) dropped.Initialize(item);
    }

    private EquipmentData GetEquippedBySlot(EquipmentSlot slot)
    {
        switch (slot)
        {
            case EquipmentSlot.Weapon:    return equippedWeapon;
            case EquipmentSlot.Armor:     return equippedArmor;
            case EquipmentSlot.Accessory: return equippedAccessory;
            default: return null;
        }
    }

    private void SetEquippedBySlot(EquipmentSlot slot, EquipmentData data)
    {
        switch (slot)
        {
            case EquipmentSlot.Weapon:    equippedWeapon    = data; break;
            case EquipmentSlot.Armor:     equippedArmor     = data; break;
            case EquipmentSlot.Accessory: equippedAccessory = data; break;
        }
    }
}
