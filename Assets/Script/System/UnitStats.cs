using UnityEngine;
using System.Collections; 

public class UnitStats : MonoBehaviour
{
    [Header("Identity")]
    public bool isPlayer = false; 

    // ==========================================
    // 1. 기본 능력치 (Base Stats)
    // ==========================================
    [Header("Base Stats")]
    public float maxHealth = 100f;
    public float healthRegen = 1f;
    public float attackDamage = 10f;
    public float defense = 0f;     
    
    [Header("Mana Stats")]
    public float maxMana = 100f;
    public float manaRegen = 5f;
    public float drawSpeed = 1.0f;

    [Header("Movement & Combat")]
    public float moveSpeed = 5f;
    public float baseDashCooldown = 1f;

    [Header("Card Stats")]
    public float baseMaxHandSize = 5f;    
    public float baseStartHandCount = 3f; 

    // ==========================================
    // 2. 실시간 변수 (Current Stats)
    // ==========================================
    public float currentHealth { get; private set; }
    public float currentMana { get; private set; }
    
    // [추가] 방어도 (체력보다 먼저 깎이는 보호막)
    public float currentArmor { get; private set; } = 0f; 

    public bool IsDead { get; private set; } = false;
    public bool isInvincible = false;

    // 외부 구독용 이벤트
    public event System.Action OnDied;
    public event System.Action OnHealthChanged;

    // ==========================================
    // 3. 보너스 스탯 (숨김)
    // ==========================================
    [HideInInspector] public float bonusMaxHealth = 0f;
    [HideInInspector] public float bonusHealthRegen = 0f;
    [HideInInspector] public float bonusDefense = 0f;
    [HideInInspector] public float bonusDamageReduction = 0f; 
    [HideInInspector] public float bonusMaxMana = 0f;
    [HideInInspector] public float bonusManaRegen = 0f;
    [HideInInspector] public float bonusMoveSpeed = 0f;
    [HideInInspector] public float bonusDashCooldownReduction = 0f;
    [HideInInspector] public float bonusDrawSpeed = 0f;
    [HideInInspector] public float bonusDamage = 0f;
    [HideInInspector] public float bonusMaxHandSize = 0f;
    [HideInInspector] public float bonusStartHandCount = 0f;
    [HideInInspector] public float bonusCastRange = 0f; 
    [HideInInspector] public float bonusAoeRadius = 0f;

    // ==========================================
    // 로직 (Logic)
    // ==========================================

    private void Awake()
    {
        currentHealth = GetFinalMaxHealth();
        currentMana = GetFinalMaxMana();
    }

    private void Start() { }

    private void Update()
    {
        if (IsDead) return;
        HandleRegen();
    }

    private void HandleRegen()
    {
        float finalMaxHP = GetFinalMaxHealth();
        if (currentHealth < finalMaxHP)
        {
            float regenAmount = (healthRegen + bonusHealthRegen) * Time.deltaTime;
            currentHealth += regenAmount;
            if (currentHealth > finalMaxHP) currentHealth = finalMaxHP;
        }

        float finalMaxMP = GetFinalMaxMana();
        if (currentMana < finalMaxMP)
        {
            float regenAmount = (manaRegen + bonusManaRegen) * Time.deltaTime;
            currentMana += regenAmount;
            if (currentMana > finalMaxMP) currentMana = finalMaxMP;
        }
    }

    public void Initialize(CharacterData data)
    {
        maxHealth = data.maxHealth;
        healthRegen = data.healthRegen; 
        maxMana = data.maxMana;
        manaRegen = data.manaRegen;     
        attackDamage = data.attackDamage; 
        defense = data.defense;           
        moveSpeed = data.moveSpeed;
        drawSpeed = data.drawSpeed;
        baseDashCooldown = data.dashCooldown;
        baseMaxHandSize = data.maxHandSize;
        baseStartHandCount = data.startHandCount;

        currentHealth = GetFinalMaxHealth();
        currentMana = GetFinalMaxMana();

        Debug.Log($"UnitStats 초기화 완료: {data.characterName}");
    }

    // [추가] 방어도 획득 함수
    public void AddArmor(float amount)
    {
        if (IsDead) return;
        currentArmor += amount;
        Debug.Log($"방어도 획득! 현재 방어도: {currentArmor}");
    }

    // [수정] 방어도 시스템이 적용된 피격 함수
    public void TakeDamage(float rawDamage)
    {
        if (IsDead || isInvincible) return;

        // 1. 방어력(Defense) 공식 적용
        float finalDef = defense + bonusDefense;
        if (finalDef < 0) finalDef = 0;
        
        // 방어율 계산 (예: 방어력 100일 때 데미지 50% 감소)
        float defenseRatio = 1f / (1f + (finalDef * 0.01f));
        float reductionRatio = 1f - Mathf.Clamp01(bonusDamageReduction);

        // 실제로 들어올 데미지 양
        float incomingDamage = rawDamage * defenseRatio * reductionRatio;

        // 2. 방어도(Armor) 먼저 소모
        if (currentArmor > 0)
        {
            if (currentArmor >= incomingDamage)
            {
                currentArmor -= incomingDamage;
                incomingDamage = 0; 
                Debug.Log($"방어도가 공격을 완전히 막았습니다! (남은 방어도: {currentArmor})");
            }
            else
            {
                incomingDamage -= currentArmor; 
                currentArmor = 0;    
                Debug.Log("방어도가 파괴되었습니다!");
            }
        }

        // 3. 남은 데미지가 있다면 체력 감소
        if (incomingDamage > 0)
        {
            // 최소 데미지 1 보정 (선택 사항)
            if (incomingDamage < 1f) incomingDamage = 1f;

            currentHealth -= incomingDamage;
            Debug.Log($"피격! 체력 감소: {incomingDamage}");
        }

        OnHealthChanged?.Invoke();
        if (currentHealth <= 0) Die();
    }

