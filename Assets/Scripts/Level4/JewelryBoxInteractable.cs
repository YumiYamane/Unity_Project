using UnityEngine;

public class JewelryBoxInteractable : MonoBehaviour
{
    [SerializeField] private InteractableComponent interactable;
    private JewelryBox jewelryBox;

    private void Awake()
    {
        jewelryBox = GetComponent<JewelryBox>();
    }

    private void OnEnable()
    {
        interactable.OnInteract.AddListener(OnInteracted);
    }

    private void OnDisable()
    {
        interactable.OnInteract.RemoveListener(OnInteracted);
    }

    private void OnInteracted(IInteractor interactor)
    {
        Debug.Log("Jewelry box interacted!");
        
        if (interactor is not PlayerInteractor playerInteractor)
                    return;
                    
        playerInteractor.OpenJewelryBox(this);

        if (jewelryBox != null)
        {
            jewelryBox.OpenJewelryBox();
        }
    }
}