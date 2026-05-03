using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum RoomState { Idle, Active, Cleared, Transitioning }

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance;

    // ── 현재 방 ─────────────────────────────────────────────────────────
    [Header("Current Room")]
    [Tooltip("인스펙터에서 지정하면 Start()에서 자동 시작. LoadRoom()으로 런타임 교체 가능.")]
    public RoomData currentRoom;

    // ── 스폰 포인트 ──────────────────────────────────────────────────────
    [Header("Spawn Points")]
    [Tooltip("방 내 고정 스폰 위치 배열. 비어있으면 플레이어 주변 랜덤 위치 사용.")]
    public Transform[] spawnPoints;

    [Header("Fallback Random Spawn (스폰포인트 없을 때)")]
    public float minSpawnDistance = 8f;
    public float maxSpawnDistance = 12f;

    // ── 타이밍 ───────────────────────────────────────────────────────────
    [Header("Timing")]
    [Tooltip("방 진입 후 적 스폰 시작까지 대기")]
    public float combatStartDelay = 0.5f;
    [Tooltip("적 하나씩 스폰할 때 사이 간격")]
    public float spawnInterval = 0.5f;

    // ── 방 환경 교체 (프리팹 방식) ───────────────────────────────────────
    [Header("Room Environment")]
    [Tooltip("방 환경 프리팹(타일맵 등)을 배치/교체할 루트 Transform. 없으면 환경 교체 생략.")]
    public Transform roomSpawnRoot;
    private GameObject currentRoomInstance;

    // ── 상태 ─────────────────────────────────────────────────────────────
    public RoomState State { get; private set; } = RoomState.Idle;
    private int remainingEnemies;
    private Transform playerTransform;

    // ── 이벤트 ───────────────────────────────────────────────────────────
    public event System.Action OnRoomCleared;

    // ─────────────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    private void Start()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;

        if (currentRoom != null)
            StartRoom();
    }

    // ── 외부 진입점 ──────────────────────────────────────────────────────

    // 새 RoomData로 교체 후 전환 시작. 맵 UI나 DoorController에서 호출.
    public void LoadRoom(RoomData room)
    {
        if (room == null) return;
        if (State == RoomState.Transitioning) return;
        State = RoomState.Transitioning;
        StartCoroutine(TransitionRoutine(room));
    }

    // 현재 currentRoom 기준으로 전투 시작.
    // Start 방, Reward 방은 적 없으므로 Cleared 상태로 즉시 세팅.
    public void StartRoom()
    {
        if (currentRoom == null || State == RoomState.Active) return;
        currentRoom.ResetState();

        if (currentRoom.roomType == RoomType.Start || currentRoom.roomType == RoomType.Reward)
        {
            State = RoomState.Cleared;
            return;
        }

        State = RoomState.Active;
        StartCoroutine(SpawnRoutine());
    }

    // RewardManager.OnCardSelected()에서 보상 창 닫힐 때 호출.
    public void OnRewardClosed()
    {
        if (currentRoom?.nextRooms == null || currentRoom.nextRooms.Length == 0) return;

        // 다음 방이 1개면 자동 이동, 2개 이상이면 맵 UI에서 MoveToNextRoom 호출 대기
        if (currentRoom.nextRooms.Length == 1)
            LoadRoom(currentRoom.nextRooms[0]);
    }

    // 맵 선택 UI 등 외부에서 특정 방으로 이동할 때 직접 호출.
    public void MoveToNextRoom(RoomData nextRoom) => LoadRoom(nextRoom);

    // ── 스폰 ─────────────────────────────────────────────────────────────

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(combatStartDelay);

        if (currentRoom.roomType == RoomType.Boss)
        {
            SpawnBoss();
            yield break;
        }

        List<GameObject> toSpawn = BuildSpawnList();
        remainingEnemies = toSpawn.Count;

        if (remainingEnemies == 0)
        {
            HandleRoomCleared();
            yield break;
        }

        foreach (var prefab in toSpawn)
        {
            SpawnEnemy(prefab);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    // RoomData.spawnMode에 따라 스폰할 프리팹 목록 생성
    private List<GameObject> BuildSpawnList()
    {
        var list = new List<GameObject>();
        if (currentRoom.enemySpawnTable == null || currentRoom.enemySpawnTable.Length == 0)
            return list;

        if (currentRoom.spawnMode == PatternSelectMode.Sequential)
        {
            foreach (var entry in currentRoom.enemySpawnTable)
                for (int i = 0; i < entry.count; i++)
                    if (entry.prefab != null) list.Add(entry.prefab);
        }
        else // RandomWeighted
        {
            float totalWeight = 0f;
            foreach (var entry in currentRoom.enemySpawnTable)
                totalWeight += entry.weight;

            for (int i = 0; i < currentRoom.spawnPoolCount; i++)
            {
                float roll = Random.Range(0f, totalWeight);
                float cumul = 0f;
                foreach (var entry in currentRoom.enemySpawnTable)
                {
                    cumul += entry.weight;
                    if (roll <= cumul && entry.prefab != null)
                    {
                        list.Add(entry.prefab);
                        break;
                    }
                }
            }
        }
        return list;
    }

    private void SpawnEnemy(GameObject prefab)
    {
        if (prefab == null) return;
        var enemy = Instantiate(prefab, GetSpawnPosition(), Quaternion.identity);

        // EnemyBase 수정 없이 UnitStats.OnDied 직접 구독으로 사망 추적
        var stats = enemy.GetComponent<UnitStats>();
        if (stats != null)
            stats.OnDied += OnEnemyDefeated;
        else
            remainingEnemies--; // UnitStats 없으면 카운트에서 제외
    }

    private void SpawnBoss()
    {
        if (currentRoom.bossPrefab == null)
        {
            Debug.LogWarning($"[RoomManager] '{currentRoom.roomId}' Boss 방에 bossPrefab이 없음.");
            HandleRoomCleared();
            return;
        }

        remainingEnemies = 1;
        var boss = Instantiate(currentRoom.bossPrefab, GetSpawnPosition(), Quaternion.identity);

        // BossController는 Start()에서 자기 초기화 (플레이어 탐색 + 패턴 루프 시작)
        // 추가 초기화 없이 인스턴스화만으로 동작

        var stats = boss.GetComponent<UnitStats>();
        if (stats != null)
            stats.OnDied += OnEnemyDefeated;
        else
            remainingEnemies = 0;
    }

    private Vector3 GetSpawnPosition()
    {
        if (spawnPoints != null && spawnPoints.Length > 0)
            return spawnPoints[Random.Range(0, spawnPoints.Length)].position;

        if (playerTransform == null) return Vector3.zero;
        Vector2 dir = Random.insideUnitCircle.normalized;
        float dist = Random.Range(minSpawnDistance, maxSpawnDistance);
        return playerTransform.position + (Vector3)(dir * dist);
    }

    // ── 클리어 ───────────────────────────────────────────────────────────

    // UnitStats.OnDied에 구독됨. 적 한 마리 사망마다 호출.
    private void OnEnemyDefeated()
    {
        remainingEnemies--;
        if (remainingEnemies <= 0)
            HandleRoomCleared();
    }

    private void HandleRoomCleared()
    {
        if (State != RoomState.Active) return; // 중복 호출 방지
        currentRoom.isCleared = true;
        State = RoomState.Cleared;
        OnRoomCleared?.Invoke();

        if (RewardManager.Instance != null)
            RewardManager.Instance.ShowRewardPopup();
        else
            OnRewardClosed(); // RewardManager 없으면 바로 다음 방으로
    }

    // ── 방 환경 교체 ─────────────────────────────────────────────────────

    // roomSpawnRoot 아래 기존 환경 파괴 후 새 환경 프리팹 배치.
    // RoomData에 environmentPrefab 필드 추가 시 여기서 Instantiate.
    private void SwapRoomEnvironment()
    {
        if (roomSpawnRoot == null) return;
        if (currentRoomInstance != null)
        {
            Destroy(currentRoomInstance);
            currentRoomInstance = null;
        }
        // TODO: RoomData에 environmentPrefab 추가 시 아래 주석 해제
        // if (currentRoom.environmentPrefab != null)
        //     currentRoomInstance = Instantiate(currentRoom.environmentPrefab, roomSpawnRoot.position, Quaternion.identity, roomSpawnRoot);
    }

    private IEnumerator TransitionRoutine(RoomData nextRoom)
    {
        // 전환 연출 훅 (페이드 인/아웃 등 추가 가능)
        yield return null;

        currentRoom = nextRoom;
        SwapRoomEnvironment();

        State = RoomState.Idle;
        StartRoom();
    }
}
