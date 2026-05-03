using UnityEngine;

public class EffectDamage : SkillEffect
{
    public float baseDamage = 10f;
    public float statScaling = 0.5f; // 공격력 계수

    protected override void OnApply(UnitStats target)
    {
        float damage = baseDamage;
        if (ownerStats != null)
            damage += ownerStats.GetFinalDamage() * statScaling;

        target.TakeDamage(damage);
    }
}