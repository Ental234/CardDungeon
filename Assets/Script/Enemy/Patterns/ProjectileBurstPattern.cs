using UnityEngine;
using System.Collections;

public class ProjectileBurstPattern : BossPattern
{
    [Header("Burst")]
    [Tooltip("기본 발사 수. 페이즈 damageMultiplier에 비례해 증가.")]
    public int bulletCount = 8;
    [Tooltip("각 투사체 사이 각도 간격(도). 전방향 방사 = 360 / bulletCount")]
    public float spread = 45f;

    [Header("Bullet Stats")]
    public float bulletSpeed = 8f;
    [Tooltip("ctx.Stats.GetFinalDamage()에 곱하는 배율")]
    public float damageMultiplier = 1f;

    [Header("References")]
    [Tooltip("Projectile 컴포넌트가 붙은 프리팹")]
    public GameObject bulletPrefab;

    protected override IEnumerator Execute(BossController ctx)
    {
        if (bulletPrefab == null) yield break;

        // 현재 페이즈 damageMultiplier로 bulletCount 보정
        int phaseIdx = ctx.ActivePhaseIndex;
        float phaseMult = (ctx.phases != null && phaseIdx < ctx.phases.Length)
            ? ctx.phases[phaseIdx].damageMultiplier
            : 1f;

        int finalBulletCount = Mathf.Max(1, Mathf.RoundToInt(bulletCount * phaseMult));
        int finalDamage = Mathf.RoundToInt(ctx.Stats.GetFinalDamage() * damageMultiplier);

        // 플레이어 방향 기준으로 발사각 중앙 정렬
        Vector2 toPlayer = ((Vector2)PlayerInputHandler.Instance.playerTransform.position
                            - (Vector2)ctx.transform.position).normalized;
        float baseAngle = Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg;
        float totalArc = spread * (finalBulletCount - 1);
        float startAngle = baseAngle - totalArc / 2f;

        for (int i = 0; i < finalBulletCount; i++)
        {
            float angle = startAngle + i * spread;
            Quaternion rot = Quaternion.Euler(0f, 0f, angle);
            GameObject bullet = Instantiate(bulletPrefab, ctx.transform.position, rot);

            Projectile proj = bullet.GetComponent<Projectile>();
            if (proj != null)
            {
                proj.speed = bulletSpeed;
                proj.damage = finalDamage;
                proj.isEnemyBullet = true;
            }
        }

        yield break;
    }

    private void OnDrawGizmosSelected()
    {
        // 에디터에서 spread 범위 시각화
        Gizmos.color = new Color(1f, 0.8f, 0f, 0.5f);
        float halfArc = spread * (bulletCount - 1) / 2f;
        Vector3 left  = Quaternion.Euler(0, 0,  halfArc) * Vector3.right * 2f;
        Vector3 right = Quaternion.Euler(0, 0, -halfArc) * Vector3.right * 2f;
        Gizmos.DrawLine(transform.position, transform.position + left);
        Gizmos.DrawLine(transform.position, transform.position + right);
    }
}
