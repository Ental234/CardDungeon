using UnityEngine;
using System.Collections;

public class BossSlime : BossBase
{
    [Header("Leap Attack")]
    public float leapSpeed = 15f;
    public float windupDuration = 0.8f;
    public float aoeRadius = 2.5f;
    public LayerMask playerLayer;

    [Header("Squash & Stretch")]
    public float squashX = 1.4f;   // 압축 시 가로 배율
    public float squashY = 0.6f;   // 압축 시 세로 배율
    public float stretchX = 0.7f;  // 착지 시 가로 배율
    public float stretchY = 1.5f;  // 착지 시 세로 배율
    public float landDuration = 0.3f;

    private int jumpCount = 1;     // 페이즈 2에서 2로 증가
    private Vector3 baseScale;

    protected override void Start()
    {
        base.Start();
        baseScale = transform.localScale;
    }

    protected override void StartAttack()
    {
        StartCoroutine(LeapRoutine());
    }

    // 페이즈 전환 시 패턴 강화
    protected override void OnPhaseChanged(int phaseIndex)
    {
        if (phaseIndex == 0) jumpCount = 2;
    }

    private IEnumerator LeapRoutine()
    {
        isAttacking = true;

        for (int i = 0; i < jumpCount; i++)
        {
            if (player == null) break;
            yield return StartCoroutine(SingleLeap());

            // 연속 점프 사이 짧은 딜레이
            if (i < jumpCount - 1)
                yield return new WaitForSeconds(0.4f);
        }

        isAttacking = false;
    }

    private IEnumerator SingleLeap()
    {
        // 윈드업 시 플레이어 위치 고정 (이 위치로 착지)
        Vector2 targetPos = player.position;

        // 1. 압축 (스쿼시)
        yield return StartCoroutine(ScaleTo(
            new Vector3(baseScale.x * squashX, baseScale.y * squashY, 1f),
            windupDuration
        ));

        // 2. 도약 (빠르게 이동, 충돌 무시)
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        rb.linearVelocity = Vector2.zero;
        while (Vector2.Distance(transform.position, targetPos) > 0.15f)
        {
            rb.MovePosition(Vector2.MoveTowards(transform.position, targetPos, leapSpeed * Time.fixedDeltaTime));
            yield return new WaitForFixedUpdate();
        }
        rb.MovePosition(targetPos);

        if (col != null) col.enabled = true;

        // 3. 착지 (스트레치)
        yield return StartCoroutine(ScaleTo(
            new Vector3(baseScale.x * stretchX, baseScale.y * stretchY, 1f),
            landDuration * 0.3f
        ));

        // 4. 원래 크기 복귀
        yield return StartCoroutine(ScaleTo(baseScale, landDuration * 0.7f));

        // 5. 범위 데미지
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, aoeRadius, playerLayer);
        foreach (Collider2D hit in hits)
        {
            UnitStats target = hit.GetComponent<UnitStats>();
            if (target != null)
                target.TakeDamage(stats.GetFinalDamage());
        }
    }

    private IEnumerator ScaleTo(Vector3 targetScale, float duration)
    {
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            transform.localScale = Vector3.Lerp(startScale, targetScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localScale = targetScale;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, aoeRadius);
    }
}
