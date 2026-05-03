using UnityEngine;
using System.Collections;

public enum PatternSelectMode { Sequential, RandomWeighted }

[System.Serializable]
public class BossPhaseConfig
{
    [Range(0f, 1f)]
    [Tooltip("이 체력% 이하로 떨어지면 전환. phases[0]은 초기 페이즈이므로 무시됨.")]
    public float healthThreshold = 0.5f;

    public BossPattern[] patterns;
    public PatternSelectMode patternSelectMode = PatternSelectMode.Sequential;

    [Tooltip("공격력 배율")]
    public float damageMultiplier = 1f;

    [Tooltip("이동속도 배율")]
    public float speedMultiplier = 1f;

    [Tooltip("공격 쿨타임 배율 (낮을수록 빠름)")]
    [Range(0.1f, 1f)]
    public float attackCooldownMultiplier = 1f;
}

public class BossController : MonoBehaviour
{
    [Header("Phases")]
    [Tooltip("phases[0] = 초기 페이즈. phases[1]부터 healthThreshold로 전환 감지.")]
    public BossPhaseConfig[] phases;

    [Header("Phase Transition")]
    public float transitionDuration = 1.5f;
    public Color enrageColor = new Color(1f, 0.2f, 0.2f);

    // 외부 접근용 (패턴에서 보스 정보 참조 시 사용)
    public UnitStats Stats => stats;
    public Transform Player => player;
    public int ActivePhaseIndex => activePhaseIndex;

    private UnitStats stats;
    private SpriteRenderer sr;
    private EnemyBase enemyBase;
    private Transform player;

    private int activePhaseIndex = 0;
    private int nextPhaseToCheck = 1;
    private bool isTransitioning = false;

    private float originalDamage;
    private float originalSpeed;
    private float originalAttackCooldown;

    private int[] sequentialIndices;

    private void Awake()
    {
        stats = GetComponent<UnitStats>();
        sr = GetComponent<SpriteRenderer>();
        enemyBase = GetComponent<EnemyBase>();
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        originalDamage = stats.attackDamage;
        originalSpeed = stats.moveSpeed;
        originalAttackCooldown = enemyBase != null ? enemyBase.attackCooldown : 2f;

        if (phases != null)
            sequentialIndices = new int[phases.Length];

        stats.OnHealthChanged += CheckPhaseTransition;
        StartCoroutine(PatternLoop());
    }

    private void CheckPhaseTransition()
    {
        if (isTransitioning || phases == null) return;
        if (nextPhaseToCheck >= phases.Length) return;

        float ratio = stats.currentHealth / stats.GetFinalMaxHealth();
        if (ratio <= phases[nextPhaseToCheck].healthThreshold)
        {
            int idx = nextPhaseToCheck;
            nextPhaseToCheck++;
            StartCoroutine(PhaseTransitionRoutine(idx));
        }
    }

    private IEnumerator PhaseTransitionRoutine(int phaseIndex)
    {
        isTransitioning = true;
        stats.isInvincible = true;

        float elapsed = 0f;
        while (elapsed < transitionDuration)
        {
            float t = Mathf.PingPong(elapsed * 6f, 1f);
            if (sr != null) sr.color = Color.Lerp(Color.white, enrageColor, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (sr != null) sr.color = enrageColor;

        ApplyPhaseStats(phases[phaseIndex]);
        activePhaseIndex = phaseIndex;
        sequentialIndices[phaseIndex] = 0;

        stats.isInvincible = false;
        isTransitioning = false;
    }

    private void ApplyPhaseStats(BossPhaseConfig phase)
    {
        stats.attackDamage = originalDamage * phase.damageMultiplier;
        stats.moveSpeed = originalSpeed * phase.speedMultiplier;
        if (enemyBase != null)
            enemyBase.attackCooldown = originalAttackCooldown * phase.attackCooldownMultiplier;
    }

    private IEnumerator PatternLoop()
    {
        while (!stats.IsDead)
        {
            if (isTransitioning || phases == null || phases.Length == 0)
            {
                yield return null;
                continue;
            }

            yield return StartCoroutine(ExecuteNextPattern());
        }
    }

    private IEnumerator ExecuteNextPattern()
    {
        BossPhaseConfig phase = phases[activePhaseIndex];

        if (phase.patterns == null || phase.patterns.Length == 0)
        {
            yield return new WaitForSeconds(1f);
            yield break;
        }

        BossPattern selected = SelectPattern(phase);
        if (selected == null)
        {
            yield return new WaitForSeconds(0.1f); // 모든 패턴 쿨타임 중 — 짧게 대기 후 재시도
            yield break;
        }

        yield return StartCoroutine(selected.Run(this));
    }

    private BossPattern SelectPattern(BossPhaseConfig phase)
    {
        if (phase.patternSelectMode == PatternSelectMode.Sequential)
        {
            int idx = sequentialIndices[activePhaseIndex];
            BossPattern candidate = phase.patterns[idx];
            if (!candidate.IsReady) return null;

            sequentialIndices[activePhaseIndex] = (idx + 1) % phase.patterns.Length;
            return candidate;
        }

        // RandomWeighted — 준비된 패턴만 대상으로 가중치 합산
        float totalWeight = 0f;
        foreach (var p in phase.patterns)
            if (p.IsReady) totalWeight += p.weight;

        if (totalWeight <= 0f) return null;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;
        foreach (var p in phase.patterns)
        {
            if (!p.IsReady) continue;
            cumulative += p.weight;
            if (roll <= cumulative) return p;
        }
        return null;
    }

    private void OnDestroy()
    {
        if (stats != null)
            stats.OnHealthChanged -= CheckPhaseTransition;
    }
}
