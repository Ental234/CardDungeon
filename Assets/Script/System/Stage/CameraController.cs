using UnityEngine;

// 현재 방 중앙을 기준으로 플레이어를 부드럽게 추적하고, 방 경계 밖으로 나가지 않도록 클램프.
// RoomTransition이 SetRoomBounds / SnapTo를 호출해 방 전환을 처리한다.
public class CameraController : MonoBehaviour
{
    [Header("Tracking")]
    [Tooltip("추적 대상. 미설정 시 Start()에서 'Player' 태그로 자동 검색.")]
    public Transform target;
    [Tooltip("카메라가 목표를 따라가는 부드러움. 높을수록 빠르게 추적.")]
    public float smoothSpeed = 5f;

    private Camera cam;

    // 방 경계 클램프 (RoomTransition이 주입)
    private Vector3 roomCenter;
    private float   roomWidth  = 99999f;
    private float   roomHeight = 99999f;

    // 오버라이드 목표 (전환 중 사용)
    private Vector3 overrideTarget;
    private bool    usingOverride;

    // ─────────────────────────────────────────────────────────────────────

    private void Awake() => cam = GetComponent<Camera>();

    private void Start()
    {
        if (target == null)
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) target = playerObj.transform;
        }
    }

    private void LateUpdate()
    {
        Vector3 desired;
        if (usingOverride)
            desired = overrideTarget;
        else if (target != null)
            desired = target.position;
        else
            return;

        desired.z = transform.position.z;
        desired   = ClampToBounds(desired);

        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
    }

    // ── 공개 API (RoomTransition에서 호출) ───────────────────────────────

    // 방 경계 클램프 범위 갱신. 방 진입 시 호출.
    public void SetRoomBounds(Vector3 center, float width, float height)
    {
        roomCenter = center;
        roomWidth  = width;
        roomHeight = height;
    }

    // 오버라이드 목표 설정. LateUpdate가 이 위치를 향해 Lerp한다.
    public void SetTarget(Vector3 pos)
    {
        overrideTarget = pos;
        usingOverride  = true;
    }

    // 오버라이드 해제 → 다시 플레이어 추적.
    public void ClearOverride() => usingOverride = false;

    // 카메라를 즉시 해당 위치로 스냅 (페이드 중 비가시 상태에서 호출).
    public void SnapTo(Vector3 pos)
    {
        pos.z              = transform.position.z;
        transform.position = ClampToBounds(pos);
    }

    // ── 내부 ─────────────────────────────────────────────────────────────

    private Vector3 ClampToBounds(Vector3 pos)
    {
        if (cam == null) return pos;

        float camH = cam.orthographicSize;
        float camW = camH * cam.aspect;

        float minX = roomCenter.x - roomWidth  * 0.5f + camW;
        float maxX = roomCenter.x + roomWidth  * 0.5f - camW;
        float minY = roomCenter.y - roomHeight * 0.5f + camH;
        float maxY = roomCenter.y + roomHeight * 0.5f - camH;

        // 방이 카메라 뷰보다 작으면 중앙 고정, 아니면 클램프
        float x = (minX < maxX) ? Mathf.Clamp(pos.x, minX, maxX) : roomCenter.x;
        float y = (minY < maxY) ? Mathf.Clamp(pos.y, minY, maxY) : roomCenter.y;
        return new Vector3(x, y, pos.z);
    }

    private void OnDrawGizmos()
    {
        if (cam == null) return;
        float h = cam.orthographicSize, w = h * cam.aspect;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, new Vector3(w * 2f, h * 2f, 0f));
    }
}
