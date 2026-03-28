using System;
using UnityEngine.InputSystem;

namespace Utils
{
    public class BufferedInputAction : IDisposable
    {
        private readonly InputAction _inputAction;
        private readonly Timer _timer;
        
        private float _bufferTime;

        public bool IsPerformed => _timer.IsRunning;

        public event Action<InputAction.CallbackContext> performed = _ => { };

        public BufferedInputAction(InputAction inputAction, float bufferTime)
        {
            _inputAction = inputAction;
            _bufferTime = bufferTime;
            _timer = new Timer(new TimerSettings { Time = _bufferTime });

            _inputAction.performed += OnPerformed;
        }

        public void ResetTimer()
        {
            _timer.Stop();
        }

        private void OnPerformed(InputAction.CallbackContext context)
        {
            performed?.Invoke(context);
            
            if (_timer.IsRunning) _timer.Stop();
            _timer.Start();
        }

        ~BufferedInputAction()
        {
            _inputAction.performed -= OnPerformed;
        }

        public void Dispose()
        {
            _timer.Dispose();
        }
    }
}