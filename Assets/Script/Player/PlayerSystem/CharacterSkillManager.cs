using UnityEngine;
using System; 

public class CharacterSkillManager : MonoBehaviour
{
    public CharacterData characterData; 

    // UI 신호 (차징 중인가?, 비율)
    public event Action<bool, float> OnChargeStateChanged;

    private class RuntimeSkillState
    {
        public CardData data;      
        public float currentTimer; 
        public float currentCharge;
        public bool isCharging;    
        public bool wasKeyPressed; 

        public RuntimeSkillState(CardData card)
        {
            this.data = card;
        }
    }

    private RuntimeSkillState stateQ;
    private RuntimeSkillState stateE;
    private RuntimeSkillState stateR;

    [Header("Settings")]
    public bool blockSkillWhileAiming = true;

    [Header("Dependencies")]
    public CardCaster cardCaster;
    public UnitStats myStats;

    private void Start()
    {
        if (cardCaster == null) cardCaster = GetComponent<CardCaster>();
        if (myStats == null) myStats = GetComponent<UnitStats>(); 

        if (characterData != null) InitializeSkills(characterData);
    }

    public void InitializeSkills(CharacterData data)
    {
        characterData = data;
        if (data.skillQ != null) stateQ = new RuntimeSkillState(data.skillQ);
        if (data.skillE != null) stateE = new RuntimeSkillState(data.skillE);
        if (data.skillR != null) stateR = new RuntimeSkillState(data.skillR);
    }

    private void Update()
    {
        // [안전장치] 데이터나 매니저가 없으면 대기
        if (characterData == null || PlayerInputHandler.Instance == null) return;

        // 카드 조준 중 스킬 차단
        if (blockSkillWhileAiming && HandManager.Instance != null && HandManager.Instance.IsAiming) return;

        UpdateTimer(stateQ);
        UpdateTimer(stateE);
        UpdateTimer(stateR);

        bool isAnySkillCharging = false;
        float maxChargeRatio = 0f;

        // 우선순위: R > E > Q
        if (stateR != null && PlayerInputHandler.Instance.IsRHeld)
            HandleSkill(stateR, true, ref isAnySkillCharging, ref maxChargeRatio);
        else if (stateE != null && PlayerInputHandler.Instance.IsEHeld)
            HandleSkill(stateE, true, ref isAnySkillCharging, ref maxChargeRatio);
        else if (stateQ != null && PlayerInputHandler.Instance.IsQHeld)
            HandleSkill(stateQ, true, ref isAnySkillCharging, ref maxChargeRatio);
        else
        {
            if (stateQ != null) HandleSkill(stateQ, false, ref isAnySkillCharging, ref maxChargeRatio);
            if (stateE != null) HandleSkill(stateE, false, ref isAnySkillCharging, ref maxChargeRatio);
            if (stateR != null) HandleSkill(stateR, false, ref isAnySkillCharging, ref maxChargeRatio);
        }

        if (!isAnySkillCharging) PlayerInputHandler.Instance.HideIndicators();

        OnChargeStateChanged?.Invoke(isAnySkillCharging, maxChargeRatio);
    }

    private void UpdateTimer(RuntimeSkillState state)
    {
        if (state != null && state.currentTimer > 0) 
            state.currentTimer -= Time.deltaTime;
    }

    // ★ 여기가 핵심입니다! (이동 제어 로직)
    private void HandleSkill(RuntimeSkillState state, bool isKeyPressed, ref bool isChargingOutput, ref float ratioOutput)
    {
        // 1. 타겟팅 및 사거리 계산
        Vector2 mousePos = PlayerInputHandler.Instance.MouseWorldPos;
        Vector2 playerPos = transform.position;
        float finalRange = (myStats != null) ? myStats.GetFinalCastRange(state.data.castRange) : state.data.castRange;

        float dist = Vector2.Distance(playerPos, mousePos);
        Vector2 targetPos = mousePos;
        if (dist > finalRange)
        {
            Vector2 dir = (mousePos - playerPos).normalized;
            targetPos = playerPos + (dir * finalRange);
        }

        // 인디케이터 표시
        if (isKeyPressed)
        {
            PlayerInputHandler.Instance.ShowIndicators(state.data, targetPos);
            isChargingOutput = true; // 스킬 사용 중임을 알림
        }

        // 2. 스킬 타입별 로직
        switch (state.data.inputType)
        {
            case SkillInputType.Instant:
                if (!isKeyPressed && state.wasKeyPressed && state.currentTimer <= 0)
                {
                    if (cardCaster.TryCastCard(state.data, targetPos))
                        state.currentTimer = state.data.cooldown;
                }
                break;

            case SkillInputType.Continuous: // 연사형 (키다운)
                if (isKeyPressed)
                {
                    // ★ [수정] 체크박스가 켜진 경우에만 멈춤! (이 if문이 빠져있었음)
                    if (state.data.stopMoveOnUse) 
                        PlayerInputHandler.Instance.IsMovementLocked = true;

                    isChargingOutput = true; 

                    if (state.currentTimer <= 0)
                    {
                        if (cardCaster.TryCastCard(state.data, targetPos))
                            state.currentTimer = state.data.cooldown;
                    }
                }
                else
                {
                    // 키를 떼면 잠금 해제 (잠궜든 안 잠궜든 안전하게 해제)
                    if (state.wasKeyPressed) 
                        PlayerInputHandler.Instance.IsMovementLocked = false;
                }
                break;

            case SkillInputType.Charging:
            case SkillInputType.Casting: // 차징 & 캐스팅 통합
                if (isKeyPressed)
                {
                    if (state.currentTimer <= 0)
                    {
                        state.isCharging = true;
                        state.currentCharge += Time.deltaTime;

                        // ★ [수정] 여기서도 체크박스 확인!
                        if (state.data.stopMoveOnUse) 
                            PlayerInputHandler.Instance.IsMovementLocked = true;

                        isChargingOutput = true; 
                        ratioOutput = Mathf.Clamp01(state.currentCharge / state.data.maxChargeTime);

                        // 캐스팅 완료 시 (Casting 타입만)
                        if (state.data.inputType == SkillInputType.Casting && state.currentCharge >= state.data.maxChargeTime)
                        {
                            cardCaster.TryCastCard(state.data, targetPos);
                            
                            // 초기화
                            state.currentTimer = state.data.cooldown;
                            state.currentCharge = 0f;
                            state.isCharging = false;
                            
                            // 완료 후 이동 잠금 해제
                            PlayerInputHandler.Instance.IsMovementLocked = false;
                        }
                    }
                }
                else
                {
                    // Charging 타입은 뗄 때 발사
                    if (state.isCharging)
                    {
                        if (state.data.inputType == SkillInputType.Charging)
                        {
                            cardCaster.TryCastCard(state.data, targetPos);
                            state.currentTimer = state.data.cooldown;
                        }
                        
                        // 초기화 및 잠금 해제
                        state.isCharging = false;
                        state.currentCharge = 0f;
                        PlayerInputHandler.Instance.IsMovementLocked = false;
                    }
                }
                break;
        }

        state.wasKeyPressed = isKeyPressed;
    }
}