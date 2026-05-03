using UnityEngine;
using TMPro;

public abstract class EnemyBase : MonoBehaviour
{
    [Header("Info")]
    public EnemyRarity rarity = EnemyRarity.Normal;
    public string enemyName = "Enemy";

    [Header("Combat")]
    public float detectRange = 10f;
    public float attackRange = 1.5f;
    public float attackCooldown = 2f;

    [Header("Drop")]
    public bool dropChest = false;
    public GameObject chestPrefab;
    public ChestGrade chestGrade = ChestGrade.Normal;
    [Range(0f, 1f)] public float dropChance = 1f;

    [Header("UI")]
    public TextMeshPro nameText;

    protected UnitStats stats;
    protected Rigidbody2D rb;
    protected Transform player;
    protected SpriteRenderer sr;

    protected float lastAttackTime;
    protected bool isAttacking;

    protected virtual void Awake()
    {
        stats = GetComponent<UnitStats>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    protected virtual void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;

        stats.OnDied += HandleDeath;

        SetupRarityVisuals();
    }

    protected virtual void FixedUpdate()
    {
        if (player == null || stats.IsDead) return;

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist > detectRange)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (isAttacking)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        HandleMovement(dist);

        if (dist <= attackRange && Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            StartAttack();
        }
    }

    protected virtual void Update()
    {
        if (player == null || stats.IsDead) return;

        // 360도 회전 대신 좌/우 반전으로 방향 표현
        if (sr != null)
            sr.flipX = player.position.x < transform.position.x;
    }

    // 하위 클래스에서 이동 방식 오버라이드 가능 (근거리: 돌진 / 원거리: 거리 유지)
    protected virtual void HandleMovement(float distToPlayer)
    {
        if (distToPlayer <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            MoveTowards(player.position);
        }
    }

    protected void MoveTowards(Vector3 target)
    {
        Vector2 dir = (target - transform.position).normalized;
        rb.linearVelocity = dir * stats.GetFinalMoveSpeed();
    }

    protected void MoveAway(Vector3 from)
    {
        Vector2 dir = (transform.position - from).normalized;
        rb.linearVelocity = dir * stats.GetFinalMoveSpeed();
    }

    protected abstract void StartAttack();

    private void HandleDeath()
    {
        if (dropChest && chestPrefab != null && Random.value <= dropChance)
            Instantiate(chestPrefab, transform.position, Quaternion.identity);
    }

    private void SetupRarityVisuals()
    {
        bool isNamed = rarity == EnemyRarity.Named;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = isNamed ? new Color(1f, 0.75f, 0f) : Color.white;

        if (nameText != null)
        {
            nameText.gameObject.SetActive(isNamed);
            if (isNamed)
            {
                nameText.text = enemyName;
                nameText.color = new Color(1f, 0.75f, 0f);
            }
        }
    }

    protected virtual void OnDestroy()
    {
        if (stats != null)
            stats.OnDied -= HandleDeath;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
