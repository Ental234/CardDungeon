using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 던전 전체 방 목록을 미니맵으로 표시하는 UI.
// DungeonGenerator.OnRoomEntered 구독 → 방 진입 시 자동 갱신.
// RoomManager.OnRoomCleared 구독 → 방 클리어 시 색상 갱신.
public class MinimapUI : MonoBehaviour
{
    [Header("References")]
    public DungeonGenerator dungeonGenerator;
    public RoomManager      roomManager;
    [Tooltip("방 아이콘과 연결선이 생성될 부모 Transform")]
    public RectTransform    roomContainer;

    [Header("Layout")]
    [Tooltip("미니맵 상의 격자 한 칸 크기 (픽셀)")]
    public float cellSize = 30f;
    [Tooltip("방 아이콘 정사각형 크기 (픽셀)")]
    public float iconSize = 12f;

    [Header("Colors")]
    public Color colorUnvisited = new Color(0.2f, 0.2f, 0.2f, 0.15f);
    public Color colorVisited   = new Color(1.0f, 1.0f, 1.0f, 0.90f);
    public Color colorCurrent   = new Color(1.0f, 0.9f, 0.0f, 1.00f);
    public Color colorBoss      = new Color(1.0f, 0.2f, 0.2f, 1.00f);
    public Color colorReward    = new Color(0.2f, 1.0f, 0.2f, 1.00f);
    public Color colorLine      = new Color(0.6f, 0.6f, 0.6f, 0.35f);

    private readonly Dictionary<DungeonRoom, Image> roomIcons    = new Dictionary<DungeonRoom, Image>();
    private readonly HashSet<DungeonRoom>           visitedRooms = new HashSet<DungeonRoom>();
    private DungeonRoom currentRoom;
    private Sprite      pixelSprite;

    // ── 초기화 ───────────────────────────────────────────────────────────

    private void Awake()
    {
        // Awake에서 구독 → DungeonGenerator.Start()보다 먼저 실행되더라도 이벤트를 놓치지 않음
        if (dungeonGenerator != null)
            dungeonGenerator.OnRoomEntered += OnRoomEntered;
        if (roomManager != null)
            roomManager.OnRoomCleared += RefreshColors;
    }

    private void Start()
    {
        pixelSprite = CreatePixelSprite();

        // DungeonGenerator가 이미 Start()에서 던전을 생성했을 경우 직접 빌드
        if (dungeonGenerator != null
            && dungeonGenerator.AllRooms != null
            && dungeonGenerator.AllRooms.Count > 0
            && roomIcons.Count == 0)
        {
            currentRoom = dungeonGenerator.CurrentRoom;
            if (currentRoom != null) visitedRooms.Add(currentRoom);
            RebuildMinimap();
        }
    }

    private void OnDestroy()
    {
        if (dungeonGenerator != null) dungeonGenerator.OnRoomEntered -= OnRoomEntered;
        if (roomManager     != null) roomManager.OnRoomCleared       -= RefreshColors;
    }

    // ── 이벤트 핸들러 ────────────────────────────────────────────────────

    private void OnRoomEntered(DungeonRoom room)
    {
        currentRoom = room;
        visitedRooms.Add(room);

        if (roomIcons.Count == 0)
            RebuildMinimap();
        else
            RefreshColors();
    }

    // ── 미니맵 빌드 ──────────────────────────────────────────────────────

    private void RebuildMinimap()
    {
        if (roomContainer == null) return;

        foreach (Transform child in roomContainer)
            Destroy(child.gameObject);
        roomIcons.Clear();

        var rooms = dungeonGenerator?.AllRooms;
        if (rooms == null || rooms.Count == 0) return;

        // 격자 범위 → 중앙값 계산
        int minX = int.MaxValue, maxX = int.MinValue;
        int minY = int.MaxValue, maxY = int.MinValue;
        foreach (var r in rooms)
        {
            if (r == null) continue;
            if (r.gridPos.x < minX) minX = r.gridPos.x;
            if (r.gridPos.x > maxX) maxX = r.gridPos.x;
            if (r.gridPos.y < minY) minY = r.gridPos.y;
            if (r.gridPos.y > maxY) maxY = r.gridPos.y;
        }
        float cx = (minX + maxX) * 0.5f;
        float cy = (minY + maxY) * 0.5f;

        // 연결선 먼저 (아이콘 뒤에 렌더링)
        var drawn = new HashSet<(int, int)>(); // (a.GetHashCode, b.GetHashCode) 쌍
        foreach (var room in rooms)
        {
            if (room == null) continue;
            foreach (var nb in room.neighbors)
            {
                if (nb == null) continue;
                int keyA = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(room);
                int keyB = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(nb);
                var key = (Mathf.Min(keyA, keyB), Mathf.Max(keyA, keyB));
                if (drawn.Contains(key)) continue;
                drawn.Add(key);

                DrawLine(GridToLocal(room.gridPos, cx, cy),
                         GridToLocal(nb.gridPos,   cx, cy));
            }
        }

        // 방 아이콘 생성
        foreach (var room in rooms)
        {
            if (room != null)
                CreateRoomIcon(room, GridToLocal(room.gridPos, cx, cy));
        }

        RefreshColors();
    }

    private void CreateRoomIcon(DungeonRoom room, Vector2 pos)
    {
        var go = new GameObject($"Room_{room.gridPos.x}_{room.gridPos.y}");
        go.transform.SetParent(roomContainer, false);

        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0.5f, 0.5f);
        rt.anchorMax        = new Vector2(0.5f, 0.5f);
        rt.pivot            = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta        = new Vector2(iconSize, iconSize);

        var img    = go.AddComponent<Image>();
        img.sprite = pixelSprite;
        img.color  = colorUnvisited;

        roomIcons[room] = img;
    }

    private void DrawLine(Vector2 from, Vector2 to)
    {
        var go = new GameObject("Line");
        go.transform.SetParent(roomContainer, false);
        go.transform.SetAsFirstSibling(); // 아이콘 뒤로

        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot     = new Vector2(0f, 0.5f); // 왼쪽 끝 기준으로 회전

        var img    = go.AddComponent<Image>();
        img.sprite = pixelSprite;
        img.color  = colorLine;

        Vector2 dir   = to - from;
        float   dist  = dir.magnitude;
        float   angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        rt.anchoredPosition = from;
        rt.sizeDelta        = new Vector2(dist, 2f);
        rt.localRotation    = Quaternion.Euler(0f, 0f, angle);
    }

    // ── 색상 갱신 ────────────────────────────────────────────────────────

    private void RefreshColors()
    {
        foreach (var kvp in roomIcons)
        {
            var room = kvp.Key;
            var img  = kvp.Value;
            if (img == null) continue;

            if (room == currentRoom)
                img.color = colorCurrent;
            else if (visitedRooms.Contains(room))
                img.color = GetVisitedColor(room.roomType);
            else
                img.color = colorUnvisited;
        }
    }

    private Color GetVisitedColor(RoomType type)
    {
        switch (type)
        {
            case RoomType.Boss:   return colorBoss;
            case RoomType.Reward: return colorReward;
            default:              return colorVisited;
        }
    }

    // ── 유틸 ─────────────────────────────────────────────────────────────

    private Vector2 GridToLocal(Vector2Int gridPos, float cx, float cy)
        => new Vector2((gridPos.x - cx) * cellSize, (gridPos.y - cy) * cellSize);

    // Point 필터 1×1 흰색 텍스처 Sprite — 픽셀아트 느낌의 sharp edge 렌더링
    private static Sprite CreatePixelSprite()
    {
        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode   = TextureWrapMode.Clamp;
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }
}
