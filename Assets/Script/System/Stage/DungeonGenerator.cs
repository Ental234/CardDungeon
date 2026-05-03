using System.Collections.Generic;
using UnityEngine;

// 던전 그래프의 노드 하나. 씬에 배치된 RoomTemplate 인스턴스 + 연결 정보를 가진다.
public class DungeonRoom
{
    public RoomTemplate template;       // 씬에 배치된 프리팹 인스턴스
    public RoomType     roomType;
    public Vector2Int   gridPos;        // 격자 좌표 (월드 좌표 아님)
    public List<DungeonRoom> neighbors = new List<DungeonRoom>();
    public bool isCleared;
}

// 절차적 던전 배치 생성기. RoomTemplate 프리팹을 월드에 인스턴스화하고
// DungeonRoom 그래프로 연결한다. RoomManager가 있으면 전투를 위임한다.
public class DungeonGenerator : MonoBehaviour
{
    public static DungeonGenerator Instance;

    // ── 생성 파라미터 ────────────────────────────────────────────────────
    [Header("Generation Settings")]
    [Range(3, 10)]
    [Tooltip("Start + Normal + Boss 포함 메인 경로 방 총 수")]
    public int mainPathLength = 5;

    [Range(0, 4)]
    [Tooltip("메인 경로에서 파생되는 분기 방 수 (Elite / Reward 교대 배치)")]
    public int branchCount = 2;

    [Tooltip("방 사이 간격 (유니티 유닛). roomWidth(20) + 복도 여유 = 25 권장")]
    public float roomSpacing = 25f;

    // ── 방 프리팹 ────────────────────────────────────────────────────────
    [Header("Room Prefabs")]
    [Tooltip("Normal 방 프리팹 목록 — 생성 시 랜덤 선택")]
    public RoomTemplate[] normalRoomPrefabs;

    public RoomTemplate eliteRoomPrefab;
    public RoomTemplate bossRoomPrefab;
    public RoomTemplate rewardRoomPrefab;
    public RoomTemplate startRoomPrefab;

    // ── 런타임 상태 ──────────────────────────────────────────────────────
    private readonly List<DungeonRoom>              allRooms = new List<DungeonRoom>();
    private readonly Dictionary<Vector2Int, DungeonRoom> roomGrid = new Dictionary<Vector2Int, DungeonRoom>();

    public DungeonRoom StartRoom   { get; private set; }
    public DungeonRoom CurrentRoom { get; private set; }
    public IReadOnlyList<DungeonRoom> AllRooms => allRooms;

    // 방 전환 시 외부 시스템(카메라, UI 등)에 알림
    public event System.Action<DungeonRoom> OnRoomEntered;

    // ─────────────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    private void Start() => GenerateDungeon();

    // ── 공개 API ─────────────────────────────────────────────────────────

    // 던전 전체를 다시 생성. 런 재시작 시 호출 가능.
    public void GenerateDungeon()
    {
        ClearDungeon();

        var mainPath = BuildMainPath();
        if (mainPath == null || mainPath.Count == 0)
        {
            Debug.LogError("[DungeonGenerator] 메인 경로 생성 실패. 프리팹 설정을 확인하세요.");
            return;
        }

        BuildBranches(mainPath);
        LinkNeighbors();

        StartRoom = mainPath[0];
        EnterRoom(StartRoom);
    }

    // 플레이어가 특정 방에 진입할 때 호출. (DoorController 또는 이동 감지 등에서 호출)
    public void EnterRoom(DungeonRoom room)
    {
        if (room == null) return;

        CurrentRoom?.template?.OnRoomExit();
        CurrentRoom = room;
        room.template?.OnRoomEnter();

        // RoomManager와 연동: 스폰포인트 주입 후 방 전투 위임
        if (RoomManager.Instance != null && room.template != null)
        {
            var spawnPts = room.template.enemySpawnPoints;
            if (spawnPts != null && spawnPts.Length > 0)
                RoomManager.Instance.spawnPoints = spawnPts;

            // RoomTemplate에 RoomData가 연결된 경우 RoomManager로 전투 위임
            if (room.template.roomData != null)
                RoomManager.Instance.LoadRoom(room.template.roomData);
        }

        OnRoomEntered?.Invoke(room);
    }

    // 두 인접 방 사이의 출구 방향 문자열 반환. DoorController 연동용.
    // from → to 방향: "Right" / "Left" / "Up" / "Down"
    public static string ExitDirection(DungeonRoom from, DungeonRoom to)
    {
        var d = to.gridPos - from.gridPos;
        if (d == Vector2Int.right) return "Right";
        if (d == Vector2Int.left)  return "Left";
        if (d == Vector2Int.up)    return "Up";
        if (d == Vector2Int.down)  return "Down";
        return null;
    }

    // ── 생성 ─────────────────────────────────────────────────────────────

