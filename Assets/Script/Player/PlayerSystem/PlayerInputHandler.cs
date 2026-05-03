using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public static PlayerInputHandler Instance;

    [Header("★ 필수 연결 (인스펙터 확인!)")]
    public Transform aoeCursor;     
    
    [Header("Visual Indicators")]
    public LineRenderer aimLine;    
    public Transform rangeCircle;   
    
    [Header("Settings")]
    [Range(0.5f, 3.0f)] 
    public float cursorScaleMultiplier = 1.0f; 

    [Header("References")]
    public UnitStats myStats;   
    public Transform playerTransform;

    // 프로퍼티들
    public Vector2 MousePosition { get; private set; }
    public Vector2 MouseWorldPos { get; private set; }
    public bool IsFiring { get; private set; }
    public bool IsHolding => IsFiring; 
    public bool IsMovementLocked { get; set; } = false; // 이동 금지 깃발

    // 키 입력 상태 확인용
    public bool IsQHeld => inputActions != null && inputActions.Player.Skill_Q.IsPressed();
    public bool IsEHeld => inputActions != null && inputActions.Player.Skill_E.IsPressed();
    public bool IsRHeld => inputActions != null && inputActions.Player.Skill_R.IsPressed();

    private GameInput inputActions;
    private Camera mainCamera;

    // 단발성 이벤트
    public event System.Action OnSkillQPressed;
    public event System.Action OnSkillEPressed;
    public event System.Action OnSkillRPressed;

    private void Awake()
    {
        // 싱글톤 안전장치
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 초기화
        if (inputActions == null) inputActions = new GameInput();
        mainCamera = Camera.main;

        if (playerTransform == null) playerTransform = transform;
        if (myStats == null) myStats = GetComponent<UnitStats>();
    }

    private void OnEnable()
    {
        // 안전장치: Awake보다 먼저 실행될 경우를 대비
        if (inputActions == null) inputActions = new GameInput();
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        if (inputActions != null) inputActions.Player.Disable();
    }

    private void Start()
    {
        HideIndicators();
        
        // 입력 이벤트 연결
        inputActions.Player.Fire.started += ctx => IsFiring = true;
        inputActions.Player.Fire.canceled += ctx => IsFiring = false;
        
        inputActions.Player.Skill_Q.performed += ctx => OnSkillQPressed?.Invoke();
        inputActions.Player.Skill_E.performed += ctx => OnSkillEPressed?.Invoke();
        inputActions.Player.Skill_R.performed += ctx => OnSkillRPressed?.Invoke();
    }

    private void Update()
    {
        if (Mouse.current != null)
        {
            MousePosition = Mouse.current.position.ReadValue();
            if (mainCamera != null)
            {
                MouseWorldPos = mainCamera.ScreenToWorldPoint(MousePosition);
            }
        }
    }

    public void ShowIndicators(CardData data, Vector2 targetPos)
    {
        if (data == null) return;
        if (aimLine != null) { aimLine.enabled = true; UpdateAimLine(targetPos); }
        if (rangeCircle != null) { rangeCircle.gameObject.SetActive(true); rangeCircle.localScale = Vector3.one * data.castRange * 2f; }
        if (aoeCursor != null)
        {
            aoeCursor.gameObject.SetActive(true);
            aoeCursor.position = targetPos;
            float finalRadius = (myStats != null) ? myStats.GetFinalAoeRadius(data.aoeRadius) : data.aoeRadius;
            float finalScale = finalRadius * 2f * cursorScaleMultiplier;
            aoeCursor.localScale = Vector3.one * finalScale;
        }
    }

    public void HideIndicators()
    {
        if (aimLine) aimLine.enabled = false;
        if (rangeCircle) rangeCircle.gameObject.SetActive(false);
        if (aoeCursor) aoeCursor.gameObject.SetActive(false);
    }

    public void UpdateAimLine(Vector2 targetPos)
    {
        if (aimLine && aimLine.enabled)
        {
            Vector2 startPos = playerTransform.position;
            aimLine.SetPosition(0, startPos);
            aimLine.SetPosition(1, targetPos);
        }
    }
}