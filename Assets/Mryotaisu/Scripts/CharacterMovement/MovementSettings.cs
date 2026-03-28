using System;
using UnityEngine;

namespace CharacterMovement
{
    [Serializable]
    public class MovementSettings
    {
        [field:SerializeField]
        public float Speed { get; private set; }
        
        [field:SerializeField]
        public float TurnSpeed { get; private set; }
        
        [field:SerializeField]
        public float SprintMultiplier { get; private set; }
        
        [field:SerializeField, Range(0, 1)]
        public float GroundAccelerationFactor { get; private set; }
        
        [field:SerializeField, Range(0, 1)]
        public float GroundDecelerationFactor { get; private set; }
        
        [field:SerializeField, Range(0, 1)]
        public float AerialAccelerationFactor { get; private set; }
        
        [field:SerializeField, Range(0, 1)]
        public float AerialDecelerationFactor { get; private set; }

        [field: SerializeField] 
        public float GravityScale { get; private set; } = 1;
        
        [field:SerializeField]
        public float JumpStrength { get; private set; }
        
        [field:SerializeField, Range(0, 0.5f)]
        public float CoyoteTime { get; private set; }
    }
}