    // Start → Normal×(mainPathLength-2) → Boss 순서로 메인 경로 생성.
    // 각 방은 이전 방의 오른쪽(+1,0) 또는 아래(0,-1)에 배치.
    private List<DungeonRoom> BuildMainPath()
    {
        var path = new List<DungeonRoom>();
        var pos = Vector2Int.zero;

        var startRoom = CreateRoom(RoomType.Start, pos);
        if (startRoom == null) return null;
        path.Add(startRoom);

        int normalCount = Mathf.Max(1, mainPathLength - 2);
        for (int i = 0; i < normalCount; i++)
        {
            pos = StepMainPath(pos);
            var room = CreateRoom(RoomType.Normal, pos);
            if (room != null) path.Add(room);
        }

        pos = StepMainPath(pos);
        var bossRoom = CreateRoom(RoomType.Boss, pos);
        if (bossRoom != null) path.Add(bossRoom);

        return path;
    }

    // 다음 메인 경로 좌표: 오른쪽 or 아래 중 랜덤. 둘 다 막히면 대각 우회.
    private Vector2Int StepMainPath(Vector2Int from)
    {
        bool rightFirst = Random.value > 0.5f;
        var a = rightFirst ? new Vector2Int(1, 0) : new Vector2Int(0, -1);
        var b = rightFirst ? new Vector2Int(0, -1) : new Vector2Int(1, 0);

        if (!roomGrid.ContainsKey(from + a)) return from + a;
        if (!roomGrid.ContainsKey(from + b)) return from + b;
        return from + new Vector2Int(1, -1); // 대각 우회 (항상 비어있음)
    }

    // 메인 경로의 Normal 방에서 branchCount개 분기. Elite/Reward 교대 배치.
    private void BuildBranches(List<DungeonRoom> mainPath)
    {
        // Start(0)와 Boss(마지막) 제외한 인덱스를 셔플
        var candidates = new List<int>();
        for (int i = 1; i < mainPath.Count - 1; i++)
            candidates.Add(i);
        Shuffle(candidates);

        int created = 0;
        foreach (int idx in candidates)
        {
            if (created >= branchCount) break;
            if (mainPath[idx] == null) continue;

            var branchPos = FindBranchPos(mainPath[idx].gridPos);
            if (branchPos == null) continue;

            // 메인 경로 블로킹 방지: 분기 방향은 위/왼쪽 우선
            var type = (created % 2 == 0) ? RoomType.Elite : RoomType.Reward;
            if (CreateRoom(type, branchPos.Value) != null)
                created++;
        }
    }

    // 해당 격자 위치 주변에서 비어있는 분기 좌표 탐색. 없으면 null.
    // 위·왼쪽을 우선 시도해 메인 경로(오른쪽·아래)와의 충돌을 줄인다.
    private Vector2Int? FindBranchPos(Vector2Int origin)
    {
        var dirs = new[]
        {
            new Vector2Int( 0,  1),  // Up   (우선)
            new Vector2Int(-1,  0),  // Left (우선)
            new Vector2Int( 0, -1),  // Down
            new Vector2Int( 1,  0),  // Right
        };
        foreach (var d in dirs)
        {
            var pos = origin + d;
            if (!roomGrid.ContainsKey(pos)) return pos;
        }
        return null;
    }

    // 지정 타입의 방을 gridPos에 생성. roomGrid에 등록 후 DungeonRoom 반환.
    private DungeonRoom CreateRoom(RoomType type, Vector2Int gridPos)
    {
        var prefab = GetPrefab(type);
        if (prefab == null)
        {
            Debug.LogWarning($"[DungeonGenerator] '{type}' 프리팹 미설정. 방 생성 건너뜀.");
            return null;
        }

        var worldPos = new Vector3(gridPos.x * roomSpacing, gridPos.y * roomSpacing, 0f);
        var instance = Instantiate(prefab, worldPos, Quaternion.identity, transform);
        instance.gameObject.name = $"Room_{type}_{gridPos.x}_{gridPos.y}";

        var room = new DungeonRoom { template = instance, roomType = type, gridPos = gridPos };
        allRooms.Add(room);
        roomGrid[gridPos] = room;
        return room;
    }

    // 인접 격자(상하좌우) 방끼리 DungeonRoom.neighbors 리스트 연결
    private void LinkNeighbors()
    {
        var offsets = new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };
        foreach (var room in allRooms)
        {
            if (room == null) continue;
            foreach (var off in offsets)
            {
                if (roomGrid.TryGetValue(room.gridPos + off, out var neighbor) && neighbor != null)
                    if (!room.neighbors.Contains(neighbor))
                        room.neighbors.Add(neighbor);
            }
        }
    }

    // ── 유틸 ─────────────────────────────────────────────────────────────

    private RoomTemplate GetPrefab(RoomType type)
    {
        switch (type)
        {
            case RoomType.Normal:
                return (normalRoomPrefabs != null && normalRoomPrefabs.Length > 0)
                    ? normalRoomPrefabs[Random.Range(0, normalRoomPrefabs.Length)] : null;
            case RoomType.Elite:  return eliteRoomPrefab;
            case RoomType.Boss:   return bossRoomPrefab;
            case RoomType.Reward: return rewardRoomPrefab;
            case RoomType.Start:  return startRoomPrefab;
            default:              return null;
        }
    }

    private void ClearDungeon()
    {
        foreach (var r in allRooms)
            if (r?.template != null) Destroy(r.template.gameObject);
        allRooms.Clear();
        roomGrid.Clear();
        CurrentRoom = null;
        StartRoom = null;
    }

    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            T tmp = list[i]; list[i] = list[j]; list[j] = tmp;
        }
    }
}
