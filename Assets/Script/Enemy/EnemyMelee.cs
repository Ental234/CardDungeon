using UnityEngine;
using System.Collections;

// 근거리 몬스터: 플레이어에게 돌진 후 직접 데미지
public class EnemyMelee : EnemyBase
{
    [Header("Melee Settings")]
    public float attackWindup = 0.2f;

    protected override void StartAttack()
    {
        StartCoroutine(MeleeAttackRoutine());
    }

    private IEnumerator MeleeAttackRoutine()
    {
        isAttacking = true;

        yield return new WaitForSeconds(attackWindup);

        // 윈드업 후 공격 범위 안에 플레이어가 있으면 데미지
        Collider2D hit = Physics2D.OverlapCircle(transform.position, attackRange, LayerMask.GetMask("Player"));
        if (hit != null)
        {
            UnitStats target = hit.GetComponent<UnitStats>();
            if (target != null)
                target.TakeDamage(stats.GetFinalDamage());
        }

        isAttacking = false;
    }
}
