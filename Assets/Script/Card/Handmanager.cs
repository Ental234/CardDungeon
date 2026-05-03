using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // New Input System
using UnityEngine.EventSystems;

public class HandManager : MonoBehaviour
{
    public static HandManager Instance;

    [Header("Dependencies")]
    public DeckSystem deckSystem;
    public CardCaster cardCaster;
    public Transform playerTransform;

    [Header("Settings")]
    public GameObject cardPrefab; 
    public Transform handPoint;      
    
    [Header("Fan Layout Settings")]
    [Range(50f, 500f)] public float cardSpacing = 150f;
    public float maxTotalWidth = 1000f;
    public float verticalArch = 20f;
    public float rotationArch = 10f;

    [Header("Animation")]
    public float selectionHeight = 50f;
    public float normalScale = 0.7f;
    public float highlightScale = 1.0f;
    public float scaleSpeed = 10f;

    [Header("Spring Settings")]
    public float springStrength = 300f;
    public float springDamping = 22f;

    [Header("Hover Spread")]
    public float neighborSpread = 30f;

    private List<CardUI> handCards = new List<CardUI>();
    private Dictionary<CardUI, Vector2> posVelocities = new Dictionary<CardUI, Vector2>();
    private Dictionary<CardUI, float> rotVelocities = new Dictionary<CardUI, float>();
    
    private CardUI selectedCard = null;
    private bool isAiming = false;
    private bool isCtrlAiming = false;

    private int selectedIndex = -1;
    private int hoverIndex = -1;

