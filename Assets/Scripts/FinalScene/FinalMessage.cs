using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class FinalMessage : MonoBehaviour
{
    [Header("Page 1 - Message")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI messageText;
    public Button continueButton1;
    
    [Header("Page 2 - Stats")]
    public TextMeshProUGUI statsTitle;
    public TextMeshProUGUI statsText;
    public Button continueButton2;
    
    [Header("Settings")]
    public float typingSpeed = 0.05f;
    public float level1TimeLimit = 180f;
    public float level2ExpectedTime = 120f;
    public float level3ExpectedTime = 120f;
    public int level3RequiredPoints = 10;
    
    private string fullMessage = "";
    
    void Start()
    {
        if (continueButton1 != null)
        {
            continueButton1.gameObject.SetActive(false);
            continueButton1.onClick.AddListener(OnContinueToStats);
        }
        
        if (continueButton2 != null)
        {
            continueButton2.gameObject.SetActive(false);
            continueButton2.onClick.AddListener(OnFinalContinue);
        }
        
        StartCoroutine(RevealMessage());
    }
    
    IEnumerator RevealMessage()
    {
        CanvasGroup canvasGroup = FinalSceneManager.Instance.messagePage.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = FinalSceneManager.Instance.messagePage.AddComponent<CanvasGroup>();
        
        canvasGroup.alpha = 0f;
        float elapsed = 0f;
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = elapsed;
            yield return null;
        }
        
        yield return new WaitForSeconds(0.5f);
        
        GeneratePersonalizedMessage();
        
        messageText.text = "";
        foreach (char c in fullMessage)
        {
            messageText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        
        yield return new WaitForSeconds(0.5f);
        
        if (continueButton1 != null)
            continueButton1.gameObject.SetActive(true);
    }
    
    void OnContinueToStats()
    {
        if (continueButton1 != null)
            continueButton1.interactable = false;
        
        if (FinalSceneManager.Instance != null)
            FinalSceneManager.Instance.TransitionToStatsPage();
    }
    
    public void DisplayStatsOnPage()
    {
        DisplayStats();
        
        if (continueButton2 != null)
            continueButton2.gameObject.SetActive(true);
    }
    
    void OnFinalContinue()
    {
        if (continueButton2 != null)
            continueButton2.interactable = false;
        
        if (FinalSceneManager.Instance != null)
            FinalSceneManager.Instance.ReturnToMainMenu();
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
        
        bool isDutyFocused = choices.Contains("duty");
        bool isCurious = choices.Contains("curiosity");
        bool isHopeful = choices.Contains("hopeful");
        bool seeksWonder = choices.Contains("wonder");
        bool seeksPeace = choices.Contains("peaceful");
        
        float level1Time = GameProgress.Instance.level1CompletionTime;
        float level1TimePercentage = level1TimeLimit > 0f ? (level1Time / level1TimeLimit) * 100f : 100f;
        
        float level2Time = GameProgress.Instance.level2CompletionTime;
        float level2TimePercentage = level2ExpectedTime > 0f ? (level2Time / level2ExpectedTime) * 100f : 100f;
        
        float level3Time = GameProgress.Instance.level3CompletionTime;
        float level3TimePercentage = level3ExpectedTime > 0f ? (level3Time / level3ExpectedTime) * 100f : 100f;
        
        int level3Points = GameProgress.Instance.level3FinalPoints;
        float level3Life = GameProgress.Instance.level3RemainingLife;
        
        string greeting = "Dear ";
        string personality = "";
        string level1Journey = "";
        string level2Journey = "";
        string level3Journey = "";
        string closing = "";
        
        if (isDutyFocused && isHopeful)
        {
            greeting += "steadfast messenger";
            personality = "Duty guides you. Hope carries you forward. ";
        }
        else if (isDutyFocused && seeksPeace)
        {
            greeting += "noble guardian";
            personality = "You serve with calm and purpose. ";
        }
        else if (isDutyFocused && seeksWonder)
        {
            greeting += "dedicated explorer";
            personality = "Duty leads you, wonder inspires you. ";
        }
        else if (isCurious && seeksWonder)
        {
            greeting += "curious soul";
            personality = "You seek meaning in all things. ";
        }
        else if (isCurious && isHopeful)
        {
            greeting += "bright seeker";
            personality = "Curiosity and hope shape your path. ";
        }
        else if (isCurious && seeksPeace)
        {
            greeting += "wise wanderer";
            personality = "You learn when to move and when to rest. ";
        }
        else if (isHopeful)
        {
            greeting += "hopeful spirit";
            personality = "Your light endures. ";
        }
        else if (seeksWonder)
        {
            greeting += "stargazer";
            personality = "You find beauty beyond the known. ";
        }
        else if (seeksPeace)
        {
            greeting += "peaceful soul";
            personality = "Stillness is your strength. ";
        }
        else
        {
            greeting += "mysterious traveler";
            personality = "Your journey remains unwritten. ";
        }
        
        if (level1TimePercentage <= 40f)
            level1Journey = "You gathered the stars in swift silence. ";
        else if (level1TimePercentage <= 60f)
            level1Journey = "You moved steadily through the night. ";
        else if (level1TimePercentage <= 80f)
            level1Journey = "You gathered each star with quiet care. ";
        else if (level1TimePercentage < 100f)
            level1Journey = "You claimed the last stars at dawn’s edge. ";
        else
            level1Journey = "You defied time to gather every star. ";
        
        if (level2TimePercentage <= 50f)
            level2Journey = "You uncovered every message with swift precision. ";
        else if (level2TimePercentage <= 80f)
            level2Journey = "You explored carefully, finding each hidden message. ";
        else if (level2TimePercentage <= 120f)
            level2Journey = "You searched patiently, listening to every message. ";
        else
            level2Journey = "You explored every corner, revealing all secrets. ";
        
        if (level3Life >= 4f)
        {
            level3Journey = "In the luminous maze, you moved with unwavering strength. ";
        }
        else if (level3Life >= 2.5f)
        {
            level3Journey = "In the luminous maze, you endured each trial and kept your light alive. ";
        }
        else
        {
            level3Journey = "In the luminous maze, you pressed forward even when your strength began to fade. ";
        }
        
        if (level3Points >= level3RequiredPoints)
        {
            level3Journey += "You awakened the lights needed to open the path ahead. ";
        }
        
        if (level3TimePercentage <= 60f)
        {
            level3Journey += "You crossed its winding paths with remarkable certainty. ";
        }
        else if (level3TimePercentage <= 100f)
        {
            level3Journey += "You found the way forward through patience and resolve. ";
        }
        else
        {
            level3Journey += "You persisted until the cave answered your light. ";
        }
        
        string combinedJourney = level1Journey + level2Journey + level3Journey;
        
        if (GameProgress.Instance.musicPlayed)
            combinedJourney += "The cauldron sang when the stars were placed. ";
        
        string overallNote = GetOverallAssessment(level1TimePercentage, level2TimePercentage, level3TimePercentage);
        
        closing = "\n\n" + overallNote;
        
        fullMessage = greeting + ",\n\n" + personality + combinedJourney + closing;
    }
    
    string GetOverallAssessment(float level1Percentage, float level2Percentage, float level3Percentage)
    {
        float averagePerformance = (level1Percentage + level2Percentage + level3Percentage) / 3f;
        
        if (averagePerformance <= 50f)
            return "You moved with swift purpose.";
        else if (averagePerformance <= 75f)
            return "You acted with calm balance.";
        else if (averagePerformance <= 100f)
            return "You valued patience over speed.";
        else
            return "You left nothing unexplored.";
    }
    
    void DisplayStats()
    {
        if (GameProgress.Instance == null)
        {
            statsText.text = "Journey Complete";
            return;
        }
        
        string stats = "";
        
        stats += "Falling Stars\n\n";
        stats += $"Stars Collected: {GameProgress.Instance.starsCollected} / {GameProgress.Instance.totalStars}\n";
        
        int l1Minutes = Mathf.FloorToInt(GameProgress.Instance.level1CompletionTime / 60f);
        int l1Seconds = Mathf.FloorToInt(GameProgress.Instance.level1CompletionTime % 60f);
        stats += $"Collection Time: {l1Minutes}m {l1Seconds}s\n";
        
        stats += "\n";
        
        stats += "Place of Reunion\n\n";
        stats += $"Envelopes Found: {GameProgress.Instance.envelopesFound} / {GameProgress.Instance.totalEnvelopes}\n";
        
        int l2Minutes = Mathf.FloorToInt(GameProgress.Instance.level2CompletionTime / 60f);
        int l2Seconds = Mathf.FloorToInt(GameProgress.Instance.level2CompletionTime % 60f);
        stats += $"Search Time: {l2Minutes}m {l2Seconds}s\n";
        
        if (GameProgress.Instance.musicPlayed)
            stats += "Cauldron Song: ♪ Awakened ♪\n";
        
        stats += "\n";
        
        stats += "Luminous Maze\n\n";
        stats += $"Dialogue Choices: {GameProgress.Instance.dialogueChoices.Count}\n";
        stats += $"Your Path: {GameProgress.Instance.GetPlayerPersonality()}\n";
        stats += $"Maze Points: {GameProgress.Instance.level3FinalPoints} / {level3RequiredPoints}\n";
        stats += $"Remaining Life: {GameProgress.Instance.level3RemainingLife:0.0}\n";
        
        int l3Minutes = Mathf.FloorToInt(GameProgress.Instance.level3CompletionTime / 60f);
        int l3Seconds = Mathf.FloorToInt(GameProgress.Instance.level3CompletionTime % 60f);
        stats += $"Maze Time: {l3Minutes}m {l3Seconds}s\n";
        
        stats += "\n";
        
        stats += "Total Journey\n\n";
        float totalTime = GameProgress.Instance.level1CompletionTime +
                          GameProgress.Instance.level2CompletionTime +
                          GameProgress.Instance.level3CompletionTime;
        
        int totalMinutes = Mathf.FloorToInt(totalTime / 60f);
        int totalSeconds = Mathf.FloorToInt(totalTime % 60f);
        stats += $"Time: {totalMinutes}m {totalSeconds}s\n";
        
        statsText.text = stats;
    }
}