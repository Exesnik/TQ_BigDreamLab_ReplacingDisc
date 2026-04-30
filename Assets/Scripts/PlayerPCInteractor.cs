using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPCInteractor : MonoBehaviour, IInteractor
{
    [SerializeField] 
    private float interactDistance = 100f;
    [SerializeField] 
    private LayerMask interactableLayer;

    private IInteractable currentInteractable;
    private IInteractable lastHovered;

    private InputSystem_Actions inputActions;
    private Camera mainCamera;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Attack.started += OnInteractStarted;
        inputActions.Player.Attack.canceled += OnInteractCanceled;
    }

    private void OnDisable()
    {
        inputActions.Player.Attack.started -= OnInteractStarted;
        inputActions.Player.Attack.canceled -= OnInteractCanceled;
        inputActions.Player.Disable();
    }

    private void FixedUpdate()
    {
        HandleRaycast();

        if (currentInteractable != null && inputActions.Player.Attack.IsPressed())
        {
            currentInteractable.OnInteractProcess(this);
        }
    }

    private void HandleRaycast()
    {
        if (mainCamera == null) return;

        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactableLayer))
        {
            var interactable = hit.collider.GetComponentInParent<IInteractable>();

            if (interactable != null && interactable.IsActiveForInteraction)
            {
                if (currentInteractable != interactable)
                {
                    lastHovered?.OnHoverExit(this);
                    currentInteractable = interactable;
                    currentInteractable.OnHoverEnter(this);
                    lastHovered = currentInteractable;
                }
                return;
            }
        }

        if (currentInteractable != null)
        {
            currentInteractable.OnHoverExit(this);
            currentInteractable = null;
            lastHovered = null;
        }
    }

    private void OnInteractStarted(InputAction.CallbackContext context)
    {
        currentInteractable?.OnInteractStart(this);
    }

    private void OnInteractCanceled(InputAction.CallbackContext context)
    {
        currentInteractable?.OnInteractEnd(this);
    }
}