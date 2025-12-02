using UnityEngine;
using System.Collections.Generic;

public class GameProgress : MonoBehaviour
{
    public static GameProgress Instance;
    
    // Stats from previous levels
    public int starsCollected;
    public int totalStars;
    public float completionTime;
    public int envelopesFound;
    
    // Dialogue choices from Level 3
    public List<string> dialogueChoices = new List<string>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void RecordDialogueChoices(List<string> choices)
    {
        dialogueChoices = new List<string>(choices);
    }
}