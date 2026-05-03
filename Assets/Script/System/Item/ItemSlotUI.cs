using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ItemSlotUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI References")]
    public Image iconImage;
    public Image backgroundImage;
    public TMP_Text itemNameText;

    [Header("Equipment Slot (장비 슬롯 전용)")]
    public bool isEquipmentSlot = false;
    public EquipmentSlot equipmentSlot;

    private ItemData itemData;

    public ItemData ItemData => itemData;

    public void SetItem(ItemData data)
    {
        itemData = data;

        if (data != null)
        {
            if (iconImage != null)
            {
                iconImage.sprite = data.icon;
                iconImage.enabled = true;
            }
            if (itemNameText != null) itemNameText.text = data.itemName;
        }
        else
        {
            Clear();
        }
    }

    public void Clear()
    {
        itemData = null;
        if (iconImage != null)
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
        }
        if (itemNameText != null) itemNameText.text = "";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (itemData != null && TooltipUI.Instance != null)
            TooltipUI.Instance.Show(itemData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (TooltipUI.Instance != null)
            TooltipUI.Instance.Hide();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (InventorySystem.Instance == null) return;

        // 장비 슬롯 클릭 → 해제
        if (isEquipmentSlot)
        {
            InventorySystem.Instance.UnequipItem(equipmentSlot);
            return;
        }

        // 인벤토리 슬롯 클릭 → 장착 or 사용
        if (itemData == null) return;

        if (itemData is EquipmentData equipment)
        {
            InventorySystem.Instance.EquipItem(equipment);
        }
        else if (itemData is ConsumableData consumable)
        {
            InventorySystem.Instance.UseConsumable(consumable);
        }
    }
}
