using System.Collections;
using UnityEngine;

public class DelayedSkill : MonoBehaviour
{
    [Header("Settings")]
    public float delay = 0.3f;
    public float radius = 3f;
    public float effectDuration = 1.0f;

    [Header("Visual")]
    [Range(0.1f, 3f)]
    public float visualSizeMultiplier = 1.0f;

    private UnitStats ownerStats;
    private CardData cardData;

    public void Cast(UnitStats owner, Vector2 position, CardData data = null)
    {
        this.ownerStats = owner;
        this.cardData = data;
        transform.position = position;
        StartCoroutine(DelayRoutine());
    }

    private IEnumerator DelayRoutine()
    {
        yield return new WaitForSeconds(delay);

        float baseRadius = (cardData != null && cardData.aoeRadius > 0) ? cardData.aoeRadius : radius;
        float finalRadius = ownerStats != null ? ownerStats.GetFinalAoeRadius(baseRadius) : baseRadius;

        FitSpriteToRange(finalRadius);

        SkillEffect[] effects = GetComponents<SkillEffect>();
        foreach (var eff in effects)
        {
            eff.Initialize(ownerStats);
            if (cardData != null && eff is EffectDamage dmgEff) dmgEff.baseDamage = cardData.value;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, finalRadius);
        foreach (var hit in hits)
        {
            UnitStats target = hit.GetComponent<UnitStats>();
            if (target != null)
                foreach (var eff in effects) eff.TryApplyEffect(target);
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
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
