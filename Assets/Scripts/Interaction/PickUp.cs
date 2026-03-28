using UnityEngine;

public class PickUp : MonoBehaviour
{
    [SerializeField] private InteractableComponent _interactable;
    private BloomingLight _light;
    
    private void Awake()
    {
        _light = GetComponent<BloomingLight>();
        if (_light == null)
            Debug.LogWarning("No BloomingLight found on " + gameObject.name);
    }

    private void OnEnable()
    {
        _interactable.OnInteract.AddListener(OnInteracted);
    }
        
    private void OnDisable()
    {
        _interactable.OnInteract.RemoveListener(OnInteracted);
    }

    private void OnInteracted(IInteractor interactor)
    {
        Debug.Log("Interaction works");
            
        if (interactor is not PlayerInteractor playerInteractor)
            return;
            
        playerInteractor.PickUp(this);
        _light.Dig();
    }
}
