using UnityEngine;
using System.Collections;

public class LeapPattern : BossPattern
{
    [Header("Leap")]
    public float leapSpeed = 15f;
    public float windupDuration = 0.8f;

    [Header("Landing AOE")]
    public float aoeRadius = 2.5f;
    [Tooltip("boss GetFinalDamage()에 곱하는 배율")]
    public float damageMultiplier = 1f;
    public LayerMask targetLayer;

    [Header("AOE Indicator")]
    public Color indicatorColor = new Color(1f, 0.35f, 0.1f, 1f);

    protected override IEnumerator Execute(BossController ctx)
    {
        // 윈드업 시작 시점의 플레이어 위치로 착지 목표 고정
        Vector2 targetPos = PlayerInputHandler.Instance.playerTransform.position;

        // 1. 착지 예정 위치에 AOE 인디케이터 표시
        GameObject indicator = CreateAoeIndicator(targetPos);

        // 2. 윈드업
        yield return new WaitForSeconds(windupDuration);

        if (indicator != null) Destroy(indicator);
        if (ctx.Stats.IsDead) yield break;

        // 3. 도약 — 충돌 비활성화 후 빠르게 이동
        Rigidbody2D rb = ctx.GetComponent<Rigidbody2D>();
        Collider2D col = ctx.GetComponent<Collider2D>();

        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (col != null) col.enabled = false;

        while (!ctx.Stats.IsDead &&
               Vector2.Distance(ctx.transform.position, targetPos) > 0.15f)
        {
            if (rb != null)
                rb.MovePosition(Vector2.MoveTowards(
                    ctx.transform.position, targetPos, leapSpeed * Time.fixedDeltaTime));
            yield return new WaitForFixedUpdate();
        }

        if (rb != null) rb.MovePosition(targetPos);
        if (col != null) col.enabled = true;

        if (ctx.Stats.IsDead) yield break;

        // 4. 착지 충격 — 범위 내 플레이어에 데미지
        Collider2D[] hits = Physics2D.OverlapCircleAll(ctx.transform.position, aoeRadius, targetLayer);
        foreach (var hit in hits)
        {
            UnitStats target = hit.GetComponent<UnitStats>();
            if (target != null)
                target.TakeDamage(ctx.Stats.GetFinalDamage() * damageMultiplier);
        }
    }

    // PixelCircleIndicator와 동일한 방식으로 픽셀아트 원형 스프라이트를 런타임 생성
    private GameObject CreateAoeIndicator(Vector2 position)
    {
        GameObject go = new GameObject("LeapAoeIndicator");
        go.transform.position = position;
        go.transform.localScale = Vector3.one * aoeRadius * 2f;

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = -1;
        sr.sprite = BuildCircleSprite();

        return go;
    }

    private Sprite BuildCircleSprite()
    {
        const int size = 64;
        const int thickness = 2;

        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[size * size];
        float cx = size / 2f;
        float cy = size / 2f;
        float r = cx - thickness - 1f;

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dist = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            float alpha = Mathf.Lerp(0.15f, 0.65f, dist / r);
            pixels[y * size + x] = dist <= r + thickness
                ? new Color(indicatorColor.r, indicatorColor.g, indicatorColor.b, alpha)
                : Color.clear;
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(indicatorColor.r, indicatorColor.g, indicatorColor.b, 0.3f);
        Gizmos.DrawWireSphere(transform.position, aoeRadius);
    }
}
