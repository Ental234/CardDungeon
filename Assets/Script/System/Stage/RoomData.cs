using UnityEngine;

// 적 한 종류의 스폰 설정.
// count: 이 방에서 고정 스폰 수.
// weight: RandomWeighted 모드에서 이 적이 선택될 가중치 (높을수록 자주 등장).
[System.Serializable]
public class EnemySpawnEntry
{
    [Tooltip("EnemyBase(또는 하위) 컴포넌트가 붙은 적 프리팹")]
    public GameObject prefab;

    [Tooltip("이 방에서 스폰할 수. RandomWeighted 모드에선 총 스폰 수 풀에서 weight 비율로 대체됨.")]
    [Min(1)] public int count = 1;

    [Tooltip("RandomWeighted 모드용 가중치. 값이 클수록 더 자주 선택됨.")]
    [Min(0f)] public float weight = 1f;
}

[CreateAssetMenu(fileName = "NewRoomData", menuName = "Dungeon/Room Data")]
public class RoomData : ScriptableObject
{
    // ── 식별 ────────────────────────────────────────────────────────────
    [Header("Identity")]
    public string roomId;
    public RoomType roomType = RoomType.Normal;

    // ── 일반/엘리트 방 스폰 테이블 ──────────────────────────────────────
    [Header("Enemy Spawns")]
    [Tooltip("Normal / Elite 방에서 사용. Boss 방은 아래 bossPrefab 사용.")]
    public EnemySpawnEntry[] enemySpawnTable;

    [Tooltip("스폰 방식. Sequential = 테이블 순서대로, RandomWeighted = weight 비율로 총 spawnPoolCount마리 선택")]
    public PatternSelectMode spawnMode = PatternSelectMode.Sequential;

    [Tooltip("RandomWeighted 모드에서 이 방에 스폰할 총 적 수.")]
    [Min(1)] public int spawnPoolCount = 5;

    // ── 보스 방 전용 ─────────────────────────────────────────────────────
    [Header("Boss Room")]
    [Tooltip("roomType == Boss 일 때만 사용. BossController 컴포넌트가 붙은 프리팹.")]
    public GameObject bossPrefab;

    // ── 연결 방 (분기) ───────────────────────────────────────────────────
    [Header("Connections")]
    [Tooltip("이 방 클리어 후 이동 가능한 다음 방 목록. 1개면 단일 이동, 2개 이상이면 플레이어가 선택.")]
    public RoomData[] nextRooms;

    // ── 런타임 상태 (에셋에 영구 저장 안 됨) ────────────────────────────
    [Header("Runtime State")]
    [HideInInspector] public bool isCleared;

    // 런 시작 or 씬 로드 시 RoomManager가 호출해 초기화.
    public void ResetState() => isCleared = false;

    // 편의 프로퍼티: 이 방의 예상 총 스폰 수 (Sequential 기준)
    public int TotalEnemyCount
    {
        get
        {
            if (roomType == RoomType.Boss) return 1;
            if (enemySpawnTable == null) return 0;
            int total = 0;
            foreach (var e in enemySpawnTable) total += e.count;
            return total;
        }
    }

    // 보스 방 유효성 체크
    public bool IsValid()
    {
        if (roomType == RoomType.Boss) return bossPrefab != null;
        if (roomType == RoomType.Normal || roomType == RoomType.Elite)
            return enemySpawnTable != null && enemySpawnTable.Length > 0;
        return true; // Start, Reward는 적 없이 유효
    }
}
