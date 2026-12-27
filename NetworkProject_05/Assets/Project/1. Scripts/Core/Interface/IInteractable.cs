public interface IInteractable
{
    public void Interact(IInteractor interactor);
    public void Release(IInteractor interactor);
    public void OnHoverStarted(IInteractor interactor);
    public void OnHoverFinished(IInteractor interactor);
}
