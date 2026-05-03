using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    private CardData cardData;
    private UnitStats ownerStats; 
    private Vector2 targetPos;
    private bool hasExploded = false;

    [Header("Movement Settings")]
    public float speed = 10f;
    
    [Header("Explosion Settings")]
    public float explosionRadius = 1.5f; // 폭발 범위
    public bool explodeOnTouch = true;   
    public LayerMask enemyLayer; 
    
    [Header("Visual & Spawn")]
    public GameObject explosionVisualPrefab; // 👈 [추가] 폭발할 때 보여줄 이펙트 프리팹
    public float visualDuration = 0.5f;      // 이펙트 지속 시간
    [Range(0.1f, 3f)] 
    public float visualSizeMultiplier = 1.0f; // 👈 이미지 크기만 조절 (데미지 범위 X)
    public GameObject spawnOnHitPrefab;      // 후속타(장판 등)

    private SkillEffect[] effects; 

    public void Initialize(CardData data, Vector2 target, UnitStats stats)
    {
        this.cardData = data;
        this.targetPos = target;
        this.ownerStats = stats;

        // ★ [핵심 수정] 카드 데이터에 범위가 있다면, 프리팹 설정을 무시하고 덮어씌움!
        if (data != null && data.aoeRadius > 0)
        {
            explosionRadius = data.aoeRadius;
        }

        Vector2 dir = (target - (Vector2)transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        effects = GetComponents<SkillEffect>(); 

        foreach (var effect in effects)
        {
            effect.Initialize(stats); 
            if (effect is EffectDamage dmgEffect) dmgEffect.baseDamage = data.value; 
        }
    }

    private void Update()
    {
        if (hasExploded) return;

        transform.position = Vector2.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetPos) < 0.1f)
        {
            Explode();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasExploded) return;
        if (((1 << collision.gameObject.layer) & enemyLayer) == 0) return;

        if (explodeOnTouch) Explode();
    }

    private void Explode()
    {
        hasExploded = true;

        // 최종 범위 계산 (스탯 보너스 포함)
        float finalRadius = explosionRadius;
        if (ownerStats != null)
        {
            finalRadius = ownerStats.GetFinalAoeRadius(explosionRadius);
        }

        // 폭발 이펙트 생성
        if (explosionVisualPrefab != null)
        {
            GameObject visual = Instantiate(explosionVisualPrefab, transform.position, Quaternion.identity);
            FitVisualToRange(visual, finalRadius);
            Destroy(visual, visualDuration);
        }
        
        // 2. 효과 적용
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, finalRadius);
        foreach (var hit in hits)
        {
            UnitStats target = hit.GetComponent<UnitStats>();
            if (target != null)
            {
                foreach (var effect in effects) effect.TryApplyEffect(target);
            }
        }

        // 3. 후속타(장판) 생성
        if (spawnOnHitPrefab != null)
        {
            GameObject zone = Instantiate(spawnOnHitPrefab, transform.position, Quaternion.identity);
            AuraController aura = zone.GetComponent<AuraController>();
            // 장판에도 카드 정보를 넘겨줘서 범위를 동기화시킴
            if (aura != null) aura.Initialize(cardData, ownerStats, null);
        }

        Destroy(gameObject);
    }

    // 이펙트 오브젝트를 범위에 맞게 키워주는 도우미 함수
    private void FitVisualToRange(GameObject visualObj, float targetRadius)
    {
        SpriteRenderer sr = visualObj.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            float spriteRawSize = sr.sprite.bounds.size.x;
            if (spriteRawSize > 0)
            {
                // (목표 크기 / 원래 크기) * 미세조절값
                float newScale = ((targetRadius * 2f) / spriteRawSize) * visualSizeMultiplier;
                visualObj.transform.localScale = new Vector3(newScale, newScale, 1f);
            }
        }
        else
        {
            visualObj.transform.localScale = Vector3.one * (targetRadius * 2f * visualSizeMultiplier);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}