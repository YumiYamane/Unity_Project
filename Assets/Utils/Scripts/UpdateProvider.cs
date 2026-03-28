using System;
using UnityEngine;

namespace Utils
{
    public class UpdateProvider : MonoBehaviour
    {
        public static UpdateProvider Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject(nameof(UpdateProvider), typeof(UpdateProvider));
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }
        private static UpdateProvider _instance;
        
        public event Action OnUpdate;
        public event Action OnFixedUpdate;
        public event Action OnLateUpdate;

        private void Awake()
        {
            if (_instance != null)
                Destroy(this);
            _instance = this;
        }

        private void Update() => OnUpdate?.Invoke();
        private void FixedUpdate() => OnFixedUpdate?.Invoke();
        private void LateUpdate() => OnLateUpdate?.Invoke();
    }
}