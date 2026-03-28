using System;
using Utils;
using UnityEngine;

namespace CharacterMovement
{
    public class GroundBuffer : IDisposable
    {
        private CharacterController _controller;
        private readonly Timer _timer;
        private bool _wasGroundedLastFrame;

        public bool IsGrounded => _controller.isGrounded || _timer.IsRunning;
        public bool IsGroundedThisFrame => _controller.isGrounded;
        
        public GroundBuffer(CharacterController controller, float bufferedTime)
        {
            _controller = controller;
            _timer = new Timer(new TimerSettings { Time = bufferedTime });
        }

        public void Update()
        {
            if (_controller.isGrounded && _timer.IsRunning)
                _timer.Stop();
            if (!_controller.isGrounded && _wasGroundedLastFrame && !_timer.IsRunning)
                _timer.Start();

            _wasGroundedLastFrame = _controller.isGrounded;
        }
        
        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}