using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    public UnitStats myStats;

    [Header("Dash Info (Read Only)")]
    [SerializeField] private DashType dashType;
    [SerializeField] private float dashDistance;
    [SerializeField] private float dashDuration;
    [SerializeField] private GameObject dashEffectPrefab;
    [SerializeField] private GameObject dashSkillPrefab;
    [SerializeField] private CardData dashSkillData;

    public float CooldownRatio => Mathf.Clamp01(dashTimer / (myStats ? myStats.GetFinalDashCooldown() : 1f));

    private Rigidbody2D rb;
    private GameInput inputActions;
    private Vector2 moveInput;

    private bool isDashing = false;
    private float dashTimer = 0f;

    private int normalLayer;
    private int ghostLayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputActions = new GameInput();

        if (myStats == null) myStats = GetComponent<UnitStats>();

        normalLayer = LayerMask.NameToLayer("Player");
        ghostLayer = LayerMask.NameToLayer("PlayerGhost");
    }

    public void Initialize(CharacterData data)
    {
        this.dashType = data.dashType;
        this.dashDistance = data.dashDistance;
        this.dashDuration = data.dashDuration;
        this.dashEffectPrefab = data.dashEffectPrefab;
        this.dashSkillPrefab = data.dashSkillPrefab;
        this.dashSkillData = data.dashSkillData;
    }

    private void OnEnable()
    {
        if (inputActions != null)
        {
            inputActions.Player.Enable();
            inputActions.Player.Dash.performed += _ => TryDash();
        }
    }

    private void OnDisable()
    {
        if (inputActions != null) inputActions.Player.Disable();
    }

    private void Update()
    {
        if (inputActions != null)
            moveInput = inputActions.Player.Move.ReadValue<Vector2>();

        if (dashTimer > 0)
            dashTimer -= Time.deltaTime;

        RotateTowardsMovement();
    }

    private void FixedUpdate()
    {
        if (PlayerInputHandler.Instance == null) return;

        if (PlayerInputHandler.Instance.IsMovementLocked)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (isDashing) return;

        float currentSpeed = (myStats != null) ? myStats.GetFinalMoveSpeed() : 5f;
        rb.linearVelocity = moveInput * currentSpeed;
    }

    private void RotateTowardsMovement()
    {
        if (moveInput != Vector2.zero)
        {
            float angle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }
    }

    private void TryDash()
    {
        if (myStats == null) return;

        if (dashTimer <= 0 && !isDashing && moveInput != Vector2.zero)
            PerformDash();
    }

    private void PerformDash()
    {
        dashTimer = myStats.GetFinalDashCooldown();
        isDashing = true;

        if (dashEffectPrefab != null)
            Instantiate(dashEffectPrefab, transform.position, Quaternion.identity);

        switch (dashType)
        {
            case DashType.Roll: StartCoroutine(RollRoutine()); break;
            case DashType.Teleport: StartCoroutine(TeleportRoutine()); break;
            default: StartCoroutine(RollRoutine()); break;
        }
    }

    IEnumerator RollRoutine()
    {
        gameObject.layer = ghostLayer;
        float rollSpeed = dashDistance / dashDuration;
        Vector2 dashDir = moveInput.normalized;
        float timer = 0;
        while (timer < dashDuration)
        {
            timer += Time.deltaTime;
            rb.linearVelocity = dashDir * rollSpeed;
            yield return null;
        }
        rb.linearVelocity = Vector2.zero;
        gameObject.layer = normalLayer;
        isDashing = false;
        ExecuteDashSkill(transform.position);
    }

    IEnumerator TeleportRoutine()
    {
        gameObject.layer = ghostLayer;
        Vector2 dashDir = moveInput.normalized;
        Vector2 targetPos = rb.position + (dashDir * dashDistance);
        rb.MovePosition(targetPos);
        ExecuteDashSkill(targetPos);
        yield return new WaitForSeconds(dashDuration);
        gameObject.layer = normalLayer;
        isDashing = false;
    }

    public void SetDashSkill(GameObject prefab, CardData data = null)
    {
        dashSkillPrefab = prefab;
        dashSkillData = data;
    }

    private void ExecuteDashSkill(Vector2 spawnPos)
    {
        // Self 타입: 프리팹 없이 바로 버프/힐 적용
        if (dashSkillData != null && dashSkillData.targetType == TargetType.Self)
        {
            if (dashSkillData.buffTarget != BuffTarget.None)
                myStats.ApplyBuff(dashSkillData.buffTarget, dashSkillData.value, dashSkillData.duration, dashSkillData.isPermanent);
            else if (dashSkillData.value > 0)
                myStats.Heal(dashSkillData.value);
        }

        // Aura / InstantSkill: 프리팹 생성
        if (dashSkillPrefab == null) return;

        GameObject skillObj = Instantiate(dashSkillPrefab, spawnPos, Quaternion.identity);

        AuraController aura = skillObj.GetComponent<AuraController>();
        if (aura != null) { aura.Initialize(dashSkillData, myStats, null); return; }

        InstantSkill instant = skillObj.GetComponent<InstantSkill>();
        if (instant != null) { instant.Cast(myStats, spawnPos, dashSkillData); return; }

        DelayedSkill delayed = skillObj.GetComponent<DelayedSkill>();
        if (delayed != null) { delayed.Cast(myStats, spawnPos, dashSkillData); return; }
    }
}
