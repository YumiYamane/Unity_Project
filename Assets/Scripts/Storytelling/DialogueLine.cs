using System;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    public enum Speaker
    {
        Narrator,
        Hikari,
        Ko
    }

    [Tooltip("Who is speaking this line.")]
    public Speaker speaker = Speaker.Narrator;

    [TextArea(2, 6)]
    [Tooltip("The text displayed on screen.")]
    public string text;

    [Tooltip("Seconds to wait after this line finishes before showing the next.")]
    [Range(0f, 4f)]
    public float pauseAfter = 1.2f;

    [Tooltip("Override typewriter speed for this line (chars/sec). 0 = use global default.")]
    [Range(0f, 120f)]
    public float typewriterSpeedOverride = 0f;
}
