using UnityEngine;

[CreateAssetMenu(fileName = "New Card", menuName = "Game Data/Card Data")]
public class CardData : ScriptableObject
{
    [Header("Basic Info")]
    public string cardName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("Skill Settings")]
    public SkillInputType inputType = SkillInputType.Instant; 
    public float cooldown = 1.0f;
    
    // 차징/캐스팅에 걸리는 최대 시간 (시전 시간)
    public float maxChargeTime = 2.0f;  

    // ★ [핵심] 체크 해제 시 무빙샷 가능
    [Tooltip("체크하면 스킬 쓰는 동안 못 움직입니다.")]
    public bool stopMoveOnUse = true; 

    // (옛날 변수들 castTime, canMoveWhileCasting은 삭제됨)

    [Header("Cost & Targeting")]
    public float manaCost = 10f;
    public TargetType targetType;
    public float castRange = 5f;

    [Header("Audio")]
    public AudioClip useSound; 

    [Header("Values")]
    public float value = 10f;
    public float duration = 0f;
    public bool isPermanent = false;
    public float damageMultiplier = 1.0f;

    [Header("Visual & Skill")]
    public float aoeRadius = 0f;
    public GameObject projectilePrefab;
    public GameObject hitEffectPrefab; 
    
    public BuffTarget buffTarget;
}