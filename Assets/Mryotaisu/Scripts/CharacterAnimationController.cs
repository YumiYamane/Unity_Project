using UnityEngine;
using CharacterMovement;

public class CharacterAnimationController : MonoBehaviour
{
    [SerializeField] private Animator _animator;
        
    private CharacterMovementController _movementController;
    private bool _isInitialized;

    private Vector2 _smoothedInput;

    public void Initialize(CharacterMovementController movementController)
    {
        if (_isInitialized) return;
            
        _movementController = movementController;
        _isInitialized = true;
    }

    private void Update()
    {
        if (!_isInitialized) return;
            
        _smoothedInput = Vector2.Lerp(_smoothedInput, _movementController.InputVector, 0.1f);
            
        _animator.SetFloat("Horizontal", _smoothedInput.x);
        _animator.SetFloat("Vertical", _smoothedInput.y);
    }
}
