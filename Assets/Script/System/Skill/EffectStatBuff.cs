using UnityEngine;

public class EffectStatBuff : SkillEffect
{
    [Header("Buff Settings")]
    public BuffTarget targetStat; // UnitStats에 있는 그 Enum 그대로 사용!
    public float baseAmount = 5f; // 증가량 (음수면 감소)
    public float statScaling = 0.0f; // 내 공격력 계수

    // 장판 틱 주기(0.5초)보다 살짝 길게 설정 (0.6초)
    // 장판 위에 있으면 계속 갱신되고, 나가면 0.6초 뒤 사라짐
    public float buffDuration = 0.6f; 

    protected override void OnApply(UnitStats target)
    {
        if (targetStat == BuffTarget.None) return;

        float amount = baseAmount;
        if (ownerStats != null)
            amount += ownerStats.GetFinalDamage() * statScaling;

        // UnitStats에 이미 있는 함수 활용!
        // isPermanent = false (일시적 버프)
        target.ApplyBuff(targetStat, amount, buffDuration, false);
    }
}