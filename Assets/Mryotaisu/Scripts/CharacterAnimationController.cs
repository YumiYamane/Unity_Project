using UnityEngine;
using CharacterMovement;

public class CharacterAnimationController : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private CharacterMovementController _movementController;
    private bool _isInitialized;

    public void Initialize(CharacterMovementController movementController)
    {
        if (_isInitialized) return;

        _movementController = movementController;

        _movementController.Jumped += OnJumped;
        _movementController.Landed += OnLanded;

        _isInitialized = true;
    }

    private void Update()
    {
        if (!_isInitialized) return;

        Vector3 horizontalVelocity = _movementController.Velocity;
        horizontalVelocity.y = 0f;

        float speed = horizontalVelocity.magnitude;
        float normalizedSpeed = speed / _movementController.Settings.Speed;

        _animator.SetFloat("Speed", normalizedSpeed, 0.1f, Time.deltaTime);
        _animator.SetBool("IsGrounded", _movementController.IsGroundedThisFrame);
    }

    private void OnJumped()
    {
        _animator.SetTrigger("Jump");
        _animator.SetBool("IsGrounded", false);
    }

    private void OnLanded()
    {
        _animator.SetBool("IsGrounded", true);
    }

    private void OnDestroy()
    {
        if (_movementController == null) return;

        _movementController.Jumped -= OnJumped;
        _movementController.Landed -= OnLanded;
    }
}