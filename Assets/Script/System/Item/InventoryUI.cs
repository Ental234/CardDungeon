using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject inventoryPanel;

    [Header("Inventory Slots (10개)")]
    public List<ItemSlotUI> inventorySlots;

    [Header("Equipment Slots")]
    public ItemSlotUI weaponSlot;
    public ItemSlotUI armorSlot;
    public ItemSlotUI accessorySlot;

    private bool isOpen = false;

    private void Start()
    {
        if (inventoryPanel != null) inventoryPanel.SetActive(false);

        foreach (var slot in inventorySlots) slot.Clear();
        if (weaponSlot != null) weaponSlot.Clear();
        if (armorSlot != null) armorSlot.Clear();
        if (accessorySlot != null) accessorySlot.Clear();

        if (InventorySystem.Instance != null)
            InventorySystem.Instance.OnInventoryChanged += RefreshUI;
    }

    private void OnDestroy()
    {
        if (InventorySystem.Instance != null)
            InventorySystem.Instance.OnInventoryChanged -= RefreshUI;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.iKey.wasPressedThisFrame)
            ToggleInventory();

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && isOpen)
            ToggleInventory();
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;
        if (inventoryPanel != null) inventoryPanel.SetActive(isOpen);
        if (isOpen) RefreshUI();
        else TooltipUI.Instance?.Hide();

        // 인벤토리 열릴 때 시간 정지 (선택 사항)
        // Time.timeScale = isOpen ? 0f : 1f;
    }

    public void RefreshUI()
    {
        if (InventorySystem.Instance == null) return;

        // 인벤토리 슬롯 갱신
        var items = InventorySystem.Instance.Items;
        for (int i = 0; i < inventorySlots.Count; i++)
        {
            if (i < items.Count)
                inventorySlots[i].SetItem(items[i]);
            else
                inventorySlots[i].Clear();
        }

        // 장비 슬롯 갱신
        if (weaponSlot != null)    weaponSlot.SetItem(InventorySystem.Instance.EquippedWeapon);
        if (armorSlot != null)     armorSlot.SetItem(InventorySystem.Instance.EquippedArmor);
        if (accessorySlot != null) accessorySlot.SetItem(InventorySystem.Instance.EquippedAccessory);
    }
}
