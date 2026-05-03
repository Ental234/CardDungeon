using UnityEngine;
using UnityEngine.UI;
using TMPro; // 텍스트 표시용 (필요 없으면 생략 가능)

public class PlayerHealthUI : MonoBehaviour
{
    [Header("Reference")]
    // [변경] HealthSystem -> UnitStats로 교체
    public UnitStats playerStats; 

    [Header("HP UI")]
    public Slider hpSlider;
    public TMP_Text hpText; // "100 / 100" 표시용

    [Header("Mana UI (Optional)")]
    public Slider manaSlider;
    public TMP_Text manaText;

    private void Update()
    {
        if (playerStats == null) return;

        UpdateHP();
        UpdateMana();
    }

    private void UpdateHP()
    {
        if (hpSlider != null)
        {
            // [중요] 아이템 보너스까지 합친 '최종 최대 체력'을 가져옴
            float maxHP = playerStats.GetFinalMaxHealth();
            float currentHP = playerStats.currentHealth;

            // 슬라이더 비율 조절 (0 ~ 1)
            hpSlider.value = currentHP / maxHP;
        }

        if (hpText != null)
        {
            // 텍스트 갱신 (예: 85 / 100)
            hpText.text = $"{Mathf.Ceil(playerStats.currentHealth)} / {Mathf.Ceil(playerStats.GetFinalMaxHealth())}";
        }
    }

    private void UpdateMana()
    {
        // 1. 슬라이더가 연결되었는지 확인
        if (manaSlider == null) 
        {
            // 이 로그가 뜨면 2단계(연결)를 다시 해야 함!
            Debug.LogWarning("마나 슬라이더가 연결되지 않았습니다!"); 
            return;
        }

        float maxMP = playerStats.GetFinalMaxMana();
        float currentMP = playerStats.currentMana;

        // 2. 값 확인 로그
        // Debug.Log($"마나 갱신 중: {currentMP} / {maxMP}");

        manaSlider.value = currentMP / maxMP;

        if (manaText != null)
        {
            manaText.text = $"{Mathf.Ceil(playerStats.currentMana)} / {Mathf.Ceil(playerStats.GetFinalMaxMana())}";
        }
    }
}