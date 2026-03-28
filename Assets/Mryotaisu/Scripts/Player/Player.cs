using UnityEngine;
using CharacterMovement;

public class Player : MonoBehaviour
{
    [SerializeField] private PlayerSettings _settings;
        
    public CharacterMovementController Movement { get; private set; }
    public CharacterAnimationController Animation { get; private set; }
    public PlayerInteractor Interactor { get; private set; }
    public PlayerInput Input { get; private set; }

    private void Awake()
    {
        Movement = GetComponent<CharacterMovementController>();
        Animation = GetComponent<CharacterAnimationController>();
        Interactor = GetComponentInChildren<PlayerInteractor>();
        Input = GetComponent<PlayerInput>();
        
        Movement.Initialize(_settings.MovementSettings);
        Animation.Initialize(Movement);
        Input.Initialize(
            _settings.InputSettings, 
            Movement, 
            Interactor
        );
    }
}
