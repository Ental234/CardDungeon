using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; // [필수] 이 줄이 없으면 PointerEventData 에러가 납니다!
using TMPro;

// 인터페이스 추가 (마우스 진입/나감 감지)
public class CardUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI References")]
    public TMP_Text nameText;       
    public TMP_Text costText;       
    public TMP_Text descriptionText;
    public Image cardImage;         

    public CardData Data { get; private set; }

    public void Initialize(CardData data)
    {
        this.Data = data;

        if (nameText != null) nameText.text = data.cardName;
        if (costText != null) costText.text = data.manaCost.ToString();
        if (descriptionText != null) descriptionText.text = data.description;

        if (cardImage != null && data.icon != null) 
        {
            cardImage.sprite = data.icon;
        }
    }

    // -------------------------------------------------------------
    // 시각 효과
    // -------------------------------------------------------------

    public void SetSortingOrder(int order)
    {
        transform.SetSiblingIndex(order);
    }

    // 하이라이트 (HandManager가 스케일을 직접 처리하므로 여기선 아무것도 안 함)
    public void SetHighlight(bool isActive) { }

    // HandManager가 사용하는 UI 좌표 감지 함수
    public bool IsPointOverCard(Vector2 screenPos)
    {
        RectTransform rect = GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(rect, screenPos);
    }

    // -------------------------------------------------------------
    // 마우스 이벤트 자동 감지 (보상 패널용)
    // -------------------------------------------------------------

    // 마우스가 들어왔을 때
    public void OnPointerEnter(PointerEventData eventData)
    {
        // HandManager가 관리하지 않는 카드(보상 카드)일 때만 스스로 커짐
        if (HandManager.Instance == null || !HandManager.Instance.IsMyCard(this))
        {
            SetHighlight(true);
        }
    }

    // 마우스가 나갔을 때
    public void OnPointerExit(PointerEventData eventData)
    {
        if (HandManager.Instance == null || !HandManager.Instance.IsMyCard(this))
        {
            SetHighlight(false);
        }
    }
}