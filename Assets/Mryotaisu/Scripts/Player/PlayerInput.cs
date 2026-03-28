using UnityEngine;
using UnityEngine.InputSystem;
using Utils;
using CharacterMovement;

public class PlayerInput : MonoBehaviour
{
    private InputSettings _settings;
    private InputSystem_Actions _inputActions;
    private CharacterMovementController _movementController;
    private PlayerInteractor _interactor;
    private BufferedInputAction _jumpBuffer;
    private bool _isInitialized; 
    
    public void Initialize(
        InputSettings settings,
        CharacterMovementController movementController,
        PlayerInteractor interactor
    )
    {
        if (_isInitialized) return;

        _settings = settings;
        _movementController = movementController;
        _interactor = interactor;
        
        _inputActions = new InputSystem_Actions();
        _inputActions.Enable();
        _jumpBuffer = new BufferedInputAction(_inputActions.Player.Jump, _settings.JumpBufferTime);

        _inputActions.Player.Move.performed += OnMovePerformed;
        _inputActions.Player.Move.canceled += OnMovePerformed;
        
        _inputActions.Player.Look.performed += OnLookPerformed;
        _inputActions.Player.Look.canceled += OnLookPerformed;

        _inputActions.Player.Interact.performed += OnInteractPerformed;

        _isInitialized = true;
    }

    private void OnInteractPerformed(InputAction.CallbackContext _)
    {
        _interactor.Interact();
    }

    private void Update()
    {
        if (!_isInitialized) return;

        if (_jumpBuffer.IsPerformed && _movementController.IsAbleToJump)
        {
            _movementController.Jump();
            _jumpBuffer.ResetTimer();
        }
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        _movementController.SetMoveInput(context.ReadValue<Vector2>());
    }

    private void OnLookPerformed(InputAction.CallbackContext context)
    {
        _movementController.SetLookInput(context.ReadValue<Vector2>());
    }

    private void OnDestroy()
    {
        _inputActions.Dispose();
    }
}
