using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(InteractionStrategy))]
public class CarPart : MonoBehaviour, IInteractable
{
    private bool isActiveForInteraction;

    [Space]
    [SerializeField] 
    private bool toggleTrueCollidersOnStart = false;
    [SerializeField] 
    private bool toggleFalseCollidersOnComplete = false;

    public bool IsActiveForInteraction
    {
        get => isActiveForInteraction;
        set
        {
            isActiveForInteraction = value;

            if (isActiveForInteraction && toggleTrueCollidersOnStart)
                SetCollidersEnabled(true);

            if (!isActiveForInteraction && outline != null)
                outline.enabled = false;
        }
    }

    public Action<CarPart> OnPartCompleted;

    [Space]
    public UnityEvent onInteractionStarted;
    public UnityEvent onInteractionCompleted;

    [Space]
    public UnityEvent onHoverStarted;
    public UnityEvent onHoverEnded;

    private InteractionStrategy strategy;
    private Outline outline;

    private void Awake()
    {
        strategy = GetComponent<InteractionStrategy>();
        outline = GetComponent<Outline>();
        if (outline != null) outline.enabled = false;
    }

    private void OnEnable() => strategy.OnActionCompleted += HandleActionCompleted;
    private void OnDisable() => strategy.OnActionCompleted -= HandleActionCompleted;

    private void HandleActionCompleted()
    {
        if (toggleFalseCollidersOnComplete)
            SetCollidersEnabled(false);

        onInteractionCompleted?.Invoke();
        OnPartCompleted?.Invoke(this);
    }

    private void SetCollidersEnabled(bool enabled)
    {
        Collider[] colliders = GetComponentsInChildren<Collider>(true);
        foreach (var col in colliders)
        {
            col.enabled = enabled;
        }
    }

    public void OnHoverEnter(IInteractor interactor)
    {
        if (!IsActiveForInteraction) return;
        onHoverStarted?.Invoke();
        if (outline != null) outline.enabled = true;
        strategy.HandleHoverEnter(interactor);
    }

    public void OnHoverExit(IInteractor interactor)
    {
        onHoverEnded?.Invoke();
        if (outline != null) outline.enabled = false;
        if (!IsActiveForInteraction) return;
        strategy.HandleHoverExit(interactor);
    }

    public void OnInteractStart(IInteractor interactor)
    {
        if (IsActiveForInteraction)
        {
            onInteractionStarted?.Invoke();
            strategy.HandleInteractStart(interactor);
        }
    }

    public void OnInteractProcess(IInteractor interactor)
    {
        if (IsActiveForInteraction) strategy.HandleInteractProcess(interactor);
    }

    public void OnInteractEnd(IInteractor interactor)
    {
        if (IsActiveForInteraction) strategy.HandleInteractEnd(interactor);
    }
}