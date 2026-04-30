using UnityEngine;

public class ClickToCompleteStrategy : InteractionStrategy
{
    public override void HandleInteractStart(IInteractor interactor)
    {
        Debug.Log("Action Completed by Click!");
        OnActionCompleted?.Invoke();
    }
}