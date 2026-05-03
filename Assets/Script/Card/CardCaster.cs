using UnityEngine;

public class CardCaster : MonoBehaviour
{
    [Header("References")]
    public Transform castPoint;
    public UnitStats myStats;
    
    // CastBarUI는 SkillManager가 관리하므로 제거했습니다.

    private AudioSource audioSource;

    private void Awake()
    {
        if (myStats == null) myStats = GetComponentInParent<UnitStats>();
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) 
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    // ★ 핵심: 시간 체크 로직 삭제 -> 무조건 즉시 발사 시도
    public bool TryCastCard(CardData data, Vector2 targetPos)
    {
        if (data == null || myStats == null) return false;

        // 마나 체크
        if (myStats.currentMana < data.manaCost)
        {
            Debug.Log("마나가 부족합니다!");
            return false;
        }

        // 소리 재생
        PlayCastSound(data);

        // 스킬 실행 (투사체 or 즉발)
        bool result = ExecuteSkill(data, targetPos);

        return result;
    }

    private void PlayCastSound(CardData data)
    {
        if (data.useSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(data.useSound);
        }
    }

    // 실제 스킬 로직 (기존 유지)
    private bool ExecuteSkill(CardData data, Vector2 targetPos)
    {
        bool skillExecuted = false;

        if (data.projectilePrefab != null) 
        {
            skillExecuted = CastPrefabSkill(data, targetPos);
        }
        else 
        {
            skillExecuted = CastDirectEffect(data, targetPos);
        }

        // 성공 시 마나 차감
        if (skillExecuted) 
        {
            myStats.UseMana(data.manaCost);
        }

        return skillExecuted;
    }

    private bool CastPrefabSkill(CardData data, Vector2 targetPos)
    {
        // 1. Aura (장판)
        AuraController aura = data.projectilePrefab.GetComponent<AuraController>();
        if (aura != null)
        {
            GameObject skillObj = Instantiate(data.projectilePrefab, transform.position, Quaternion.identity);
            skillObj.GetComponent<AuraController>().Initialize(data, myStats, myStats.transform);
            return true;
        }

        // 2. Instant (즉발 생성형)
        InstantSkill instant = data.projectilePrefab.GetComponent<InstantSkill>();
        if (instant != null)
        {
            GameObject skillObj = Instantiate(data.projectilePrefab, targetPos, Quaternion.identity);
            skillObj.GetComponent<InstantSkill>().Cast(myStats, targetPos, data);
            return true;
        }

        // 3. Projectile (투사체)
        ProjectileController projectile = data.projectilePrefab.GetComponent<ProjectileController>();
        if (projectile != null)
        {
            Vector2 spawnPos = castPoint != null ? castPoint.position : myStats.transform.position;
            GameObject projObj = Instantiate(data.projectilePrefab, spawnPos, Quaternion.identity);
            projObj.GetComponent<ProjectileController>().Initialize(data, targetPos, myStats);
            return true;
        }

        // 4. 기타 프리팹
        Instantiate(data.projectilePrefab, targetPos, Quaternion.identity);
        return true;
    }

    private bool CastDirectEffect(CardData data, Vector2 targetPos)
    {
        // 자신 대상
        if (data.targetType == TargetType.Self)
        {
            ApplySupportEffect(data, myStats);
            return true;
        }

        float finalAoe = myStats.GetFinalAoeRadius(data.aoeRadius);

        // 범위 공격 (aoeRadius > 0)
        if (finalAoe > 0f)
        {
            Vector2 center = (data.targetType == TargetType.Self)
                ? (Vector2)myStats.transform.position
                : targetPos;

            Collider2D[] hits = Physics2D.OverlapCircleAll(center, finalAoe, LayerMask.GetMask("Enemy"));
            if (hits.Length == 0) return false;
            foreach (Collider2D col in hits)
            {
                UnitStats target = col.GetComponent<UnitStats>();
                if (target != null)
                {
                    float totalDamage = (data.value + myStats.GetFinalDamage()) * data.damageMultiplier;
                    target.TakeDamage(totalDamage);
                }
            }
            return true;
        }

        // 단일 적 대상
        if (data.targetType == TargetType.Enemy)
        {
            Collider2D col = Physics2D.OverlapCircle(targetPos, 0.3f, LayerMask.GetMask("Enemy"));
            if (col == null) return false;

            UnitStats target = col.GetComponent<UnitStats>();
            if (target == null) return false;

            float totalDamage = (data.value + myStats.GetFinalDamage()) * data.damageMultiplier;
            target.TakeDamage(totalDamage);
            return true;
        }

        return false;
    }

    private void ApplySupportEffect(CardData data, UnitStats target)
    {
        if (data.buffTarget != BuffTarget.None)
            target.ApplyBuff(data.buffTarget, data.value, data.duration, data.isPermanent);
        else if (data.value > 0)
            target.Heal(data.value);
    }
}