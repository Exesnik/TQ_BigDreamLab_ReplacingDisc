using UnityEngine;
using UnityEngine.Events; // Не забудьте подключить

public class HoldAndScrollStrategy : InteractionStrategy
{
    [Space]
    [SerializeField] 
    private Transform objectToMove;
    [SerializeField]
    private Transform startPoint;
    [SerializeField] 
    private Transform endPoint;

    [Space]
    [SerializeField] 
    private float scrollSensitivity = 0.01f;
    [SerializeField] 
    private bool allowReverse = true; 
    [SerializeField] 
    private float requiredScrollDirection = 1f;

    private InputSystem_Actions inputActions;
    private float progress = 0f;
    private bool isHolding = false;
    private bool isCompleted = false;
    private bool hasStarted = false; 

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        if (objectToMove == null) objectToMove = transform;
    }

    private void OnEnable() => inputActions.Player.Enable();
    private void OnDisable() => inputActions.Player.Disable();

    public override void HandleInteractStart(IInteractor interactor)
    {
        if (isCompleted) return;
        isHolding = true;
    }

    public override void HandleInteractProcess(IInteractor interactor)
    {
        if (isCompleted || !isHolding) return;

        float scrollValue = inputActions.Player.Scroll.ReadValue<Vector2>().y;

        if (Mathf.Abs(scrollValue) > 0.1f)
        {
            float direction = (requiredScrollDirection > 0) ? 1f : -1f;

            if (allowReverse)
            {
                float delta = (scrollValue * direction) > 0 ? scrollSensitivity : -scrollSensitivity;
                progress += Mathf.Abs(scrollValue) * delta;
            }
            else
            {
                if ((requiredScrollDirection > 0 && scrollValue < 0) ||
                    (requiredScrollDirection < 0 && scrollValue > 0)) return;

                progress += Mathf.Abs(scrollValue) * scrollSensitivity;
            }

            float oldProgress = progress;
            progress = Mathf.Clamp01(progress);

            if (!hasStarted && progress > 0.01f)
            {
                hasStarted = true;
            }

            UpdateObjectPosition();

            if (progress >= 1f && oldProgress >= 1f)
            {
                CompleteAction();
            }
        }
    }

    public override void HandleInteractEnd(IInteractor interactor) => isHolding = false;

    public override void HandleHoverExit(IInteractor interactor) => isHolding = false;

    private void UpdateObjectPosition()
    {
        if (startPoint == null || endPoint == null) return;
        objectToMove.position = Vector3.Lerp(startPoint.position, endPoint.position, progress);
        objectToMove.rotation = Quaternion.Slerp(startPoint.rotation, endPoint.rotation, progress);
    }

    private void CompleteAction()
    {
        isCompleted = true;
        isHolding = false;

        Debug.Log($"HoldAndScrollStrategy: Action Completed on {gameObject.name}!");
        OnActionCompleted?.Invoke();
    }
}