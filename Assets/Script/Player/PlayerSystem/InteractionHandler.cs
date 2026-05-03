using UnityEngine;
using UnityEngine.InputSystem;



public class InteractionHandler : MonoBehaviour
{
    [Header("Settings")]
    public float interactRange = 2f;
    public LayerMask interactableLayer;

    [Header("UI")]
    public InteractionPromptUI promptUI;

    private IInteractable currentTarget;
    private GameInput inputActions;

    private void Awake()
    {
        inputActions = new GameInput();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    private void Update()
    {
        DetectInteractable();

        if (currentTarget != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            currentTarget.Interact();
        }
    }

    private void DetectInteractable()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange, interactableLayer);

        IInteractable closest = null;
        float closestDist = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            IInteractable interactable = hit.GetComponent<IInteractable>();
            if (interactable == null) continue;

            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = interactable;
            }
        }

        if (closest != null)
        {
            currentTarget = closest;
            if (promptUI != null) promptUI.Show(currentTarget.GetPromptText());
        }
        else
        {
            currentTarget = null;
            if (promptUI != null) promptUI.Hide();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}
