using UnityEngine;

[CreateAssetMenu(fileName = "New Stat Passive", menuName = "Game Data/Passive/Stat Bonus")]
public class StatBonusPassive : PassiveData
{
    [Header("Health & Defense")]
    public float bonusHealth = 0;
    public float bonusHealthRegen = 0;
    public float bonusDefense = 0;
    public float bonusDamageReduction = 0; // 0.1 = 10% 감소

    [Header("Mana & Utility")]
    public float bonusMaxMana = 0;
    public float bonusManaRegen = 0;
    public float bonusDrawSpeed = 0; // 0.5 = 속도 50% 증가

    [Header("Combat & Move")]
    public float bonusAttackDamage = 0;
    public float bonusMoveSpeed = 0;
    public float bonusDashCooldown = 0; // 0.1 = 쿨타임 10% 감소

    public override void OnEquip(UnitStats targetStats)
    {
        // 0이 아닌 것만 쏙쏙 골라서 적용 (isPermanent = true)
        if (bonusHealth != 0) targetStats.ApplyBuff(BuffTarget.MaxHealth, bonusHealth, 0, true);
        if (bonusHealthRegen != 0) targetStats.ApplyBuff(BuffTarget.HealthRegen, bonusHealthRegen, 0, true);
        
        if (bonusDefense != 0) targetStats.ApplyBuff(BuffTarget.Defense, bonusDefense, 0, true);
        if (bonusDamageReduction != 0) targetStats.ApplyBuff(BuffTarget.DamageReduction, bonusDamageReduction, 0, true);

        if (bonusMaxMana != 0) targetStats.ApplyBuff(BuffTarget.MaxMana, bonusMaxMana, 0, true);
        if (bonusManaRegen != 0) targetStats.ApplyBuff(BuffTarget.ManaRegen, bonusManaRegen, 0, true);
        if (bonusDrawSpeed != 0) targetStats.ApplyBuff(BuffTarget.DrawSpeed, bonusDrawSpeed, 0, true);

        if (bonusAttackDamage != 0) targetStats.ApplyBuff(BuffTarget.AttackDamage, bonusAttackDamage, 0, true);
        if (bonusMoveSpeed != 0) targetStats.ApplyBuff(BuffTarget.MoveSpeed, bonusMoveSpeed, 0, true);
        if (bonusDashCooldown != 0) targetStats.ApplyBuff(BuffTarget.DashCooldown, bonusDashCooldown, 0, true);

        Debug.Log($"[Passive] {passiveName} 적용 완료");
    }

    public override void OnUnequip(UnitStats targetStats)
    {
        // 나중에 장비 해제 기능이 생기면 여기서 -값을 ApplyBuff 하면 됩니다.
    }
}