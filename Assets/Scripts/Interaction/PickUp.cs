using UnityEngine;

public class PickUp : MonoBehaviour
{
    [SerializeField] private InteractableComponent _interactable;
    [SerializeField] private AudioClip _collectSound;
    [SerializeField] private AudioSource _audioSource;
    
    private BloomingLight _light;
    private Envelope _envelope;
    
    private void Awake()
    {
        _light = GetComponent<BloomingLight>();
        _envelope = GetComponent<Envelope>();

        if (_audioSource == null)
            _audioSource = GetComponent<AudioSource>();

        if (_light == null && _envelope == null)
            Debug.LogWarning("No BloomingLight or Envelope found on " + gameObject.name);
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
        if (interactor is not PlayerInteractor playerInteractor)
            return;
        
        _interactable.enabled = false;

        if (_audioSource != null && _collectSound != null)
            _audioSource.PlayOneShot(_collectSound);

        if (_envelope != null)
            playerInteractor.PickUp(this, () => _envelope.Collect());
        else
        {
            playerInteractor.PickUp(this);
            _light?.Dig();
        }
    }
    
    public void ResetPickUp()
    {
        _interactable.enabled = true;
        var envelope = GetComponent<Envelope>();
        if (envelope != null)
            envelope.ResetEnvelope(); 
            
        transform.SetParent(null);
        gameObject.SetActive(false); 
    }
}