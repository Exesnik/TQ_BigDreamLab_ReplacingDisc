using System;
using UnityEngine;

public abstract class InteractionStrategy : MonoBehaviour
{
    public Action OnActionCompleted;
    public virtual void HandleHoverEnter(IInteractor interactor) { }
    public virtual void HandleHoverExit(IInteractor interactor) { }
    public virtual void HandleInteractStart(IInteractor interactor) { }
    public virtual void HandleInteractProcess(IInteractor interactor) { }
    public virtual void HandleInteractEnd(IInteractor interactor) { }
}