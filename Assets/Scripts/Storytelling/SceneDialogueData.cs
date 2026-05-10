using UnityEngine;

[CreateAssetMenu(fileName = "SceneDialogue", menuName = "Hikari/Scene Dialogue Data")]
public class SceneDialogueData : ScriptableObject
{
    [Tooltip("Human-readable label — for the Inspector only.")]
    public string sceneName;

    [Tooltip("Ordered list of narration / dialogue lines for this scene's intro.")]
    public DialogueLine[] lines;
}
