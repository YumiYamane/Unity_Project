using UnityEngine;
using UnityEngine.Events;

public class InteractableComponent: MonoBehaviour, IInteractable
{
    public UnityEvent<IInteractor> OnInteract;
            
    public void Interact(IInteractor interactor)
    {
        OnInteract.Invoke(interactor);
    }
}
