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
            ApplyForce(Vector3.up * _settings.JumpStrength * strengthMultiplier, false, true);
            Jumped.Invoke();
            _jumpCount++;
        }

        public void SetMoveInput(Vector2 input)
        {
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
            ApplyAcceleration();
            AccumulateInertia();
            AccumulateGravity();
            Move();
            Look();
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
            if (_inputVector != Vector2.zero)
            {
                float factor = 1 - (_groundBuffer.IsGroundedThisFrame
                    ? _settings.GroundAccelerationFactor
                    : _settings.AerialAccelerationFactor);
                _moveVector = Vector3.Lerp(
                    _moveVector,
                    _inputVector.X0Z() * (_settings.Speed * _speedMultiplier),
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
                    _inputVector.X0Z() * (_settings.Speed * _speedMultiplier),
                    1 - Mathf.Pow(factor, 60 * Time.deltaTime)
                );
                if (_moveVector.sqrMagnitude < 0.005f) _moveVector = Vector2.zero;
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

            if (_velocity != Vector3.zero)
                _characterController.Move(_characterController.transform.rotation * _velocity * Time.deltaTime);
        }

        private void Look()
        {
            _characterController.transform.Rotate(Vector3.up, _settings.TurnSpeed * _lookVector.x, Space.Self);
            
            if (_head)
            {
                _head.Rotate(Vector3.right, _settings.TurnSpeed * -_lookVector.y, Space.Self);
                ClampHeadRotation();
            }
        }

        private void ClampHeadRotation()
        {
            var cameraAngle = Vector3.SignedAngle(_characterController.transform.forward,
                _head.forward,
                _characterController.transform.right
            );
            if (cameraAngle > 90)
                _head.localRotation = Quaternion.LookRotation(
                    Vector3.down,
                    Vector3.forward
                );
            else if (cameraAngle < -90)
                _head.localRotation = Quaternion.LookRotation(
                    Vector3.up,
                    Vector3.back
                );
        }

        private void OnDestroy()
        {
            _groundBuffer?.Dispose();
        }
    }
}