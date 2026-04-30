using UnityEngine;
using UnityEngine.Events;

public class PressAndHoldStrategy : InteractionStrategy
{
    [Space]
    [SerializeField] 
    private float holdDuration = 2f;
    [SerializeField] 
    private bool resetOnRelease = true;

    [Space]
    [SerializeField] 
    private bool moveObject = false;
    [SerializeField] 
    private Transform objectToMove;
    [SerializeField] 
    private Transform startPoint;
    [SerializeField] 
    private Transform endPoint;

    [Space]
    public UnityEvent onProgressStarted;
    public UnityEvent onProgressCompleted;

    private float timer = 0f;
    private bool isHolding = false;
    private bool isCompleted = false;
    private bool hasStartedEventFired = false;

    private void Awake()
    {
        if (moveObject && objectToMove == null)
        {
            objectToMove = transform;
        }
    }

    private void Start()
    {
        if (moveObject && startPoint != null && objectToMove != null)
        {
            objectToMove.position = startPoint.position;
            objectToMove.rotation = startPoint.rotation;
        }
    }

    public override void HandleInteractStart(IInteractor interactor)
    {
        if (isCompleted) return;

        isHolding = true;

        if (!hasStartedEventFired)
        {
            hasStartedEventFired = true;
            onProgressStarted?.Invoke();
        }
    }

    public override void HandleInteractProcess(IInteractor interactor)
    {
        if (isCompleted || !isHolding) return;

        timer += Time.deltaTime;
        float progress = Mathf.Clamp01(timer / holdDuration);

        if (moveObject)
        {
            UpdateObjectPosition(progress);
        }
        if (timer >= holdDuration)
        {
            CompleteAction();
        }
    }

    public override void HandleInteractEnd(IInteractor interactor)
    {
        StopHolding();
    }

    public override void HandleHoverExit(IInteractor interactor)
    {
        StopHolding();
    }

    private void StopHolding()
    {
        if (isCompleted) return;

        isHolding = false;

        if (resetOnRelease && timer > 0)
        {
            timer = 0f;
            hasStartedEventFired = false; 

            if (moveObject)
            {
                UpdateObjectPosition(0f); 
            }
        }
    }

    private void UpdateObjectPosition(float progress)
    {
        if (startPoint == null || endPoint == null || objectToMove == null) return;

        objectToMove.position = Vector3.Lerp(startPoint.position, endPoint.position, progress);
        objectToMove.rotation = Quaternion.Slerp(startPoint.rotation, endPoint.rotation, progress);
    }

    private void CompleteAction()
    {
        isCompleted = true;
        isHolding = false;

        onProgressCompleted?.Invoke();

        Debug.Log($"PressAndHoldStrategy: Action Completed on {gameObject.name}!");
        OnActionCompleted?.Invoke();
    }
}