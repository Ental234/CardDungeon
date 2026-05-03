using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DeckSystem : MonoBehaviour
{
    [Header("References")]
    public UnitStats playerStats;

    [Header("Deck Settings")]
    public List<CardData> startingDeck;
    
    // [변경] 기존에 있던 initialHandSize, maxHandSize 변수는 삭제되었습니다.
    // 이제 UnitStats의 수치를 따릅니다.

    [Tooltip("기본 드로우 간격 (스탯이 1일 때 기준)")]
    public float baseDrawInterval = 3.0f;

    [Header("UI References")]
    public TMP_Text deckCountText;
    public TMP_Text discardCountText;

    public event System.Action<CardData> OnCardDrawn;

    private List<CardData> drawPile = new List<CardData>();
    private List<CardData> discardPile = new List<CardData>();
    private List<CardData> exhaustPile = new List<CardData>();

    private void Start()
    {
        if (playerStats == null)
        {
            playerStats = FindFirstObjectByType<UnitStats>();
        }

        // 덱 초기화가 CharacterManager 등 외부에서 호출되지 않았을 경우를 대비해 실행
        if (drawPile.Count == 0 && startingDeck.Count > 0)
        {
            InitializeDeck();
        }

        // 시작 손패 뽑기 (코루틴)
        StartCoroutine(DrawStartingHand());
        
        // 자동 드로우 시작
        StartCoroutine(AutoDrawRoutine());
    }

    private IEnumerator DrawStartingHand()
    {
        yield return new WaitForSeconds(0.1f); 

        // [변경] UnitStats에서 '시작 손패 개수'를 가져옴
        int startCount = 3; // 기본값
        if (playerStats != null)
        {
            startCount = playerStats.GetFinalStartHandCount();
        }

        for (int i = 0; i < startCount; i++)
        {
            Draw();
        }
    }

    // -------------------------------------------------------------
    // [수정] UnitStats의 MaxHandSize와 DrawSpeed를 반영하도록 변경
    // -------------------------------------------------------------
    private IEnumerator AutoDrawRoutine()
    {
        yield return new WaitForSeconds(0.5f);

        while (true)
        {
            // [변경] 실시간으로 변할 수 있으므로 루프 안에서 계속 체크
            int currentMaxHand = 5;
            if (playerStats != null) currentMaxHand = playerStats.GetFinalMaxHandSize();

            // 1. 손패가 꽉 찼는지 확인
            if (HandManager.Instance != null && HandManager.Instance.HandCount >= currentMaxHand)
            {
                // 자리가 생길 때까지 대기 (최대 손패가 패시브로 늘어날 수도 있으니 계속 확인)
                yield return new WaitUntil(() => 
                {
                    int rtMax = (playerStats != null) ? playerStats.GetFinalMaxHandSize() : 5;
                    return HandManager.Instance.HandCount < rtMax;
                });
            }

            // 2. 드로우 속도 계산
            float actualWaitTime = baseDrawInterval;
            if (playerStats != null)
            {
                actualWaitTime = baseDrawInterval * playerStats.GetFinalDrawCooldown();
            }

            // 3. 대기
            yield return new WaitForSeconds(actualWaitTime);

            // 4. 드로우 (기다리는 동안 다시 찼는지, 최대 손패가 줄었는지 체크)
            // 다시 한 번 최신 최대치 가져오기
            if (playerStats != null) currentMaxHand = playerStats.GetFinalMaxHandSize();

            if (HandManager.Instance != null && HandManager.Instance.HandCount < currentMaxHand)
            {
                Draw();
            }
        }
    }
    // -------------------------------------------------------------

    public void InitializeDeck()
    {
        drawPile.Clear();
        discardPile.Clear();
        exhaustPile.Clear();
        
        drawPile.AddRange(startingDeck);
        ShuffleDeck();
        UpdateUI();
    }
    
    public CardData Draw()
    {
        if (drawPile.Count <= 0)
        {
            if (discardPile.Count > 0) ReshuffleDiscardToDeck();
            else return null;
        }

        CardData card = drawPile[0];
        drawPile.RemoveAt(0);
        
        UpdateUI();
        OnCardDrawn?.Invoke(card);

        return card;
    }

    public void AddToDiscard(CardData card)
    {
        discardPile.Add(card);
        UpdateUI();
    }
    
    public void AddToExhaust(CardData card)
    {
        exhaustPile.Add(card);
    }

    private void ShuffleDeck()
    {
        for (int i = 0; i < drawPile.Count; i++)
        {
            CardData temp = drawPile[i];
            int r = Random.Range(i, drawPile.Count);
            drawPile[i] = drawPile[r];
            drawPile[r] = temp;
        }
    }

    private void ReshuffleDiscardToDeck()
    {
        drawPile.AddRange(discardPile);
        discardPile.Clear();
        ShuffleDeck();
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (deckCountText) deckCountText.text = $"{drawPile.Count}";
        if (discardCountText) discardCountText.text = $"{discardPile.Count}";
    }
}