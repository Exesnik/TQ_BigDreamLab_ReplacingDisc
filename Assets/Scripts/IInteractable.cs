public interface IInteractable
{
    bool IsActiveForInteraction { get; set; } 
    void OnHoverEnter(IInteractor interactor); 
    void OnHoverExit(IInteractor interactor);  
    void OnInteractStart(IInteractor interactor);
    void OnInteractProcess(IInteractor interactor); 
    void OnInteractEnd(IInteractor interactor);
}