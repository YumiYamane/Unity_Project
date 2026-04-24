using System.Collections;
using CharacterMovement;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Level1Manager : MonoBehaviour
{
    [Header("Level Settings")]
    public int totalColorsToCollect = 5;
    public float levelTimeLimit = 180f; // 3 minutes to collect before sunrise
    
    [Header("References")]
    public StarSpawner starSpawner;
    public MonoBehaviour playerMovementScript;
    
    [Header("UI")]
    public TMP_Text colorCounterText;
    public TMP_Text timerText;
    public TMP_Text messageText;
    public CanvasGroup fadePanel;
    
    [Header("Day/Night Cycle - Night to Day")]
    public Light directionalLight; // The sun
    public float nightStartIntensity = 0.1f; // Dark at start
    public float dayIntensity = 1f; // Bright at end
    public Color nightColor = new Color(0.2f, 0.2f, 0.4f); // Dark blue
    public Color dayColor = Color.white; // Bright white
    
    [Header("Environment")]
    public WindZone windZone;
    
    [Header("Scene Transition")]
    public float fadeDuration = 2f;
    public float waitBeforeNextLevel = 2f;
    public string nextSceneName = "Level2 Place of Reunion";
    
    private StarCollector starCollector;
    private float timeRemaining;
    private float startTime;
    private bool levelComplete = false;
    private bool levelFailed = false;
    
    [Header("Audio")]
    public AudioSource audioSource;

    public AudioClip meteorHitSound;
    public AudioClip levelCompleteSound;
    public AudioClip levelFailSound;

    void Start()
    {
        // Auto-find components
        starCollector = FindObjectOfType<StarCollector>();
        if (starCollector == null)
        {
            Debug.LogError("StarCollector not found in scene!");
        }
        
        if (starSpawner == null)
        {
            starSpawner = FindObjectOfType<StarSpawner>();
        }
        
        timeRemaining = levelTimeLimit;
        startTime = Time.time;
        
        // RESTORE PROGRESS IF RESUMING
        SaveData save = SaveSystem.LoadGame();
        if (save != null && save.currentLevel == 1)
        {
            Debug.Log("Restoring Level 1 progress...");
            // Level 1 always starts fresh, but we track it's a resume
        }
        
        // Initialize UI
        UpdateColorCounter();
        UpdateTimer();
        
        if (fadePanel != null)
            fadePanel.alpha = 0;
        
        if (messageText != null)
            messageText.gameObject.SetActive(false);
        
        // Set up NIGHT at start
        if (directionalLight != null)
        {
            directionalLight.intensity = nightStartIntensity;
            directionalLight.color = nightColor;
            directionalLight.transform.rotation = Quaternion.Euler(-120f, -30f, 0f);
        }
        
        // Initialize GameProgress
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.totalStars = totalColorsToCollect;
            GameProgress.Instance.starsCollected = 0;
        }
    }

    void Update()
    {
        if (levelComplete || levelFailed) return;
        
        // Update timer
        timeRemaining -= Time.deltaTime;
        UpdateTimer();
        
        // Update night→day cycle based on time
        UpdateDayNightCycle();
        
        // Check if daybreak arrived (failure)
        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            StartCoroutine(LevelFailedSequence());
        }
    }
    
    void UpdateDayNightCycle()
    {
        // Calculate progress (0 = night, 1 = day)
        float progress = 1f - (timeRemaining / levelTimeLimit);
        
        if (directionalLight != null)
        {
            // Gradually brighten (sunrise)
            directionalLight.intensity = Mathf.Lerp(nightStartIntensity, dayIntensity, progress);
            directionalLight.color = Color.Lerp(nightColor, dayColor, progress);
            
            // Rotate sun upward (sunrise)
            directionalLight.transform.rotation = Quaternion.Euler(
                Mathf.Lerp(-120f, -30f, progress),
                -30f,
                0f
            );
        }
    }
    
    public void OnStarCollected(string color)
    {
        if (levelComplete || levelFailed) return;
        
        // Update GameProgress
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.AddStar();
        }
        
        UpdateColorCounter();
        
        // Check if all colors collected
        if (starCollector.collectedColors.Count >= totalColorsToCollect)
        {
            StartCoroutine(LevelCompleteSequence());
        }
    }
    
    public void OnMeteorCollected()
    {
        if (levelComplete || levelFailed) return;

        // Reset star progress
        if (starCollector != null)
            starCollector.collectedColors.Clear();

        if (GameProgress.Instance != null)
            GameProgress.Instance.starsCollected = 0;

        UpdateColorCounter();
        
        if (messageText != null)
        {
            StopAllCoroutines();
            StartCoroutine(ShowMeteorWarning());
        }
    }

    IEnumerator ShowMeteorWarning()
    {
        messageText.gameObject.SetActive(true);
        messageText.text = "A Meteor Burned the Stars!\nProgress Lost";
        messageText.color = Color.red;

        yield return new WaitForSeconds(3f);

        messageText.gameObject.SetActive(false);
    }
    
    void UpdateColorCounter()
    {
        if (colorCounterText != null)
        {
            int collected = starCollector != null ? starCollector.collectedColors.Count : 0;
            colorCounterText.text = $"Unique Stars:\n{collected} / {totalColorsToCollect}";
        }
    }
    
    void UpdateTimer()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = $"Time Until Dawn: {minutes:00}:{seconds:00}";
            
            // Change color as dawn approaches
            if (timeRemaining < 30f)
            {
                timerText.color = Color.Lerp(Color.red, Color.white, Mathf.PingPong(Time.time * 2f, 1f));
            }
            else if (timeRemaining < 60f)
            {
                timerText.color = Color.yellow;
            }
            else
            {
                timerText.color = new Color(0.7f, 0.9f, 1f); // Light blue
            }
        }
    }
    
    IEnumerator LevelCompleteSequence()
    {
        if (levelComplete) yield break;
        levelComplete = true;
        
        if (timerText != null)
            timerText.gameObject.SetActive(false);
    
        Debug.Log("Level 1 Complete!");
    
        if (playerMovementScript != null)
        {
            CharacterMovementController controller = playerMovementScript as CharacterMovementController;
            if (controller == null)
                controller = playerMovementScript.GetComponent<CharacterMovementController>();

            if (controller != null)
                controller.movementLocked = true;
        }
        
        // Play success sound
        if (audioSource != null && levelCompleteSound != null)
        {
            audioSource.PlayOneShot(levelCompleteSound);
        }
    
        // Stop spawning stars
        if (starSpawner != null)
            starSpawner.StopSpawning();
    
        // Calculate completion time
        float completionTime = Time.time - startTime;
    
        // Record stats in GameProgress
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.RecordLevel1Stats(
                starCollector.collectedColors.Count,
                totalColorsToCollect,
                completionTime
            );
        }
    
        // AUTO-SAVE before transitioning
        SaveSystem.SaveGame(nextSceneName, 2); // Level 2 is next
    
        // Show success message
        // if (messageText != null)
        // {
        //     messageText.gameObject.SetActive(true);
        //     messageText.text = "All Stars Collected!\n\nYou've gathered them before dawn!";
        //     messageText.color = Color.cyan;
        // }
    
        // Fade out to black (going to next level)
        if (fadePanel != null)
        {
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                fadePanel.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
                yield return null;
            }
            fadePanel.alpha = 1;
        }
    
        yield return new WaitForSeconds(waitBeforeNextLevel);
    
        // Load next scene
        SceneManager.LoadScene(nextSceneName);
    }
    
    IEnumerator LevelFailedSequence()
    {
        if (levelFailed || levelComplete) yield break;
        levelFailed = true;
    
        Debug.Log("Level 1 Failed - Daybreak arrived!");
    
        if (playerMovementScript != null)
        {
            CharacterMovementController controller = playerMovementScript as CharacterMovementController;
            if (controller == null)
                controller = playerMovementScript.GetComponent<CharacterMovementController>();

            if (controller != null)
                controller.movementLocked = true;
        }
        
        // Play failure sound
        if (audioSource != null && levelFailSound != null)
        {
            audioSource.PlayOneShot(levelFailSound);
        }
    
        // Stop spawning
        if (starSpawner != null)
            starSpawner.StopSpawning();
    
        // Show failure message (NO FADE PANEL - just message)
        if (messageText != null)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = "Dawn Has Broken!\n\nThe stars have faded...\n\nRestarting...";
            messageText.color = new Color(1f, 0.7f, 0.3f);
        }
    
        // Wait to show message
        yield return new WaitForSeconds(3f);
    
        // Restart SAME level
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}