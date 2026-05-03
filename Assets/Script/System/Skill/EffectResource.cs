using UnityEngine;

public class EffectResource : SkillEffect
{
    // BuffTarget에는 없는 '즉발성' 자원들
    public enum ResourceType { Health, Mana, Armor }

    [Header("Resource Settings")]
    public ResourceType resourceType; 
    public float baseAmount = 10f;    
    public float statScaling = 0.2f;  

    protected override void OnApply(UnitStats target)
    {
        float amount = baseAmount;
        if (ownerStats != null)
            amount += ownerStats.GetFinalDamage() * statScaling;

        switch (resourceType)
        {
            case ResourceType.Health:
                if (amount >= 0) target.Heal(amount);
                else target.TakeDamage(-amount); // 음수면 데미지
                break;

            case ResourceType.Mana:
                // UnitStats에 마나 회복 함수가 없으므로 직접 계산
                // (currentMana는 private set이라 접근 불가하면 UnitStats에 함수 추가 필요)
                // 하지만 아까 AddArmor는 있는데 RestoreMana는 없었음.
                // 임시로 UseMana(-amount)를 쓰거나, UnitStats에 RestoreMana 추가 필요.
                 target.HealMana(amount); // (아래 설명 참조)
                break;

            case ResourceType.Armor:
                target.AddArmor(amount);
                break;
        }
    }
}