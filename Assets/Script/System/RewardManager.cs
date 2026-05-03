using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 

public class RewardManager : MonoBehaviour
{
    public static RewardManager Instance;

    [Header("UI")]
    public GameObject rewardPanel;    
    public Transform cardContainer;   
    public GameObject cardPrefab;     

    [Header("Settings")]
    [Tooltip("보상 선택지에 뜰 카드의 개수")]
    public int rewardOptionCount = 3; // [추가] 여기서 개수 조절 가능!

    [Header("Data")]
    public List<CardData> allCards;   

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void ShowRewardPopup()
    {
        if (rewardPanel != null) rewardPanel.SetActive(true);
        
        // 기존 선택지 초기화
        foreach (Transform child in cardContainer)
        {
            Destroy(child.gameObject);
        }

        // [수정] 설정된 개수(rewardOptionCount)만큼 카드 뽑기
        for (int i = 0; i < rewardOptionCount; i++)
        {
            if(allCards.Count == 0) break; 

            // 랜덤 카드 데이터 선택
            CardData randomCard = allCards[Random.Range(0, allCards.Count)];
            
            // 카드 UI 생성
            GameObject cardObj = Instantiate(cardPrefab, cardContainer);
            CardUI cardUI = cardObj.GetComponent<CardUI>();
            
            // 데이터 연동
            if (cardUI != null)
            {
                cardUI.Initialize(randomCard); 
            }
            
            // 클릭 시 획득 이벤트 연결
            Button btn = cardObj.GetComponent<Button>();
            if (btn == null) btn = cardObj.AddComponent<Button>();
            
            CardData tempRef = randomCard; // 람다 캡처 문제 방지
            btn.onClick.AddListener(() => OnCardSelected(tempRef));
        }
        
        // 게임 일시정지 (선택 고민하는 동안 멈춤)
        Time.timeScale = 0f;
    }

    public void OnCardSelected(CardData selectedCard)
    {
        // HandManager를 통해 덱(버린 카드 더미)에 추가
        if (HandManager.Instance != null)
        {
            HandManager.Instance.AddCardToDeck(selectedCard);
            Debug.Log($"보상 획득: {selectedCard.cardName}");
        }
        else
        {
            Debug.LogError("오류: HandManager가 씬에 없습니다.");
        }

        // 패널 닫고 게임 재개
        if (rewardPanel != null) rewardPanel.SetActive(false);
        Time.timeScale = 1f;

        // 다음 방 진행
        if (RoomManager.Instance != null)
        {
            RoomManager.Instance.OnRewardClosed();
        }
    }
}