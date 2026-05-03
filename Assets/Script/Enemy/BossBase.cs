using UnityEngine;
using System.Collections;

public abstract class BossBase : EnemyBase
{
    [Header("Boss Phases")]
    public BossPhase[] phases;
    public float transitionDuration = 1.5f;

    [Header("Enrage Visual")]
    public Color enrageColor = new Color(1f, 0.2f, 0.2f);

    private int currentPhaseIndex = 0;
    private bool isTransitioning = false;
    private float originalDamage;
    private float originalSpeed;
    private float originalAttackCooldown;

    protected override void Start()
    {
        base.Start();

        // 보스는 Named여도 색상 변경 없이 흰색 유지
        if (sr != null) sr.color = Color.white;

        originalDamage = stats.attackDamage;
        originalSpeed = stats.moveSpeed;
        originalAttackCooldown = attackCooldown;

        stats.OnHealthChanged += CheckPhaseTransition;
    }

    private void CheckPhaseTransition()
    {
        if (isTransitioning || phases == null || phases.Length == 0) return;
        if (currentPhaseIndex >= phases.Length) return;

        float ratio = stats.currentHealth / stats.GetFinalMaxHealth();

        if (ratio <= phases[currentPhaseIndex].healthThreshold)
        {
            StartCoroutine(PhaseTransitionRoutine(currentPhaseIndex));
            currentPhaseIndex++;
        }
    }

    private IEnumerator PhaseTransitionRoutine(int phaseIndex)
    {
        isTransitioning = true;
        stats.isInvincible = true;

        // 광폭화 플래시 연출 (흰색 ↔ 빨간색 반복)
        float elapsed = 0f;
        while (elapsed < transitionDuration)
        {
            float t = Mathf.PingPong(elapsed * 6f, 1f);
            if (sr != null) sr.color = Color.Lerp(Color.white, enrageColor, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // 광폭화 색상 유지
        if (sr != null) sr.color = enrageColor;

        // 스탯 적용
        ApplyPhaseStats(phases[phaseIndex]);

        // 하위 클래스 패턴 변경 알림
        OnPhaseChanged(phaseIndex);

        stats.isInvincible = false;
        isTransitioning = false;
    }

    private void ApplyPhaseStats(BossPhase phase)
    {
        stats.attackDamage = originalDamage * phase.damageMultiplier;
        stats.moveSpeed = originalSpeed * phase.speedMultiplier;
        attackCooldown = originalAttackCooldown * phase.attackCooldownMultiplier;
    }

    // 하위 클래스에서 페이즈별 패턴 변경 구현 (선택)
    protected virtual void OnPhaseChanged(int phaseIndex) { }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (stats != null)
            stats.OnHealthChanged -= CheckPhaseTransition;
    }
}
