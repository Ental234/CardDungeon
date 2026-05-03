using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Character", menuName = "Game Data/Character Data")]
public class CharacterData : ScriptableObject
{
    [Header("Identity")]
    public string characterName;
    [TextArea] public string description; 
    public Sprite characterIcon;
    public GameObject characterPrefab;

    [Header("Base Stats (Health & Defense)")]
    public float maxHealth = 100f;
    public float healthRegen = 1f;    // [추가됨]
    public float defense = 0f;        // [추가됨]

    [Header("Base Stats (Mana & Draw)")]
    public float maxMana = 100f;
    public float manaRegen = 5f;      // [추가됨]
    public float drawSpeed = 1.0f;

    [Header("Base Stats (Combat & Move)")]
    public float attackDamage = 10f;  // [추가됨] 기본 공격력
    public float moveSpeed = 5f;
    

    [Header("Card Rules")]
    public int maxHandSize = 5;     // 기본값 5
    public int startHandCount = 4;

    [Header("Dash Settings")]
    public DashType dashType;           // 구르기냐, 텔레포트냐
    public float dashDistance = 4f;     // 이동 거리 (기사는 3, 마법사는 6 설정 가능)
    public float dashCooldown = 1.0f;
    public float dashDuration = 0.2f;   // 이동하는 데 걸리는 시간 (짧을수록 빠름)

    [Header("Dash Visuals")]
    public GameObject dashEffectPrefab; // 대쉬할 때 생길 이펙트 (먼지, 번개 등)

    [Header("Dash Skill")]
    public GameObject dashSkillPrefab;  // 대쉬 도착 시 실행할 스킬 프리팹
    public CardData dashSkillData;      // 스킬 파라미터 (없으면 프리팹 기본값 사용)

    [Header("Starting Loadout")]
    public List<CardData> startingDeck;

    [Header("Active Skills")]
    public CardData skillQ;
    public CardData skillE;
    public CardData skillR; 
    
    [Header("Passive Skills")]
    public List<PassiveData> passives;
}