using System.Collections;
using CharacterMovement;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Level1Manager : MonoBehaviour
{
    public static Level1Manager Instance;

    [Header("Level Settings")]
    public int totalColorsToCollect = 5;
    public float levelTimeLimit = 180f;
    
    [Header("References")]
    public StarSpawner starSpawner;
    public MonoBehaviour playerMovementScript;
    [SerializeField] private StarCollector starCollector; 
    
    [Header("UI")]
    public TMP_Text colorCounterText;
    public TMP_Text timerText;
    public TMP_Text messageText;
    public CanvasGroup fadePanel;
    
    [Header("Scene Transition")]
    public float fadeDuration = 2f;
    public float waitBeforeNextLevel = 2f;
    public string nextSceneName = "Level2 Place of Reunion";
    
    private float timeRemaining;
    private float startTime;
    private bool levelComplete = false;
    private bool levelFailed = false;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip meteorHitSound;
    public AudioClip levelCompleteSound;
    public AudioClip levelFailSound;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        if (starCollector == null)
            Debug.LogError("StarCollector not assigned in Level1Manager Inspector!");

        if (starSpawner == null)
            Debug.LogError("StarSpawner not assigned in Level1Manager Inspector!");

        timeRemaining = levelTimeLimit;
        startTime = Time.time;
        
        SaveData save = SaveSystem.LoadGame();
        if (save != null && save.currentLevel == 1)
            Debug.Log("Restoring Level 1 progress...");
        
        UpdateColorCounter();
        UpdateTimer();
        
        if (fadePanel != null)
            fadePanel.alpha = 0;
        
        if (messageText != null)
            messageText.gameObject.SetActive(false);
        
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.totalStars = totalColorsToCollect;
            GameProgress.Instance.starsCollected = 0;
        }
    }

    void Update()
    {
        if (levelComplete || levelFailed) return;
        
        timeRemaining -= Time.deltaTime;
        UpdateTimer();
        
        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            StartCoroutine(LevelFailedSequence());
        }
    }
    
    public void OnStarCollected(string color)
    {
        if (levelComplete || levelFailed) return;
        
        if (GameProgress.Instance != null)
            GameProgress.Instance.AddStar();
        
        UpdateColorCounter();
        
        if (starCollector.collectedColors.Count >= totalColorsToCollect)
            StartCoroutine(LevelCompleteSequence());
    }
    
    public void OnMeteorCollected()
    {
        if (levelComplete || levelFailed) return;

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
            
            if (timeRemaining < 30f)
                timerText.color = Color.Lerp(Color.red, Color.white, Mathf.PingPong(Time.time * 2f, 1f));
            else if (timeRemaining < 60f)
                timerText.color = Color.yellow;
            else
                timerText.color = new Color(0.7f, 0.9f, 1f);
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
        
        if (audioSource != null && levelCompleteSound != null)
            audioSource.PlayOneShot(levelCompleteSound);
    
        if (starSpawner != null)
            starSpawner.StopSpawning();
    
        float completionTime = Time.time - startTime;
    
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.RecordLevel1Stats(
                starCollector.collectedColors.Count,
                totalColorsToCollect,
                completionTime
            );
        }
    
        SaveSystem.SaveGame(nextSceneName, 2);
    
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
        
        if (audioSource != null && levelFailSound != null)
            audioSource.PlayOneShot(levelFailSound);
    
        if (starSpawner != null)
            starSpawner.StopSpawning();
    
        if (messageText != null)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = "Dawn Has Broken!\n\nThe stars have faded...\n\nRestarting...";
            messageText.color = new Color(1f, 0.7f, 0.3f);
        }
    
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}