using UnityEngine;
using UnityEngine.UI;

public class CastBarUI : MonoBehaviour
{
    public Slider slider;
    private CharacterSkillManager playerSkillManager;

    private void Start()
    {
        if (slider == null) slider = GetComponent<Slider>();
        
        // 씬에 있는 플레이어 찾기
        playerSkillManager = FindObjectOfType<CharacterSkillManager>();
    }

    private void OnEnable()
    {
        Invoke("FindAndSubscribe", 0.1f);
    }

    private void OnDisable()
    {
        if (playerSkillManager != null)
            playerSkillManager.OnChargeStateChanged -= UpdateUI;
    }

    void FindAndSubscribe()
    {
        playerSkillManager = FindObjectOfType<CharacterSkillManager>();
        if (playerSkillManager != null)
        {
            playerSkillManager.OnChargeStateChanged += UpdateUI;
        }
    }

    // [이벤트 방식] CharacterSkillManager가 보내는 신호 처리
    void UpdateUI(bool isCharging, float ratio)
    {
        if (slider == null) return;

        if (isCharging)
        {
            slider.gameObject.SetActive(true);
            slider.value = ratio;
        }
        else
        {
            slider.gameObject.SetActive(false);
        }
    }

    // ▼▼▼ [CardCaster 호환용 함수들 (에러 해결!)] ▼▼▼

    // 1. "야! 바 보여줘!" (매개변수 없이 부를 때)
    public void ShowCastBar()
    {
        if (slider != null) slider.gameObject.SetActive(true);
    }

    // 1-1. ★ [추가] "야! 2초 동안 보여줘!" (매개변수 넣어서 부를 때 - 에러 CS1501 해결)
    public void ShowCastBar(float duration)
    {
        if (slider != null) slider.gameObject.SetActive(true);
    }

    // 2. "야! 바 숨겨!"
    public void HideCastBar()
    {
        if (slider != null) slider.gameObject.SetActive(false);
    }

    // 3. "야! 게이지 업데이트 해!" (현재값, 최대값 줄 때)
    public void UpdateProgress(float current, float max)
    {
        if (slider != null)
        {
            slider.gameObject.SetActive(true);
            slider.value = current / max;
        }
    }

    // 3-1. ★ [추가] "야! 50%야!" (비율값 하나만 줄 때 - 에러 CS7036 해결)
    public void UpdateProgress(float ratio)
    {
        if (slider != null)
        {
            slider.gameObject.SetActive(true);
            slider.value = ratio;
        }
    }
}