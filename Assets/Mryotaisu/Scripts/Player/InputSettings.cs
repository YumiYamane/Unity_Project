using UnityEngine;
using System;

[Serializable] 
public class InputSettings
{
    [field:SerializeField]
    public float JumpBufferTime { get; private set; }
}
