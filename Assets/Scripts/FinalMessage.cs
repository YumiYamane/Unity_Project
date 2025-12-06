using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class FinalMessage : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI messageText;
    public TextMeshProUGUI statsText;
    public GameObject messagePanel;
    public Button continueButton;
    
    [Header("Settings")]
    public float typingSpeed = 0.05f;
    public string mainMenuScene = "MainMenu"; // Optional
    public float level1TimeLimit = 180f; // Should match Level1Manager.levelTimeLimit
    public float level2ExpectedTime = 120f; // Expected time for Level 2 (adjust based on your level)
    
    private string fullMessage = "";
    
    void Start()
    {
        if (continueButton != null)
        {
            continueButton.gameObject.SetActive(false);
            continueButton.onClick.AddListener(OnContinue);
        }
        
        StartCoroutine(RevealMessage());
    }
    
    IEnumerator RevealMessage()
    {
        // Fade in panel
        CanvasGroup canvasGroup = messagePanel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = messagePanel.AddComponent<CanvasGroup>();
        
        canvasGroup.alpha = 0f;
        float elapsed = 0f;
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = elapsed;
            yield return null;
        }
        
        yield return new WaitForSeconds(0.5f);
        
        // Generate personalized message
        GeneratePersonalizedMessage();
        
        // Type out message
        messageText.text = "";
        foreach (char c in fullMessage)
        {
            messageText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        
        yield return new WaitForSeconds(0.5f);
        
        // Show stats
        DisplayStats();
        
        yield return new WaitForSeconds(0.5f);
        
        // Show continue button
        if (continueButton != null)
        {
            continueButton.gameObject.SetActive(true);
        }
    }
    
    void GeneratePersonalizedMessage()
    {
        if (GameProgress.Instance == null)
        {
            fullMessage = "Thank you for playing, dear messenger.\n\n" +
                         "Your journey through the stars has been unique and beautiful.";
            return;
        }
        
        var choices = GameProgress.Instance.dialogueChoices;
        
        // Analyze player's choices
        bool isDutyFocused = choices.Contains("duty");
        bool isCurious = choices.Contains("curiosity");
        bool isHopeful = choices.Contains("hopeful");
        bool seeksWonder = choices.Contains("wonder");
        bool seeksPeace = choices.Contains("peaceful");
        
        // Performance analysis - Level 1 (Stars)
        float level1Time = GameProgress.Instance.level1CompletionTime;
        float level1TimePercentage = (level1Time / level1TimeLimit) * 100f;
        
        // Performance analysis - Level 2 (Envelopes)
        float level2Time = GameProgress.Instance.level2CompletionTime;
        float level2TimePercentage = (level2Time / level2ExpectedTime) * 100f;
        
        // Build personalized message
        string greeting = "Dear ";
        string personality = "";
        string level1Journey = "";
        string level2Journey = "";
        string closing = "";
        
        // Determine personality based on choices
        if (isDutyFocused && isHopeful)
        {
            greeting += "steadfast messenger";
            personality = "Your unwavering sense of duty, combined with your hope for the future, " +
                         "makes you a beacon of light in the darkness. ";
        }
        else if (isDutyFocused && seeksPeace)
        {
            greeting += "noble guardian";
            personality = "You walk the path of duty with a peaceful heart. " +
                         "This balance of purpose and tranquility is rare and precious. ";
        }
        else if (isDutyFocused && seeksWonder)
        {
            greeting += "dedicated explorer";
            personality = "Though duty guides your steps, wonder fills your eyes. " +
                         "This harmony makes your journey truly special. ";
        }
        else if (isCurious && seeksWonder)
        {
            greeting += "curious soul";
            personality = "Your thirst for understanding and appreciation of beauty " +
                         "illuminate every path you walk. The universe reveals itself to those who seek. ";
        }
        else if (isCurious && isHopeful)
        {
            greeting += "bright seeker";
            personality = "Curiosity drives you forward, hope lifts you upward. " +
                         "Together, they make you unstoppable. ";
        }
        else if (isCurious && seeksPeace)
        {
            greeting += "wise wanderer";
            personality = "You seek knowledge, yet you know when to be still. " +
                         "This wisdom will guide you through any storm. ";
        }
        else if (isHopeful)
        {
            greeting += "hopeful spirit";
            personality = "Hope shines from within you like a star that never fades. " +
                         "In darkness, you are the light. ";
        }
        else if (seeksWonder)
        {
            greeting += "stargazer";
            personality = "You see beauty where others see emptiness. " +
                         "The universe is richer for your wonder. ";
        }
        else if (seeksPeace)
        {
            greeting += "peaceful soul";
            personality = "In the silence between the stars, you found what many seek their whole lives: peace. ";
        }
        else
        {
            greeting += "mysterious traveler";
            personality = "Your path is uniquely your own, written in starlight and shadow. ";
        }
        
        // Level 1: Comment on star collection speed
        if (level1TimePercentage <= 40f) // Very fast
        {
            level1Journey = "You moved through the night with remarkable speed, " +
                          "gathering every star before the first hint of dawn. ";
        }
        else if (level1TimePercentage <= 60f) // Fast
        {
            level1Journey = "You collected the stars with confident efficiency, " +
                          "never rushing yet never hesitating. ";
        }
        else if (level1TimePercentage <= 80f) // Moderate
        {
            level1Journey = "You took your time gathering each star with care, " +
                          "savoring the darkness before dawn's arrival. ";
        }
        else if (level1TimePercentage < 100f) // Close call
        {
            level1Journey = "You raced against the breaking dawn, gathering the final stars " +
                          "just as the first light touched the horizon. ";
        }
        else // Edge case
        {
            level1Journey = "Against all odds, you gathered every star, " +
                          "defying time itself in your quest. ";
        }
        
        // Level 2: Comment on envelope search approach
        if (level2TimePercentage <= 50f) // Very thorough and fast
        {
            level2Journey = "In the Place of Reunion, you swiftly uncovered every hidden message, " +
                          "your keen eye missing nothing. ";
        }
        else if (level2TimePercentage <= 80f) // Steady exploration
        {
            level2Journey = "You explored the Place of Reunion with measured steps, " +
                          "finding each envelope through careful observation. ";
        }
        else if (level2TimePercentage <= 120f) // Thoughtful search
        {
            level2Journey = "You searched the Place of Reunion with patience and attention, " +
                          "taking time to understand each message you discovered. ";
        }
        else // Thorough and deliberate
        {
            level2Journey = "You left no corner unexplored in the Place of Reunion, " +
                          "your thoroughness revealing every secret it held. ";
        }
        
        // Combine journey assessments
        string combinedJourney = level1Journey + level2Journey;
        
        // Add note about the cauldron if music was played
        if (GameProgress.Instance.musicPlayed)
        {
            combinedJourney += "When you placed the stars into the cauldron, " +
                             "its ancient song awakened—a melody that still echoes through eternity. ";
        }
        
        // Overall assessment based on combined performance
        string overallNote = GetOverallAssessment(level1TimePercentage, level2TimePercentage);
        
        // Closing
        closing = "\n\n" + overallNote + 
                 "\n\nThe stars you gathered live within me now, Hikari. " +
                 "Through you, I was born. Through you, this message reached its destination.\n\n" +
                 "Thank you, messenger. May your light never dim.";
        
        // Combine all parts
        fullMessage = greeting + ",\n\n" + personality + combinedJourney + closing;
    }
    
    string GetOverallAssessment(float level1Percentage, float level2Percentage)
    {
        float averagePerformance = (level1Percentage + level2Percentage) / 2f;
        
        if (averagePerformance <= 50f) // Exceptional speed
        {
            return "Your journey was swift as starlight, decisive as the rising sun. " +
                   "Such clarity of purpose is rare and precious.";
        }
        else if (averagePerformance <= 75f) // Balanced approach
        {
            return "You balanced speed with mindfulness, action with reflection. " +
                   "This harmony defines true wisdom.";
        }
        else if (averagePerformance <= 100f) // Thorough and patient
        {
            return "You embraced the journey itself, knowing that some things " +
                   "cannot be rushed. Patience is its own form of courage.";
        }
        else // Extremely thorough
        {
            return "You explored every possibility, leaving nothing to chance. " +
                   "Such dedication speaks to the depth of your commitment.";
        }
    }
    
    void DisplayStats()
    {
        if (GameProgress.Instance == null)
        {
            statsText.text = "Journey Complete";
            return;
        }
        
        string stats = "━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
        
        // Level 1 stats
        stats += $"Stars Collected: {GameProgress.Instance.starsCollected} / {GameProgress.Instance.totalStars}\n";
        
        int l1Minutes = Mathf.FloorToInt(GameProgress.Instance.level1CompletionTime / 60f);
        int l1Seconds = Mathf.FloorToInt(GameProgress.Instance.level1CompletionTime % 60f);
        stats += $"Star Collection Time: {l1Minutes}m {l1Seconds}s\n";
        
        stats += "\n";
        
        // Level 2 stats
        stats += $"Envelopes Found: {GameProgress.Instance.envelopesFound} / {GameProgress.Instance.totalEnvelopes}\n";
        
        int l2Minutes = Mathf.FloorToInt(GameProgress.Instance.level2CompletionTime / 60f);
        int l2Seconds = Mathf.FloorToInt(GameProgress.Instance.level2CompletionTime % 60f);
        stats += $"Envelope Search Time: {l2Minutes}m {l2Seconds}s\n";
        
        stats += "\n";
        
        // Total time
        float totalTime = GameProgress.Instance.level1CompletionTime + 
                         GameProgress.Instance.level2CompletionTime;
        int minutes = Mathf.FloorToInt(totalTime / 60f);
        int seconds = Mathf.FloorToInt(totalTime % 60f);
        stats += $"Total Journey Time: {minutes}m {seconds}s\n";
        
        stats += "━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
        
        statsText.text = stats;
    }
    
    void OnContinue()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
        
        // SceneManager.LoadScene(mainMenuScene);
    }
}