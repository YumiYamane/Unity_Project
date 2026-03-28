using UnityEngine;
using CharacterMovement;

[CreateAssetMenu(fileName = "Player Settings", menuName = "Custom/Player Settings")]
public class PlayerSettings : ScriptableObject
{
    [field:SerializeField]
    public MovementSettings MovementSettings { get; private set; }
        
    [field:SerializeField]
    public InputSettings InputSettings { get; private set; }
}
