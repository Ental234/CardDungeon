using UnityEngine;

[System.Serializable]
public class BossPhase
{
    [Range(0f, 1f)]
    [Tooltip("이 체력 비율 이하로 떨어지면 페이즈 전환")]
    public float healthThreshold = 0.5f;

    [Tooltip("공격력 배율")]
    public float damageMultiplier = 1.5f;

    [Tooltip("이동속도 배율")]
    public float speedMultiplier = 1.3f;

    [Tooltip("공격 쿨타임 배율 (낮을수록 빠름)")]
    [Range(0.1f, 1f)]
    public float attackCooldownMultiplier = 0.7f;
}