    // 다른 스크립트에서 조준 중인지 알 수 있게 공개
    public bool IsAiming => isAiming;
    public int HandCount => handCards.Count;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        if (deckSystem != null)
        {
            deckSystem.OnCardDrawn += AddCardToHand;
        }
        else
        {
            deckSystem = FindFirstObjectByType<DeckSystem>();
            if (deckSystem != null) deckSystem.OnCardDrawn += AddCardToHand;
        }
    }

    private void OnDestroy()
    {
        if (deckSystem != null)
        {
            deckSystem.OnCardDrawn -= AddCardToHand;
        }
    }

    private void Update()
    {
        if (PlayerInputHandler.Instance == null) return;
        if (Mouse.current == null) return;

        HandleCtrlInput();
        HandleMouseInput();
        UpdateHandVisuals();
    }

    private void HandleCtrlInput()
    {
        if (Keyboard.current == null) return;

        // Ctrl 처음 눌렀을 때 → 1번 카드 홀딩
        if (Keyboard.current.ctrlKey.wasPressedThisFrame)
        {
            if (handCards.Count > 0)
            {
                isCtrlAiming = true;
                StartAiming(handCards[0]);
            }
            return;
        }

        // Ctrl 누르고 있는 동안 → 휠로 카드 전환
        if (isCtrlAiming && isAiming)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (scroll > 0f) SwitchSelectedCard(-1); // 휠 업 → 이전
            if (scroll < 0f) SwitchSelectedCard(+1); // 휠 다운 → 다음
        }

        // Ctrl 뗐을 때 → 조준 취소
        if (Keyboard.current.ctrlKey.wasReleasedThisFrame && isCtrlAiming)
        {
            isCtrlAiming = false;
            CancelAiming();
        }
    }

    private void SwitchSelectedCard(int direction)
    {
        int count = handCards.Count;
        int newIndex = (selectedIndex + direction + count) % count;
        if (newIndex != selectedIndex)
            StartAiming(handCards[newIndex]);
    }

    // ★ [핵심] 다른 스크립트가 끈 범위를 다시 켜기 위해 LateUpdate 사용
    private void LateUpdate()
    {
        if (isAiming && selectedCard != null && PlayerInputHandler.Instance != null)
        {
            // 조준 위치 다시 계산 (카메라 움직임 반영)
            Vector2 mousePos = PlayerInputHandler.Instance.MouseWorldPos;
            Vector2 playerPos = playerTransform.position;
            float dist = Vector2.Distance(playerPos, mousePos);
            Vector2 targetPos = mousePos;

            if (dist > selectedCard.Data.castRange)
            {
                Vector2 dir = (mousePos - playerPos).normalized;
                targetPos = playerPos + dir * selectedCard.Data.castRange;
            }

            // ★ 강제로 범위 표시 (CharacterSkillManager가 끈 걸 덮어씀)
            PlayerInputHandler.Instance.ShowIndicators(selectedCard.Data, targetPos);
        }
    }

    private void HandleMouseInput()
    {
        // New Input System
        bool isPress = Mouse.current.leftButton.wasPressedThisFrame;   // 막 눌렀을 때
        bool isHold = Mouse.current.leftButton.isPressed;              // 누르고 있는 중
        bool isRelease = Mouse.current.leftButton.wasReleasedThisFrame;// 손을 뗐을 때
        bool isRightClick = Mouse.current.rightButton.wasPressedThisFrame;

        // 1. 카드를 들고 조준 중일 때 (드래그 중)
        if (isAiming && selectedCard != null)
        {
            hoverIndex = -1; 
            
            // 타겟 위치 계산
            Vector2 mousePos = PlayerInputHandler.Instance.MouseWorldPos;
            Vector2 playerPos = playerTransform.position;
            float dist = Vector2.Distance(playerPos, mousePos);
            Vector2 targetPos = mousePos;

            if (dist > selectedCard.Data.castRange)
            {
                Vector2 dir = (mousePos - playerPos).normalized;
                targetPos = playerPos + dir * selectedCard.Data.castRange;
            }

            // 범위 표시 (LateUpdate에서도 보정하지만 여기서도 갱신)
            PlayerInputHandler.Instance.ShowIndicators(selectedCard.Data, targetPos);

            // ★ [변경점] 마우스를 떼면 발사 (Release to Cast)
            if (isRelease)
            {
                // UI 위에서 뗐으면 취소할지, 그냥 쏠지는 기획에 따라 다름 (여기선 그냥 발사)
                TryCastCard(targetPos);
            }

            // 우클릭하면 취소
            if (isRightClick) CancelAiming();
            
            return; 
        }

        // 2. 카드 선택 (처음 누를 때)
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            CardUI target = GetCardUnderMouse();
        
            if (target != null)
            {
                hoverIndex = handCards.IndexOf(target);
                
                // ★ [변경점] 누르는 순간(Press) 조준 시작
                if (isPress && !isAiming) 
                {
                    StartAiming(target);
                }
            }
            else
            {
                hoverIndex = -1;
            }
        }
        else
        {
            hoverIndex = -1;
        }
    }

    private CardUI GetCardUnderMouse()
    {
        if (isAiming || PlayerInputHandler.Instance == null) return null;

        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

        for (int i = handCards.Count - 1; i >= 0; i--)
        {
            if (handCards[i].IsPointOverCard(mouseScreenPos))
            {
                return handCards[i];
            }
        }
        return null;
    }

    public void AddCardToHand(CardData data)
    {
        if (cardPrefab == null || handPoint == null) return;
        
        GameObject go = Instantiate(cardPrefab, handPoint);
        CardUI cardUI = go.GetComponent<CardUI>();
        
        if (cardUI != null)
        {
            cardUI.Initialize(data);
            handCards.Add(cardUI);
        }
    }

    public void RemoveCard(CardUI card)
    {
        if (handCards.Contains(card))
        {
            handCards.Remove(card);
            posVelocities.Remove(card);
            rotVelocities.Remove(card);
            Destroy(card.gameObject);
        }
    }

    private void StartAiming(CardUI card)
    {
        selectedCard = card;
        selectedIndex = handCards.IndexOf(card);
        isAiming = true;

        if (card.Data.targetType == TargetType.Enemy || card.Data.targetType == TargetType.Ground || card.Data.targetType == TargetType.AnyUnit)
            SetCardAlpha(card, 1f);
    }

    public void CancelAiming()
    {
        if (selectedCard != null) SetCardAlpha(selectedCard, 1f);
        isAiming = false;
        selectedCard = null;
        selectedIndex = -1;
        if (PlayerInputHandler.Instance != null) PlayerInputHandler.Instance.HideIndicators();
    }

    private void SetCardAlpha(CardUI card, float alpha)
    {
        CanvasGroup cg = card.GetComponent<CanvasGroup>();
        if (cg == null) cg = card.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = alpha;
    }

    private void TryCastCard(Vector2 targetPos)
    {
        if (selectedCard != null)
        {
            bool success = cardCaster.TryCastCard(selectedCard.Data, targetPos);
            if (success)
            {
                if (deckSystem != null) deckSystem.AddToDiscard(selectedCard.Data);
                RemoveCard(selectedCard);
            }
        }
        isCtrlAiming = false;
        CancelAiming();
    }

    private void UpdateHandVisuals()
    {
        int count = handCards.Count;
        if (count == 0) return;

        float currentSpacing = cardSpacing;
        float totalWidth = (count - 1) * cardSpacing;

        if (totalWidth > maxTotalWidth)
            currentSpacing = maxTotalWidth / (count - 1);

        float startX = -((currentSpacing * (count - 1)) / 2f);

        for (int i = 0; i < count; i++)
        {
            CardUI card = handCards[i];
            if (card == null) continue;

            RectTransform rect = card.GetComponent<RectTransform>();

            float targetX = startX + (currentSpacing * i);
            float normalizedPos = (count > 1) ? (float)i / (count - 1) : 0.5f;
            float archFactor = 1f - Mathf.Pow(normalizedPos * 2f - 1f, 2f);
            float targetY = archFactor * verticalArch;
            float targetRot = Mathf.Lerp(rotationArch, -rotationArch, normalizedPos);

            // 호버/선택 카드 올리기
            if (isAiming && card == selectedCard)
            {
                bool isHideCard = card.Data.targetType == TargetType.Enemy || card.Data.targetType == TargetType.Ground || card.Data.targetType == TargetType.AnyUnit;
                if (isHideCard)
                {
                    targetX = 0f;
                    targetY = selectionHeight;
                }
                else
                {
                    RectTransform handRect = handPoint as RectTransform;
                    Vector2 mouseScreen = Mouse.current.position.ReadValue();
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(handRect, mouseScreen, null, out Vector2 mouseLocal);
                    targetX = mouseLocal.x;
                    targetY = mouseLocal.y + selectionHeight;
                }
                targetRot = 0f;
                card.SetHighlight(true);
            }
            else if (i == hoverIndex)
            {
                targetY += selectionHeight;
                targetRot = 0f;
                card.SetSortingOrder(i);
                card.SetHighlight(true);
            }
            else
            {
                card.SetSortingOrder(i);
                card.SetHighlight(false);
            }

            // 호버된 카드 옆 카드들 벌리기 (드래그 중엔 적용 안 함)
            if (!isAiming && hoverIndex >= 0 && i != hoverIndex)
            {
                float diff = i - hoverIndex;
                targetX += Mathf.Sign(diff) * neighborSpread / Mathf.Abs(diff);
            }

            // 스프링 물리 - 위치
            if (!posVelocities.ContainsKey(card)) posVelocities[card] = Vector2.zero;
            Vector2 currentPos = rect.anchoredPosition;
            Vector2 targetVec = new Vector2(targetX, targetY);
            posVelocities[card] += (targetVec - currentPos) * springStrength * Time.deltaTime;
            posVelocities[card] *= Mathf.Clamp01(1f - springDamping * Time.deltaTime);
            rect.anchoredPosition = currentPos + posVelocities[card] * Time.deltaTime;

            // 스프링 물리 - 회전
            if (!rotVelocities.ContainsKey(card)) rotVelocities[card] = 0f;
            float currentRot = rect.localEulerAngles.z;
            if (currentRot > 180f) currentRot -= 360f; // -180~180 범위로 정규화
            rotVelocities[card] += (targetRot - currentRot) * springStrength * Time.deltaTime;
            rotVelocities[card] *= Mathf.Clamp01(1f - springDamping * Time.deltaTime);
            rect.localRotation = Quaternion.Euler(0, 0, currentRot + rotVelocities[card] * Time.deltaTime);

            // 스케일 보간
            bool isActive = (i == hoverIndex || (isAiming && card == selectedCard));
            float targetScale = isActive ? highlightScale : normalScale;
            card.transform.localScale = Vector3.Lerp(card.transform.localScale, Vector3.one * targetScale, Time.deltaTime * scaleSpeed);
        }

        // 호버/선택 카드를 항상 맨 위에
        if (isAiming && selectedCard != null)
            selectedCard.transform.SetAsLastSibling();
        else if (hoverIndex >= 0 && hoverIndex < handCards.Count)
            handCards[hoverIndex].transform.SetAsLastSibling();
    }

    public bool IsMyCard(CardUI card)
    {
        return handCards.Contains(card);
    }

    public void AddCardToDeck(CardData cardData)
    {
        if (deckSystem != null)
        {
            deckSystem.AddToDiscard(cardData);
            
            if (!deckSystem.startingDeck.Contains(cardData))
            {
                deckSystem.startingDeck.Add(cardData);
            }
            Debug.Log($"[HandManager] 덱 추가: {cardData.cardName}");
        }
    }
}