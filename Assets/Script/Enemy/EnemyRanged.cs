using UnityEngine;

// 원거리 몬스터: 적정 거리를 유지하면서 투사체 발사
public class EnemyRanged : EnemyBase
{
    [Header("Ranged Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float keepRange = 5f;    // 유지하려는 거리 (이보다 가까우면 후퇴)

    protected override void Start()
    {
        base.Start();
        if (firePoint == null) firePoint = transform;
    }

    // 거리 유지 이동: 너무 가까우면 물러남, 공격 사거리 밖이면 접근
    protected override void HandleMovement(float distToPlayer)
    {
        if (distToPlayer < keepRange)
            MoveAway(player.position);
        else if (distToPlayer > attackRange)
            MoveTowards(player.position);
        else
            rb.linearVelocity = Vector2.zero;
    }

    protected override void StartAttack()
    {
        if (bulletPrefab == null || player == null) return;

        Vector2 dir = (player.position - firePoint.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.AngleAxis(angle, Vector3.forward));

        Projectile p = bullet.GetComponent<Projectile>();
        if (p != null)
        {
            p.damage = (int)stats.GetFinalDamage();
            p.isEnemyBullet = true;
        }
    }
}
