using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance;

    [Header("Data File")]
    public CharacterData characterData; // [중요] 여기에 1,2번에서 만든 파일을 넣을 겁니다.

    [Header("In-Game Objects")]
    public UnitStats unitStats; // 플레이어 스탯
    public DeckSystem deckSystem; // 덱 시스템

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        if (characterData != null)
        {
            InitializeCharacter();
        }
    }

    private void InitializeCharacter()
    {
        // 파일에 적힌 내용을 실제 게임 오브젝트(UnitStats)에 주입
        if (unitStats != null)
        {
            unitStats.Initialize(characterData);
        }

        if (deckSystem != null)
        {
            deckSystem.startingDeck = new System.Collections.Generic.List<CardData>(characterData.startingDeck);
            deckSystem.InitializeDeck();
        }

        if (characterData.passives != null)
        {
            foreach (PassiveData passive in characterData.passives)
            {
                if (passive != null)
                {
                    // UnitStats에게 패시브 효과를 줌
                    passive.OnEquip(unitStats);
                }
            }
        }
    PlayerController pc = FindFirstObjectByType<PlayerController>(); // 최신 문법 적용
    if (pc != null)
    {
        pc.Initialize(characterData);
    }
       
    }
}