using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class TooltipUI : MonoBehaviour
{
    public static TooltipUI Instance;

    [Header("References")]
    public GameObject panel;
    public Image itemIcon;
    public TMP_Text itemNameText;
    public TMP_Text rarityText;
    public TMP_Text statsText;
    public TMP_Text descriptionText;

    [Header("Settings")]
    public Vector2 offset = new Vector2(15f, -15f);

    private RectTransform rectTransform;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        rectTransform = GetComponent<RectTransform>();

        // 툴팁이 마우스 이벤트를 가로채지 않도록 설정 (깜빡임 방지)
        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        cg.interactable = false;

        Hide();
    }

    private void Update()
    {
        FollowMouse();
    }

    private void FollowMouse()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        rectTransform.position = new Vector3(
            mousePos.x + offset.x,
            mousePos.y + offset.y,
            0f
        );
    }

    public void Show(ItemData data)
    {
        if (data == null) return;

        // 아이콘
        if (itemIcon != null)
        {
            itemIcon.sprite = data.icon;
            itemIcon.enabled = data.icon != null;
        }

        // 이름
        if (itemNameText != null)
            itemNameText.text = data.itemName;

        // 등급
        if (rarityText != null)
        {
            rarityText.text = data.rarity.ToString();
            rarityText.color = GetRarityColor(data.rarity);
        }

        // 능력치
        if (statsText != null)
            statsText.text = BuildStatsText(data);

        // 설명
        if (descriptionText != null)
            descriptionText.text = data.description;

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private string BuildStatsText(ItemData data)
    {
        if (data is EquipmentData eq)
        {
            var sb = new System.Text.StringBuilder();
            if (eq.bonusMaxHealth != 0)       sb.AppendLine($"최대 HP  {Sign(eq.bonusMaxHealth)}{eq.bonusMaxHealth}");
            if (eq.bonusHealthRegen != 0)     sb.AppendLine($"HP 재생  {Sign(eq.bonusHealthRegen)}{eq.bonusHealthRegen}");
            if (eq.bonusDefense != 0)         sb.AppendLine($"방어력  {Sign(eq.bonusDefense)}{eq.bonusDefense}");
            if (eq.bonusDamageReduction != 0) sb.AppendLine($"피해 감소  {Sign(eq.bonusDamageReduction)}{eq.bonusDamageReduction * 100f:F0}%");
            if (eq.bonusMaxMana != 0)         sb.AppendLine($"최대 MP  {Sign(eq.bonusMaxMana)}{eq.bonusMaxMana}");
            if (eq.bonusManaRegen != 0)       sb.AppendLine($"MP 재생  {Sign(eq.bonusManaRegen)}{eq.bonusManaRegen}");
            if (eq.bonusAttackDamage != 0)    sb.AppendLine($"공격력  {Sign(eq.bonusAttackDamage)}{eq.bonusAttackDamage}");
            if (eq.bonusMoveSpeed != 0)       sb.AppendLine($"이동속도  {Sign(eq.bonusMoveSpeed)}{eq.bonusMoveSpeed}");
            if (eq.bonusDrawSpeed != 0)       sb.AppendLine($"드로우 속도  {Sign(eq.bonusDrawSpeed)}{eq.bonusDrawSpeed}");
            if (eq.bonusDashCooldown != 0)    sb.AppendLine($"대쉬 쿨감  {Sign(eq.bonusDashCooldown)}{eq.bonusDashCooldown * 100f:F0}%");
            if (eq.bonusCastRange != 0)       sb.AppendLine($"사거리  {Sign(eq.bonusCastRange)}{eq.bonusCastRange}");
            if (eq.bonusAoeRadius != 0)       sb.AppendLine($"범위  {Sign(eq.bonusAoeRadius)}{eq.bonusAoeRadius}");
            if (eq.bonusMaxHandSize != 0)     sb.AppendLine($"최대 패  {Sign(eq.bonusMaxHandSize)}{eq.bonusMaxHandSize}");
            return sb.ToString().TrimEnd();
        }
        else if (data is ConsumableData con)
        {
            return con.effectType switch
            {
                ConsumableEffectType.Heal      => $"HP 회복  +{con.value}",
                ConsumableEffectType.HealMana  => $"MP 회복  +{con.value}",
                ConsumableEffectType.AddArmor  => $"방어도 획득  +{con.value}",
                ConsumableEffectType.StatBuff  => $"{con.buffTarget}  {Sign(con.value)}{con.value} ({con.buffDuration}초)",
                _ => ""
            };
        }
        return "";
    }

    private string Sign(float v) => v > 0 ? "+" : "";

    private Color GetRarityColor(ItemRarity rarity)
    {
        return rarity switch
        {
            ItemRarity.Common    => Color.white,
            ItemRarity.Uncommon  => new Color(0.4f, 1f, 0.4f),
            ItemRarity.Rare      => new Color(0.4f, 0.6f, 1f),
            ItemRarity.Epic      => new Color(0.8f, 0.4f, 1f),
            ItemRarity.Legendary => new Color(1f, 0.6f, 0.1f),
            _ => Color.white
        };
    }
}
