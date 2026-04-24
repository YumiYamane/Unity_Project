using System;
using Utils;
using UnityEngine;

namespace CharacterMovement
{
    public class CharacterMovementController : MonoBehaviour
    {
        [SerializeField] private Transform _head;
        [SerializeField] private CharacterController _characterController;

        public event Action Jumped = () => { };
        public event Action Landed = () => { };

        public bool IsAbleToJump => IsGrounded && _jumpCount == 0;
        public bool IsGroundedThisFrame => _groundBuffer.IsGroundedThisFrame;
        public bool IsGrounded => _groundBuffer.IsGrounded;
        public Vector2 InputVector => _inputVector;
        public MovementSettings Settings => _settings;
        public Vector3 Velocity => _velocity;
        
        private MovementSettings _settings;
        private Vector2 _inputVector;
        private float _gravityMultiplier = 1f;
        private float _speedMultiplier = 1f;
        private GroundBuffer _groundBuffer;

        private Vector3 _moveVector;
        private Vector3 _inertiaVector;
        private Vector2 _lookVector;
        private Vector3 _velocity;
        private bool _isGroundBuffered;
        private int _jumpCount;
        private bool _lastNearGround;
        private bool _wasGroundedLastFrame;
        private bool _isInitialized;
        
        public bool movementLocked = false;
        private CharacterController controller;
        private Vector3 moveDirection = Vector3.zero;
        
        // Wind
        private Vector3 _windDir = Vector3.zero;
        private float _windStrength = 0f;

        public void Initialize(MovementSettings settings)
        {
            _settings = settings;
            _groundBuffer = new GroundBuffer(_characterController, _settings.CoyoteTime);
            _isInitialized = true;
        }

        public void ApplyForce(Vector3 force, bool overwriteHorizontal = false, bool overwriteVertical = false)
        {
            if (overwriteHorizontal)
            {
                _inertiaVector.x = force.x;
                _inertiaVector.z = force.z;
            }
            else
            {
                _inertiaVector.x += force.x;
                _inertiaVector.z += force.z;
            }

            if (overwriteVertical)
                _inertiaVector.y = force.y;
            else
                _inertiaVector.y += force.y;
        }

        public void MultiplySpeedBy(float amount)
        {
            _speedMultiplier *= amount;
            if (Mathf.Abs(_speedMultiplier - 1) < 0.001f)
                _speedMultiplier = 1;
        }

        public void Jump(float strengthMultiplier = 1)
        {
            if (movementLocked) return;
            
            ApplyForce(Vector3.up * _settings.JumpStrength * strengthMultiplier, false, true);
            Jumped.Invoke();
            _jumpCount++;
        }

        public void SetMoveInput(Vector2 input)
        {
            if (movementLocked)
            {
                _inputVector = Vector2.zero;
                return;
            }
            _inputVector = input;
        }

        public void SetLookInput(Vector2 input)
        {
            _lookVector = input;
        }

        private void Update()
        {
            if (!_isInitialized) return;

            _groundBuffer.Update();
            
            if (movementLocked)
            {
                _inputVector = Vector2.zero;
                _lookVector = Vector2.zero;
                _moveVector = Vector3.zero;
                _inertiaVector = Vector3.zero; 
                _velocity = Vector3.zero;
                _jumpCount = 0;
                return;
            }
            
            ApplyAcceleration();
            AccumulateInertia();
            AccumulateGravity();
            Move();
        }

        private void FixedUpdate()
        {
            if (!_isInitialized) return;
            CheckLanding();
        }

        private void CheckLanding()
        {
            var origin = _characterController.transform.position
                         + Vector3.up * (_characterController.skinWidth + _characterController.radius);
            Ray ray = new Ray(origin, Vector3.down);
            var isNearGround = Physics.SphereCast(
                ray,
                _characterController.radius + _characterController.skinWidth,
                _characterController.skinWidth + 0.2f
            );

            if (!_lastNearGround && isNearGround && _inertiaVector.y < -0.01f)
                Landed.Invoke();
            _lastNearGround = isNearGround;
        }

