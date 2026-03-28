using System;
using UnityEngine;

namespace Utils
{
    public struct TimerSettings
    {
        public float Time;
        public bool Loop;
        public bool StartImmediately;
        public bool IsUnscaled;
    }

    public class Timer: IDisposable
    {
        private TimerSettings _settings;
        private float _time;
        private bool _isRunning;
        private UpdateProvider _updateProvider;

        public bool IsRunning => _isRunning;

        public event Action OnTimeout = () => { };
        public event Action OnTick = () => { };
        
        public Timer(TimerSettings settings)
        {
            _settings = settings;
            _updateProvider = UpdateProvider.Instance;
            
            if (_settings.StartImmediately)
                Start();
        }

        public void Start()
        {
            if (_isRunning)
                throw new Exception("Timer is already running");
            _updateProvider.OnUpdate += Update;
            _isRunning = true;
        }

        public void Pause()
        {
            if (!_isRunning)
                throw new Exception("Timer is not running");
            _updateProvider.OnUpdate -= Update;
            _isRunning = false;
        }

        public void Stop()
        {
            if (!_isRunning)
                throw new Exception("Timer is not running");
            _updateProvider.OnUpdate -= Update;
            _time = 0;
            _isRunning = false;
        }

        public void Restart()
        {
            if (_isRunning) Stop();
            Start();
        }

        private void Update()
        {
            _time += _settings.IsUnscaled ? Time.unscaledDeltaTime : Time.deltaTime;
            OnTick.Invoke();
            if (_time < _settings.Time)
                return;
            
            OnTimeout.Invoke();

            if (_settings.Loop)
                _time = 0;
            else
            {
                _time = 0;
                _isRunning = false;
                _updateProvider.OnUpdate -= Update;
            }
        }

        public void Dispose()
        {
            _updateProvider.OnUpdate -= Update;
        }
    }
}