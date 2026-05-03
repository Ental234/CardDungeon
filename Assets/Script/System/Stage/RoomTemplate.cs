using UnityEngine;

// 방 프리팹에 부착하는 레이아웃 컴포넌트.
// RoomData(ScriptableObject)가 "어떤 적을 스폰하나"를 정의한다면,
// RoomTemplate은 "어디서 스폰하고, 문은 어디 있나"를 정의한다.
public class RoomTemplate : MonoBehaviour
{
    [Header("Room Identity")]
    public RoomType roomType = RoomType.Normal;

    [Header("Layout")]
    [Tooltip("방 가로 크기 (유니티 유닛, 기본 20)")]
    public float roomWidth = 20f;
    [Tooltip("방 세로 크기 (유니티 유닛, 기본 12)")]
    public float roomHeight = 12f;

    [Header("Door Points")]
    [Tooltip("상하좌우 문 위치 Transform. 배치 기준: Up=(0,6), Down=(0,-6), Left=(-10,0), Right=(10,0)")]
    public Transform[] doorPoints;

    [Header("Enemy Spawn Points")]
    [Tooltip("적 스폰 위치. RoomManager는 spawnPoints가 비어있을 때 여기서 위치를 가져온다.")]
    public Transform[] enemySpawnPoints;

    [Header("Room Data (선택)")]
    [Tooltip("이 방의 적 스폰 테이블. 설정 시 DungeonGenerator가 RoomManager에 자동 전달.")]
    public RoomData roomData;

    [Header("Boundary Walls")]
    [Tooltip("Awake 시 경계 벽 BoxCollider2D를 코드로 자동 생성")]
    public bool createBoundaryWalls = true;
    [Tooltip("문 개구부 폭 (유니티 유닛)")]
    public float doorGap = 2f;
    [Tooltip("생성할 벽 두께")]
    public float wallThickness = 0.5f;

    protected virtual void Awake()
    {
        if (createBoundaryWalls)
            SetupBoundaryWalls();
    }

    // RoomManager가 이 방을 활성화할 때 호출. 하위 클래스에서 오버라이드.
    public virtual void OnRoomEnter() { }

    // RoomManager가 다음 방으로 전환 직전 호출. 하위 클래스에서 오버라이드.
    public virtual void OnRoomExit() { }

    // enemySpawnPoints 중 랜덤 위치 반환. 없으면 null.
    public Transform GetRandomSpawnPoint()
    {
        if (enemySpawnPoints == null || enemySpawnPoints.Length == 0) return null;
        return enemySpawnPoints[Random.Range(0, enemySpawnPoints.Length)];
    }

    private void SetupBoundaryWalls()
    {
        float hw = roomWidth * 0.5f;
        float hh = roomHeight * 0.5f;
        float hg = doorGap * 0.5f;
        float wt = wallThickness;

        bool up    = HasDoorToward(Vector2.up);
        bool down  = HasDoorToward(Vector2.down);
        bool left  = HasDoorToward(Vector2.left);
        bool right = HasDoorToward(Vector2.right);

        BuildHWall("Top",  hh, hw, hg, wt, up);
        BuildHWall("Bot", -hh, hw, hg, wt, down);
        BuildVWall("Left",  -hw, hh, hg, wt, left);
        BuildVWall("Right",  hw, hh, hg, wt, right);
    }

    // 수평 벽 (상/하): hasDoor이면 중앙에 doorGap 개구부를 남긴 2분할 생성
    private void BuildHWall(string side, float y, float hw, float hg, float wt, bool hasDoor)
    {
        if (hasDoor)
        {
            AddWall($"Wall_{side}L", new Vector2(-(hw + hg) * 0.5f, y), new Vector2(hw - hg, wt));
            AddWall($"Wall_{side}R", new Vector2( (hw + hg) * 0.5f, y), new Vector2(hw - hg, wt));
        }
        else
        {
            AddWall($"Wall_{side}", new Vector2(0f, y), new Vector2(hw * 2f, wt));
        }
    }

    // 수직 벽 (좌/우): hasDoor이면 중앙에 doorGap 개구부를 남긴 2분할 생성
    private void BuildVWall(string side, float x, float hh, float hg, float wt, bool hasDoor)
    {
        if (hasDoor)
        {
            AddWall($"Wall_{side}B", new Vector2(x, -(hh + hg) * 0.5f), new Vector2(wt, hh - hg));
            AddWall($"Wall_{side}T", new Vector2(x,  (hh + hg) * 0.5f), new Vector2(wt, hh - hg));
        }
        else
        {
            AddWall($"Wall_{side}", new Vector2(x, 0f), new Vector2(wt, hh * 2f));
        }
    }

    private void AddWall(string wallName, Vector2 localPos, Vector2 size)
    {
        var wall = new GameObject(wallName);
        wall.transform.SetParent(transform, false);
        wall.transform.localPosition = localPos;
        wall.AddComponent<BoxCollider2D>().size = size;
    }

    // doorPoints 중 지정 방향을 향하는 게 있는지 확인 (dot > 0.7 ≈ ±45도 이내)
    private bool HasDoorToward(Vector2 dir)
    {
        if (doorPoints == null) return false;
        foreach (var dp in doorPoints)
        {
            if (dp == null) continue;
            Vector2 local = dp.localPosition;
            if (local.sqrMagnitude < 0.01f) continue;
            if (Vector2.Dot(local.normalized, dir) > 0.7f) return true;
        }
        return false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.2f, 0.8f, 0.2f, 0.15f);
        Gizmos.DrawCube(transform.position, new Vector3(roomWidth, roomHeight, 0.1f));
        Gizmos.color = new Color(0.2f, 0.8f, 0.2f, 0.9f);
        Gizmos.DrawWireCube(transform.position, new Vector3(roomWidth, roomHeight, 0.1f));
    }
}
