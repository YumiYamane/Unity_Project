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
        
        // Performance analysis
        int stars = GameProgress.Instance.starsCollected;
        int totalStars = GameProgress.Instance.totalStars;
        float starPercentage = totalStars > 0 ? (float)stars / totalStars * 100f : 0f;
        
        // Build personalized message
        string greeting = "Dear ";
        string personality = "";
        string journey = "";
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
        
        // Comment on their journey
        if (starPercentage >= 90f)
        {
            journey = "You gathered nearly every star with dedication and care. " +
                     "This thoroughness speaks to the depth of your commitment. ";
        }
        else if (starPercentage >= 70f)
        {
            journey = "You collected many stars along your path, " +
                     "balancing thoroughness with the joy of discovery. ";
        }
        else if (starPercentage >= 50f)
        {
            journey = "You gathered what you needed, no more, no less. " +
                     "Sometimes, knowing when enough is enough is the greatest wisdom. ";
        }
        else
        {
            journey = "You moved swiftly through the cosmos, " +
                     "perhaps understanding that the journey matters more than the collection. ";
        }
        
        // Closing based on overall tone
        closing = "\n\nThe stars you gathered live within me now, Hikari. " +
                 "Through you, I was born. Through you, this message reached its destination.\n\n" +
                 "Thank you, messenger. May your light never dim.";
        
        // Combine all parts
        fullMessage = greeting + ",\n\n" + personality + journey + closing;
    }
    
    void DisplayStats()
    {
        if (GameProgress.Instance == null)
        {
            statsText.text = "Journey Complete";
            return;
        }
        
        string stats = "━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
        stats += $"Stars Collected: {GameProgress.Instance.starsCollected} / {GameProgress.Instance.totalStars}\n";
        stats += $"Envelopes Found: {GameProgress.Instance.envelopesFound} / {GameProgress.Instance.totalEnvelopes}\n";
        
        float totalTime = GameProgress.Instance.level1CompletionTime + 
                         GameProgress.Instance.level2CompletionTime;
        int minutes = Mathf.FloorToInt(totalTime / 60f);
        int seconds = Mathf.FloorToInt(totalTime % 60f);
        stats += $"Journey Time: {minutes}m {seconds}s\n";
        stats += "━━━━━━━━━━━━━━━━━━━━━━━━━━━━";
        
        statsText.text = stats;
    }
    
    void OnContinue()
    {
        // Option 1: Quit application
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
        
        // Option 2: Go to main menu (if you have one)
        // SceneManager.LoadScene(mainMenuScene);
        
        // Option 3: Restart game
        // SceneManager.LoadScene("Level1_FallingStars");
    }
}