        private void ApplyAcceleration()
        {
            if (Camera.main == null)
                return;

            Vector3 camForward = Camera.main.transform.forward;
            Vector3 camRight = Camera.main.transform.right;

            camForward.y = 0;
            camRight.y = 0;

            camForward.Normalize();
            camRight.Normalize();

            Vector3 inputDirection = (camForward * _inputVector.y + camRight * _inputVector.x).normalized;

            if (_inputVector != Vector2.zero)
            {
                float factor = 1 - (_groundBuffer.IsGroundedThisFrame
                    ? _settings.GroundAccelerationFactor
                    : _settings.AerialAccelerationFactor);

                _moveVector = Vector3.Lerp(
                    _moveVector,
                    inputDirection * (_settings.Speed * _speedMultiplier),
                    1 - Mathf.Pow(factor, 60 * Time.deltaTime)
                );
            }
            else
            {
                float factor = 1 - (_groundBuffer.IsGroundedThisFrame
                    ? _settings.GroundDecelerationFactor
                    : _settings.AerialDecelerationFactor);

                _moveVector = Vector3.Lerp(
                    _moveVector,
                    Vector3.zero,
                    1 - Mathf.Pow(factor, 60 * Time.deltaTime)
                );

                if (_moveVector.sqrMagnitude < 0.005f)
                    _moveVector = Vector3.zero;
            }
        }

        private void AccumulateInertia()
        {
            Vector3 horizontalInertia = _inertiaVector;
            horizontalInertia.y = 0;
            horizontalInertia = Vector3.ClampMagnitude(horizontalInertia + _moveVector, horizontalInertia.magnitude);

            float factor = 1 - (IsGroundedThisFrame
                ? _settings.GroundDecelerationFactor
                : _settings.AerialDecelerationFactor);
            horizontalInertia = Vector3.Lerp(
                horizontalInertia,
                Vector3.zero,
                1 - Mathf.Pow(factor, 60 * Time.deltaTime)
            );
            if (horizontalInertia.sqrMagnitude < 0.005f) horizontalInertia = Vector3.zero;

            _inertiaVector.x = horizontalInertia.x;
            _inertiaVector.z = horizontalInertia.z;
        }

        private void AccumulateGravity()
        {
            _inertiaVector.y += Physics.gravity.y * _settings.GravityScale * _gravityMultiplier * Time.deltaTime;

            if (IsGroundedThisFrame)
            {
                _inertiaVector.y = Mathf.Max(_inertiaVector.y, -0.01f);
                if (!_wasGroundedLastFrame) _jumpCount = 0;
            }

            _wasGroundedLastFrame = IsGroundedThisFrame;
        }

        private void Move()
        {
            _velocity = _moveVector + _inertiaVector;

            // Rotate toward intended movement direction, not wind-deflected direction
            Vector3 horizontalMove = _moveVector;
            horizontalMove.y = 0;

            if (horizontalMove.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(horizontalMove);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    _settings.TurnSpeed * Time.deltaTime
                );
            }

            if (_velocity != Vector3.zero)
                _characterController.Move(_velocity * Time.deltaTime);

            // Apply wind directly, same as gravity — bypasses inertia damping
            if (_windStrength > 0.1f)
            {
                Vector3 windEffect = _windDir.normalized * _windStrength;
                windEffect.y = 0;
                _characterController.Move(windEffect * Time.deltaTime);
            }
        }

        public void EnterWind(Vector3 dir, float strength)
        {
            _windDir = dir;
            _windStrength = strength;
        }

        public void ExitWind()
        {
            _windDir = Vector3.zero;
            _windStrength = 0f;
        }
        
        public void TeleportTo(Vector3 targetPosition)
        {
            if (controller == null)
                controller = GetComponent<CharacterController>();

            moveDirection = Vector3.zero;

            controller.enabled = false;
            transform.position = targetPosition;
            controller.enabled = true;
        }

        private void OnDestroy()
        {
            _groundBuffer?.Dispose();
        }
    }
}