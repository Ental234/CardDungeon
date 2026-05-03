using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 플레이어가 DoorPoint에 근접하면 방 전환을 수행하는 싱글톤.
// 전환 순서: 입력 잠금 → 페이드 아웃 → 플레이어 텔레포트 + 카메라 스냅 → 방 진입 통보 → 페이드 인 → 잠금 해제
public class RoomTransition : MonoBehaviour
{
    public static RoomTransition Instance;

    [Header("Fade")]
    [Tooltip("전체 화면 검정 Image. Canvas 최상단에 배치.")]
    public Image fadePanel;
    public float fadeDuration = 0.3f;

    [Header("Transition")]
    [Tooltip("DoorPoint와 플레이어 사이 이 거리 이하면 전환 트리거 (유니티 유닛)")]
    public float doorTriggerRadius = 1.5f;
    [Tooltip("진입 DoorPoint에서 방 안쪽으로 배치할 거리 (유니티 유닛)")]
    public float entryOffset = 2f;

    [Header("References")]
    [Tooltip("미설정 시 Start()에서 Camera.main으로 자동 검색")]
    public CameraController cameraController;

    private bool          isTransitioning;
    private Transform     playerTransform;
    private DungeonRoom   currentRoom;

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

        if (cameraController == null)
            cameraController = Camera.main?.GetComponent<CameraController>();

        if (fadePanel != null)
        {
            var c = fadePanel.color;
            fadePanel.color = new Color(c.r, c.g, c.b, 0f);
        }

        // DungeonGenerator 구독. Start() 실행 전에 이미 방이 설정됐을 경우 직접 반영.
        if (DungeonGenerator.Instance != null)
        {
            DungeonGenerator.Instance.OnRoomEntered += OnRoomChanged;
            if (DungeonGenerator.Instance.CurrentRoom != null)
                OnRoomChanged(DungeonGenerator.Instance.CurrentRoom);
        }
    }

    private void OnDestroy()
    {
        if (DungeonGenerator.Instance != null)
            DungeonGenerator.Instance.OnRoomEntered -= OnRoomChanged;
    }

    // ── 방 진입 이벤트 수신 ───────────────────────────────────────────────

    private void OnRoomChanged(DungeonRoom room)
    {
        currentRoom = room;
        if (cameraController == null || room?.template == null) return;
        cameraController.SetRoomBounds(
            room.template.transform.position,
            room.template.roomWidth,
            room.template.roomHeight
        );
    }

    // ── 감지 ─────────────────────────────────────────────────────────────

    private void Update()
    {
        if (isTransitioning || playerTransform == null || currentRoom?.template?.doorPoints == null) return;

        foreach (var door in currentRoom.template.doorPoints)
        {
            if (door == null) continue;
            if (Vector2.Distance(playerTransform.position, door.position) > doorTriggerRadius) continue;

            var neighbor = FindNeighbor(currentRoom, door);
            if (neighbor == null) continue; // 연결된 방 없는 문 (막힌 문) → 무시

            StartCoroutine(TransitionRoutine(neighbor));
            break;
        }
    }

    // ── 전환 코루틴 ──────────────────────────────────────────────────────

    private IEnumerator TransitionRoutine(DungeonRoom nextRoom)
    {
        isTransitioning = true;

        // 1. 입력 잠금
        if (PlayerInputHandler.Instance != null)
            PlayerInputHandler.Instance.IsMovementLocked = true;

        // 2. 페이드 아웃 (0 → 1)
        yield return StartCoroutine(FadeRoutine(0f, 1f, fadeDuration));

        // 3. 플레이어를 다음 방 입구로 텔레포트
        playerTransform.position = CalcEntryPosition(nextRoom, currentRoom);

        // 4. 카메라 즉시 스냅 (화면이 가려진 동안)
        if (cameraController != null && nextRoom.template != null)
        {
            var snapPos = nextRoom.template.transform.position;
            snapPos.z = cameraController.transform.position.z;
            cameraController.SnapTo(snapPos);
            cameraController.ClearOverride();
        }

        // 5. 방 전환 통보 (적 스폰, OnRoomEnter 등)
        DungeonGenerator.Instance?.EnterRoom(nextRoom);

        // 6. 페이드 인 (1 → 0)
        yield return StartCoroutine(FadeRoutine(1f, 0f, fadeDuration));

        // 7. 입력 잠금 해제
        if (PlayerInputHandler.Instance != null)
            PlayerInputHandler.Instance.IsMovementLocked = false;

        isTransitioning = false;
    }

    // ── 위치 계산 ─────────────────────────────────────────────────────────

    // 다음 방의 입장 DoorPoint에서 entryOffset만큼 방 안쪽 위치를 반환.
    private Vector3 CalcEntryPosition(DungeonRoom nextRoom, DungeonRoom fromRoom)
    {
        // entryDir: 다음 방 기준으로 "들어오는 방향" (fromRoom이 있는 쪽)
        var entryDir = new Vector2(
            fromRoom.gridPos.x - nextRoom.gridPos.x,
            fromRoom.gridPos.y - nextRoom.gridPos.y
        ).normalized;

        if (nextRoom.template?.doorPoints != null)
        {
            foreach (var door in nextRoom.template.doorPoints)
            {
                if (door == null) continue;
                var localDir = ((Vector2)door.localPosition).normalized;
                if (Vector2.Dot(localDir, entryDir) > 0.7f)
                    return door.position - (Vector3)(entryDir * entryOffset);
            }
        }

        return nextRoom.template?.transform.position ?? Vector3.zero;
    }

    // 문의 local 방향과 일치하는 이웃 방 반환. 연결된 이웃이 없으면 null.
    private DungeonRoom FindNeighbor(DungeonRoom room, Transform door)
    {
        var localDir = ((Vector2)door.localPosition).normalized;
        foreach (var neighbor in room.neighbors)
        {
            var delta = new Vector2(
                neighbor.gridPos.x - room.gridPos.x,
                neighbor.gridPos.y - room.gridPos.y
            ).normalized;
            if (Vector2.Dot(localDir, delta) > 0.7f) return neighbor;
        }
        return null;
    }

    // ── 페이드 코루틴 ─────────────────────────────────────────────────────

    private IEnumerator FadeRoutine(float from, float to, float duration)
    {
        if (fadePanel == null) yield break;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; // timeScale=0에서도 동작
            float t = Mathf.Clamp01(elapsed / duration);
            var c = fadePanel.color;
            fadePanel.color = new Color(c.r, c.g, c.b, Mathf.Lerp(from, to, t));
            yield return null;
        }

        var fc = fadePanel.color;
        fadePanel.color = new Color(fc.r, fc.g, fc.b, to);
    }
}
