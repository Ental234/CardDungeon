using UnityEngine;

[CreateAssetMenu(fileName = "New Equipment", menuName = "Game Data/Item/Equipment")]
public class EquipmentData : ItemData
{
    [Header("Equipment Settings")]
    public EquipmentSlot slot;

    [Header("Health & Defense")]
    public float bonusMaxHealth = 0f;
    public float bonusHealthRegen = 0f;
    public float bonusDefense = 0f;
    public float bonusDamageReduction = 0f;

    [Header("Mana & Utility")]
    public float bonusMaxMana = 0f;
    public float bonusManaRegen = 0f;
    public float bonusDrawSpeed = 0f;

    [Header("Combat & Move")]
    public float bonusAttackDamage = 0f;
    public float bonusMoveSpeed = 0f;
    public float bonusDashCooldown = 0f;

    [Header("Card")]
    public float bonusMaxHandSize = 0f;
    public float bonusStartHandCount = 0f;
    public float bonusCastRange = 0f;
    public float bonusAoeRadius = 0f;

    public void OnEquip(UnitStats target)
    {
        if (bonusMaxHealth != 0f)        target.ApplyBuff(BuffTarget.MaxHealth,       bonusMaxHealth,        0, true);
        if (bonusHealthRegen != 0f)      target.ApplyBuff(BuffTarget.HealthRegen,     bonusHealthRegen,      0, true);
        if (bonusDefense != 0f)          target.ApplyBuff(BuffTarget.Defense,         bonusDefense,          0, true);
        if (bonusDamageReduction != 0f)  target.ApplyBuff(BuffTarget.DamageReduction, bonusDamageReduction,  0, true);
        if (bonusMaxMana != 0f)          target.ApplyBuff(BuffTarget.MaxMana,         bonusMaxMana,          0, true);
        if (bonusManaRegen != 0f)        target.ApplyBuff(BuffTarget.ManaRegen,       bonusManaRegen,        0, true);
        if (bonusDrawSpeed != 0f)        target.ApplyBuff(BuffTarget.DrawSpeed,       bonusDrawSpeed,        0, true);
        if (bonusAttackDamage != 0f)     target.ApplyBuff(BuffTarget.AttackDamage,    bonusAttackDamage,     0, true);
        if (bonusMoveSpeed != 0f)        target.ApplyBuff(BuffTarget.MoveSpeed,       bonusMoveSpeed,        0, true);
        if (bonusDashCooldown != 0f)     target.ApplyBuff(BuffTarget.DashCooldown,    bonusDashCooldown,     0, true);
        if (bonusMaxHandSize != 0f)      target.ApplyBuff(BuffTarget.MaxHandSize,     bonusMaxHandSize,      0, true);
        if (bonusStartHandCount != 0f)   target.ApplyBuff(BuffTarget.StartHandCount,  bonusStartHandCount,   0, true);
        if (bonusCastRange != 0f)        target.ApplyBuff(BuffTarget.CastRange,       bonusCastRange,        0, true);
        if (bonusAoeRadius != 0f)        target.ApplyBuff(BuffTarget.AoeRadius,       bonusAoeRadius,        0, true);
    }

    public void OnUnequip(UnitStats target)
    {
        if (bonusMaxHealth != 0f)        target.ApplyBuff(BuffTarget.MaxHealth,       -bonusMaxHealth,        0, true);
        if (bonusHealthRegen != 0f)      target.ApplyBuff(BuffTarget.HealthRegen,     -bonusHealthRegen,      0, true);
        if (bonusDefense != 0f)          target.ApplyBuff(BuffTarget.Defense,         -bonusDefense,          0, true);
        if (bonusDamageReduction != 0f)  target.ApplyBuff(BuffTarget.DamageReduction, -bonusDamageReduction,  0, true);
        if (bonusMaxMana != 0f)          target.ApplyBuff(BuffTarget.MaxMana,         -bonusMaxMana,          0, true);
        if (bonusManaRegen != 0f)        target.ApplyBuff(BuffTarget.ManaRegen,       -bonusManaRegen,        0, true);
        if (bonusDrawSpeed != 0f)        target.ApplyBuff(BuffTarget.DrawSpeed,       -bonusDrawSpeed,        0, true);
        if (bonusAttackDamage != 0f)     target.ApplyBuff(BuffTarget.AttackDamage,    -bonusAttackDamage,     0, true);
        if (bonusMoveSpeed != 0f)        target.ApplyBuff(BuffTarget.MoveSpeed,       -bonusMoveSpeed,        0, true);
        if (bonusDashCooldown != 0f)     target.ApplyBuff(BuffTarget.DashCooldown,    -bonusDashCooldown,     0, true);
        if (bonusMaxHandSize != 0f)      target.ApplyBuff(BuffTarget.MaxHandSize,     -bonusMaxHandSize,      0, true);
        if (bonusStartHandCount != 0f)   target.ApplyBuff(BuffTarget.StartHandCount,  -bonusStartHandCount,   0, true);
        if (bonusCastRange != 0f)        target.ApplyBuff(BuffTarget.CastRange,       -bonusCastRange,        0, true);
        if (bonusAoeRadius != 0f)        target.ApplyBuff(BuffTarget.AoeRadius,       -bonusAoeRadius,        0, true);
    }
}