    public void Heal(float amount)
    {
        if (IsDead) return;
        currentHealth += amount;
        if (currentHealth > GetFinalMaxHealth()) currentHealth = GetFinalMaxHealth();
    }
    // [UnitStats.cs에 추가]
    public void HealMana(float amount)
    {
        if (IsDead) return;
        currentMana += amount;
        if (currentMana > GetFinalMaxMana()) currentMana = GetFinalMaxMana();
    }

    

    public bool UseMana(float amount)
    {
        if (currentMana >= amount)
        {
            currentMana -= amount;
            return true;
        }
        return false;
    }

    private void Die()
    {
        IsDead = true;
        currentHealth = 0;
        OnDied?.Invoke();

        if (isPlayer)
        {
            if (GameOverManager.Instance != null)
                GameOverManager.Instance.OnPlayerDied();
            
            gameObject.SetActive(false); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ApplyBuff(BuffTarget targetStat, float amount, float duration, bool isPermanent)
    {
        if (isPermanent) ModifyStat(targetStat, amount);
        else StartCoroutine(BuffRoutine(targetStat, amount, duration));
    }

    private IEnumerator BuffRoutine(BuffTarget targetStat, float amount, float duration)
    {
        ModifyStat(targetStat, amount);
        yield return new WaitForSeconds(duration);
        ModifyStat(targetStat, -amount);
    }

    private void ModifyStat(BuffTarget targetStat, float amount)
    {
        switch (targetStat)
        {
            case BuffTarget.MaxHealth:
                bonusMaxHealth += amount;
                if (amount > 0)
                    currentHealth += amount;
                else
                    currentHealth = Mathf.Min(currentHealth, GetFinalMaxHealth());
                break;
            case BuffTarget.HealthRegen:
                bonusHealthRegen += amount;
                break;
            case BuffTarget.MaxMana:
                bonusMaxMana += amount;
                if (amount > 0)
                    currentMana += amount;
                else
                    currentMana = Mathf.Min(currentMana, GetFinalMaxMana());
                break;
            case BuffTarget.ManaRegen:
                bonusManaRegen += amount;
                break;
            case BuffTarget.AttackDamage:
                bonusDamage += amount;
                break;
            case BuffTarget.Defense:
                bonusDefense += amount;
                break;
            case BuffTarget.DamageReduction:
                bonusDamageReduction += amount;
                break;
            case BuffTarget.MoveSpeed:
                bonusMoveSpeed += amount;
                break;
            case BuffTarget.DrawSpeed:
                bonusDrawSpeed += amount;
                break;
            case BuffTarget.DashCooldown:
                bonusDashCooldownReduction += amount;
                break;
            case BuffTarget.MaxHandSize:
                bonusMaxHandSize += amount;
                break;
            case BuffTarget.StartHandCount:
                bonusStartHandCount += amount;
                break;
            case BuffTarget.CastRange:
                bonusCastRange += amount;
                break;
            case BuffTarget.AoeRadius:
                bonusAoeRadius += amount;
                break;
            
        }
    }

    public float GetFinalMaxHealth() => maxHealth + bonusMaxHealth;
    public float GetFinalMaxMana() => maxMana + bonusMaxMana;
    public float GetFinalDamage() => attackDamage + bonusDamage;
    public float GetFinalMoveSpeed() => moveSpeed + bonusMoveSpeed;
    
    public float GetFinalDashCooldown() 
    {
        float r = Mathf.Clamp(bonusDashCooldownReduction, 0f, 0.8f); 
        return baseDashCooldown * (1f - r);
    }

    public float GetFinalDrawCooldown()
    {
        float finalSpeed = drawSpeed * (1f + bonusDrawSpeed);
        if (finalSpeed <= 0.1f) finalSpeed = 0.1f; 
        return 1f / finalSpeed;
    }
    
    public int GetFinalMaxHandSize()
    {
        return Mathf.FloorToInt(baseMaxHandSize + bonusMaxHandSize);
    }

    public int GetFinalStartHandCount()
    {
        return Mathf.FloorToInt(baseStartHandCount + bonusStartHandCount);
    }

    public float GetFinalCastRange(float baseValue)
    {
        float final = baseValue + bonusCastRange;
        return Mathf.Max(0, final); // 음수 방지
    }

    public float GetFinalAoeRadius(float baseValue)
    {
        // [수정] 기본 범위가 0 이하라면(단일 타겟), 보너스를 받지 않음.
        if (baseValue <= 0) return 0f;

        float final = baseValue + bonusAoeRadius;
        return Mathf.Max(0, final);
    }
}