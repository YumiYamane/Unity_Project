using UnityEngine;
using System.Collections.Generic;

public class GameProgress : MonoBehaviour
{
    public static GameProgress Instance;
    
    [Header("Level 1: Falling Stars")]
    public int starsCollected = 0;
    public int totalStars = 0;
    public float level1CompletionTime = 0f;
    
    [Header("Level 2: Place of Reunion")]
    public int envelopesFound = 0;
    public int totalEnvelopes = 0;
    public float level2CompletionTime = 0f;
    public bool musicPlayed = false; // Did player put stars in cauldron?
    
    [Header("Level 3: Luminous Maze")]
    public List<string> dialogueChoices = new List<string>();
    public float level3CompletionTime = 0f;
    public bool level3DialogueComplete = false;
    public bool level3MazeUnlocked = false;
    public int level3FinalPoints = 0;
    public float level3RemainingLife = 0f;
    
    [Header("Overall Stats")]
    public float totalGameTime = 0f;
    public System.DateTime gameStartTime;
    
    public bool allWheelsGreen = false;

    void Awake()
    {
        // Singleton pattern - only one instance exists
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persist across scenes
            gameStartTime = System.DateTime.Now;
            Debug.Log("GameProgress initialized");
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate
        }
    }
    
    void Update()
    {
        // Track total game time
        totalGameTime += Time.deltaTime;
    }
    
    // ============================================
    // LEVEL 1 METHODS
    // ============================================
    
    public void RecordLevel1Stats(int stars, int total, float time)
    {
        starsCollected = stars;
        totalStars = total;
        level1CompletionTime = time;
        
        Debug.Log($"Level 1 Stats Recorded: {stars}/{total} stars in {time:F1}s");
    }
    
    public void AddStar()
    {
        starsCollected++;
        Debug.Log($"Star collected! Total: {starsCollected}");
    }
    
    // ============================================
    // LEVEL 2 METHODS
    // ============================================
    
    public void RecordLevel2Stats(int envelopes, int total, float time, bool playedMusic = false)
    {
        envelopesFound = envelopes;
        totalEnvelopes = total;
        level2CompletionTime = time;
        musicPlayed = playedMusic;
        
        Debug.Log($"Level 2 Stats Recorded: {envelopes}/{total} envelopes in {time:F1}s");
    }
    
    public void AddEnvelope()
    {
        envelopesFound++;
        Debug.Log($"Envelope found! Total: {envelopesFound}");
    }
    
    public void SetMusicPlayed()
    {
        musicPlayed = true;
        Debug.Log("Music was played in the cauldron!");
    }
    
    // ============================================
    // LEVEL 3 METHODS
    // ============================================
    
    public void RecordDialogueChoices(List<string> choices)
    {
        dialogueChoices = new List<string>(choices); // Create a copy
        Debug.Log($"Recorded {dialogueChoices.Count} dialogue choices:");
        foreach (string choice in dialogueChoices)
        {
            Debug.Log($"  - {choice}");
        }
    }
    
    public void RecordLevel3Time(float time)
    {
        level3CompletionTime = time;
        Debug.Log($"Level 3 completed in {time:F1}s");
    }
    
    // ============================================
    // QUERY METHODS (for Final Scene)
    // ============================================
    
    public bool HasChoice(string choiceTag)
    {
        return dialogueChoices.Contains(choiceTag);
    }
    
    public float GetTotalPlayTime()
    {
        return level1CompletionTime + level2CompletionTime + level3CompletionTime;
    }
    
    public float GetStarCollectionPercentage()
    {
        if (totalStars == 0) return 0f;
        return ((float)starsCollected / totalStars) * 100f;
    }
    
    public float GetEnvelopeCollectionPercentage()
    {
        if (totalEnvelopes == 0) return 0f;
        return ((float)envelopesFound / totalEnvelopes) * 100f;
    }
    
    public string GetPlayerPersonality()
    {
        // Determine personality based on choices
        bool isDutyFocused = HasChoice("duty");
        bool isCurious = HasChoice("curiosity");
        bool isHopeful = HasChoice("hopeful");
        bool seeksWonder = HasChoice("wonder");
        bool seeksPeace = HasChoice("peaceful");
        
        if (isDutyFocused && isHopeful) return "Steadfast Messenger";
        if (isDutyFocused && seeksPeace) return "Noble Guardian";
        if (isDutyFocused && seeksWonder) return "Dedicated Explorer";
        if (isCurious && seeksWonder) return "Curious Soul";
        if (isCurious && isHopeful) return "Bright Seeker";
        if (isCurious && seeksPeace) return "Wise Wanderer";
        if (isHopeful) return "Hopeful Spirit";
        if (seeksWonder) return "Stargazer";
        if (seeksPeace) return "Peaceful Soul";
        
        return "Mysterious Traveler";
    }
    
    // ============================================
    // DEBUG / RESET METHODS
    // ============================================
    
    public void ResetProgress()
    {
        starsCollected = 0;
        totalStars = 0;
        level1CompletionTime = 0f;
        
        envelopesFound = 0;
        totalEnvelopes = 0;
        level2CompletionTime = 0f;
        musicPlayed = false;
        
        dialogueChoices.Clear();
        level3CompletionTime = 0f;
        level3DialogueComplete = false;
        level3MazeUnlocked = false;
        allWheelsGreen = false;
        
        totalGameTime = 0f;
        gameStartTime = System.DateTime.Now;
        
        Debug.Log("GameProgress reset!");
    }
    
    public void PrintFullStats()
    {
        Debug.Log("=== GAME PROGRESS STATS ===");
        Debug.Log($"Level 1: {starsCollected}/{totalStars} stars ({level1CompletionTime:F1}s)");
        Debug.Log($"Level 2: {envelopesFound}/{totalEnvelopes} envelopes ({level2CompletionTime:F1}s)");
        Debug.Log($"Level 3: {dialogueChoices.Count} choices made ({level3CompletionTime:F1}s)");
        Debug.Log($"Total Time: {totalGameTime:F1}s");
        Debug.Log($"Personality: {GetPlayerPersonality()}");
        Debug.Log("===========================");
    }
}