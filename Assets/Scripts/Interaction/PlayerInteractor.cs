using DG.Tweening;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerInteractor : MonoBehaviour, IInteractor
{
    [SerializeField] private TwoBoneIKConstraint _handIK;
    [SerializeField] private Transform _pocket;
        
    private IInteractable _currentPriorityInteractable;

    public void Interact()
    {
        _currentPriorityInteractable?.Interact(this);
    }

    public void PickUp(PickUp pickUp, System.Action onComplete = null)
    {
        _handIK.weight = 1;
        
        Vector3 originalPosition = pickUp.transform.position;
        Quaternion originalRotation = pickUp.transform.rotation;
        Transform originalParent = pickUp.transform.parent;
    
        _handIK.data.target.DOMove(pickUp.transform.position, 0.5f)
            .SetEase(Ease.OutCubic)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                pickUp.transform.SetParent(_handIK.data.tip);
                pickUp.transform.SetPositionAndRotation(
                    _handIK.data.tip.position, 
                    _handIK.data.tip.rotation
                );
                
                var pocketLocalPos = _handIK.transform.InverseTransformPoint(_pocket.position);
                _handIK.data.target.DOLocalMove(pocketLocalPos, 0.5f)
                    .SetEase(Ease.OutCubic)
                    .SetUpdate(true)
                    .OnComplete(() =>
                    {
                        onComplete?.Invoke();
                        
                        if (pickUp.GetComponent<Envelope>() == null)
                        {
                            Destroy(pickUp.gameObject);
                        }
                        else
                        {
                            pickUp.transform.SetParent(originalParent);
                            pickUp.transform.SetPositionAndRotation(originalPosition, originalRotation);
                            pickUp.gameObject.SetActive(false);
                        }
                        
                        _handIK.weight = 0;
                    });
            });
    }
    
    public void PlayPickUpAnimation(Vector3 targetPosition)
    {
        Debug.Log("PlayPickUpAnimation called at " + targetPosition);
        _handIK.weight = 1;

        _handIK.data.target.DOMove(targetPosition, 0.3f)
            .SetEase(Ease.OutCubic)
            .OnComplete(() =>
            {
                var pocketLocalPos = _handIK.transform.InverseTransformPoint(_pocket.position);
                _handIK.data.target.DOLocalMove(pocketLocalPos, 0.3f)
                    .SetEase(Ease.OutCubic)
                    .OnComplete(() =>
                    {
                        _handIK.weight = 0;
                    });
            });
    }
    
    public void OpenJewelryBox(JewelryBoxInteractable jewelryBox)
    {
        _handIK.weight = 1;

        _handIK.data.target.DOMove(jewelryBox.transform.position, 0.5f)
            .SetEase(Ease.OutCubic)
            .OnComplete(() =>
            {
                _handIK.data.target.DOMove(
                        _handIK.data.tip.position, 0.3f)
                    .SetEase(Ease.OutCubic)
                    .OnComplete(() =>
                    {
                        _handIK.weight = 0;
                    });
            });
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out IInteractable interactable)) 
            return;
            
        _currentPriorityInteractable = interactable;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent(out IInteractable interactable)) 
            return;
            
        if (_currentPriorityInteractable == interactable)
            _currentPriorityInteractable = null;
    }
}
