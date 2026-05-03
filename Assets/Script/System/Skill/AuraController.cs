using UnityEngine;
using System.Collections;

public class AuraController : MonoBehaviour
{
    [Header("Basic Settings")]
    public float duration = 5f;
    public float tickInterval = 0.5f;

    [Header("Area Settings")]
    public float areaRadius = 3f; // 이게 곧 실제 공격 범위이자 목표 크기!

    [Header("Type Settings")]
    public bool isHeal = false;
    public LayerMask targetLayer;

    [Header("Value Settings")]
    public float baseAmount = 10f;
    public float statScaling = 0.0f;

    private UnitStats ownerStats;
    private CircleCollider2D myCollider; 

    public void Initialize(CardData data, UnitStats owner, Transform target)
    {
        this.ownerStats = owner;
        this.myCollider = GetComponent<CircleCollider2D>();
        
        if (target != null)
        {
            transform.SetParent(target);
            transform.localPosition = Vector3.zero;
        }

        // (옵션) 카드 데이터에 범위가 있다면 덮어씌우기
        if (data != null && data.aoeRadius > 0) areaRadius = data.aoeRadius;

        // ★ [핵심] 이미지를 강제로 공격 범위에 꽉 차게 맞춤
        FitSpriteToRange();

        StartCoroutine(LifeCycleRoutine());
        StartCoroutine(EffectRoutine());
    }

    // "이미지가 원래 몇 픽셀이든 상관없다. 무조건 areaRadius에 맞춰라!"
    private void FitSpriteToRange()
    {
        // 1. 최종 목표 범위 계산 (아이템 보너스 등 적용)
        float finalRadius = areaRadius;
        if (ownerStats != null)
        {
            finalRadius = ownerStats.GetFinalAoeRadius(areaRadius);
        }

        // 2. 스프라이트 렌더러 가져오기
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            // sr.sprite.bounds.size.x : 이미지 파일의 순수 가로 길이 (스케일 1일 때)
            float spriteRawSize = sr.sprite.bounds.size.x;

            if (spriteRawSize > 0)
            {
                // 목표 지름 (반지름 * 2)
                float targetDiameter = finalRadius * 2f;

                // 목표 크기가 되려면 몇 배나 커져야 하는지 계산
                float newScale = targetDiameter / spriteRawSize;

                // 스케일 적용 (이제 이미지는 무조건 범위랑 똑같아짐)
                transform.localScale = new Vector3(newScale, newScale, 1f);
            }
        }
        else
        {
            // 이미지가 없으면 그냥 기존 방식대로 스케일 조정 (혹시 모를 대비)
            transform.localScale = Vector3.one * finalRadius * 2f; 
        }

        // 3. 콜라이더도 있다면 크기 맞춰주기 (이미지가 커졌으니 콜라이더는 스케일 영향 받음)
        // 이미지가 정확히 맞춰졌으므로, 콜라이더 반지름은 0.5 (지름 1)로 두면 스케일 곱해져서 딱 맞음
        if (myCollider != null)
        {
            // 스프라이트가 '꽉 차게' 맞춰졌다는 가정 하에 반지름 0.5로 리셋하면 
            // transform.localScale과 곱해져서 정확히 finalRadius가 됨.
            myCollider.radius = 0.5f; 
        }
    }

    IEnumerator LifeCycleRoutine()
    {
        yield return new WaitForSeconds(duration);
        Destroy(gameObject);
    }

    IEnumerator EffectRoutine()
    {
        while (true)
        {
            ApplyEffect();
            yield return new WaitForSeconds(tickInterval);
        }
    }

    private void ApplyEffect()
    {
        // 이미지가 범위에 딱 맞게 커졌으므로, 현재 스케일 등을 고려한 실제 범위 계산
        // (FitSpriteToRange에서 이미 크기를 맞췄으므로, transform.lossyScale.x * 0.5f가 곧 반지름)
        
        float currentRadius = 0f;

        if (myCollider != null)
        {
            currentRadius = myCollider.radius * transform.lossyScale.x;
        }
        else
        {
            // 콜라이더 없으면 그냥 계산
             float finalRadius = areaRadius;
            if (ownerStats != null) finalRadius = ownerStats.GetFinalAoeRadius(areaRadius);
            currentRadius = finalRadius;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, currentRadius, targetLayer);

        foreach (var hit in hits)
        {
            UnitStats targetStats = hit.GetComponent<UnitStats>();
            if (targetStats != null)
            {
                SkillEffect[] effects = GetComponents<SkillEffect>();
                if (effects.Length > 0)
                {
                    foreach (var effect in effects) effect.TryApplyEffect(targetStats);
                }
                else 
                {
                    float ownerPower = (ownerStats != null) ? ownerStats.GetFinalDamage() : 0f;
                    float finalAmount = baseAmount + (ownerPower * statScaling);

                    if (isHeal) targetStats.Heal(finalAmount);
                    else targetStats.TakeDamage(finalAmount);
                }
            }
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = isHeal ? new Color(0, 1, 0, 0.3f) : new Color(1, 0, 0, 0.3f);
        
        // 기즈모는 현재 트랜스폼 크기 기반으로 그림
        float radius = 0.5f * transform.lossyScale.x; 
        if (GetComponent<CircleCollider2D>() != null) radius = GetComponent<CircleCollider2D>().radius * transform.lossyScale.x;

        Gizmos.DrawSphere(transform.position, radius);
    }
}