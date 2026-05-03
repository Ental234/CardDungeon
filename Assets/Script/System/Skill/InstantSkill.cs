using UnityEngine;

public class InstantSkill : MonoBehaviour
{
    [Header("Settings")]
    public float radius = 3f; // 기본 범위 (카드 데이터 없을 때 사용)
    public bool playOnMousePos = true; 
    public float effectDuration = 1.0f; 

    [Header("Visual")]
    [Range(0.1f, 3f)]
    public float visualSizeMultiplier = 1.0f; // 👈 [추가] 이미지 크기 미세 조절

    private SkillEffect[] effects;

    public void Cast(UnitStats owner, Vector2 mousePos, CardData data = null)
    {
        Vector2 center = playOnMousePos ? mousePos : (Vector2)owner.transform.position;
        transform.position = center;

        // 1. 범위 결정 (카드 데이터 우선)
        // 카드의 범위가 0보다 크면 그걸 쓰고, 아니면 프리팹 설정값(radius)을 씀
        float baseRadius = (data != null && data.aoeRadius > 0) ? data.aoeRadius : radius;
        
        // 2. 스탯 보너스 합산
        float finalRadius = owner.GetFinalAoeRadius(baseRadius);

        // 3. 이미지 크기 맞춤 (미세조절 포함)
        FitSpriteToRange(finalRadius);

        // 4. 효과 적용
        effects = GetComponents<SkillEffect>();
        foreach (var eff in effects)
        {
            eff.Initialize(owner);
            if (data != null && eff is EffectDamage dmgEff) dmgEff.baseDamage = data.value;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(center, finalRadius);

        foreach (var hit in hits)
        {
            UnitStats target = hit.GetComponent<UnitStats>();
            if (target != null)
            {
                foreach (var eff in effects) eff.TryApplyEffect(target);
            }
        }

        Destroy(gameObject, effectDuration);
    }

    private void FitSpriteToRange(float targetRadius)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            float spriteRawSize = sr.sprite.bounds.size.x;

            if (spriteRawSize > 0)
            {
                // (목표 지름 / 원래 크기) * 미세조절값
                float newScale = ((targetRadius * 2f) / spriteRawSize) * visualSizeMultiplier;
                transform.localScale = new Vector3(newScale, newScale, 1f);
            }
        }
        else
        {
            transform.localScale = Vector3.one * (targetRadius * 2f * visualSizeMultiplier);
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}