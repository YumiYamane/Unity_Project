using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using CharacterMovement;
using TMPro;

public class Level2Manager : MonoBehaviour
{
    public static Level2Manager Instance;
    
    [Header("Level Settings")]
    public int totalEnvelopes = 5;
    
    [Header("Timer")]
    public float levelTimeLimit = 150f;
    private float timeRemaining;

    [Header("UI")]
    public TMP_Text timerText;
    public TMP_Text envelopeCounterText;
    public TMP_Text messageText;
    
    [Header("References")]
    public Cauldron cauldron;
    public GameObject cave;
    public MonoBehaviour playerMovementScript;
    [SerializeField] private Envelope[] allEnvelopes; 
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip starsPlaceSound;
    public AudioClip levelFailSound;
    public AudioClip caveRevealSound;
    
    [Header("Scene Transition")]
    public string nextSceneName = "Level3 Luminous Maze";
    
    [Header("Progress Unlocks")]
    public GameObject bridge;
    
    [Header("Respawn")]
    public Transform respawnPoint;
    
    private int envelopesRead = 0;
    private float startTime;
    private bool levelComplete = false;
    private bool levelFailed = false;
    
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
        if (allEnvelopes == null || allEnvelopes.Length == 0)
            Debug.LogError("Envelopes not assigned in Level2Manager Inspector!");

        timeRemaining = levelTimeLimit;
        UpdateTimerUI();
        UpdateEnvelopeUI();
        startTime = Time.time;
        
        SaveData save = SaveSystem.LoadGame();
        if (save != null && save.currentLevel == 2 && GameProgress.Instance != null)
        {
            Debug.Log("Restoring Level 2 progress...");
            SaveSystem.RestoreGameProgress(save);
        }
        
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.totalEnvelopes = totalEnvelopes;
            GameProgress.Instance.envelopesFound = 0;
        }
        
        if (cave != null)
            cave.SetActive(false);
        
        if (bridge != null)
            bridge.SetActive(false);
    }
    
    void Update()
    {
        if (levelComplete) return;

        timeRemaining -= Time.deltaTime;
        UpdateTimerUI();

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            StartCoroutine(LevelFailedByTime());
        }
    }
    
    void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = $"Time Until Forgetting: {minutes:00}:{seconds:00}";

        if (timeRemaining < 30f)
            timerText.color = Color.red;
        else if (timeRemaining < 60f)
            timerText.color = Color.yellow;
        else
            timerText.color = new Color(0.7f, 0.9f, 1f);
    }

    IEnumerator LevelFailedByTime()
    {
        if (levelFailed || levelComplete) yield break;
        levelFailed = true;
    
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

        if (messageText != null)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = "Time slipped away.\n\nThe words faded from memory.\n\nRestarting...";
            messageText.color = new Color(1f, 0.7f, 0.3f);
        }

        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void ReadEnvelope(string text)
    {
        envelopesRead++;
        Debug.Log($"Envelope read! Total: {envelopesRead}/{totalEnvelopes}");
        
        if (GameProgress.Instance != null)
            GameProgress.Instance.AddEnvelope();
        
        if (envelopesRead == 2 && bridge != null)
            bridge.SetActive(true);
        
        if (envelopesRead >= totalEnvelopes)
            ActivateCauldron();
        
        UpdateEnvelopeUI();
    }
    
    void UpdateEnvelopeUI()
    {
        if (envelopeCounterText == null) return;
        envelopeCounterText.text = $"Envelopes:\n{envelopesRead} / {totalEnvelopes}";
    }
    
    public void ResetEnvelopes()
    {
        envelopesRead = 0;

        if (GameProgress.Instance != null)
            GameProgress.Instance.envelopesFound = 0;

        foreach (var env in allEnvelopes)
        {
            if (env != null)
            {
                env.ResetEnvelope();
                env.gameObject.SetActive(env.envelopeIndex == 0);
            }
        }

        UpdateEnvelopeUI();
        Debug.Log("Envelopes reset and reactivated.");
    }
    
    private void ActivateCauldron()
    {
        if (cave != null)
        {
            cave.SetActive(true);
            if (audioSource != null && caveRevealSound != null)
                audioSource.PlayOneShot(caveRevealSound);
            Debug.Log("Cave is revealed!");
        }
        
        if (cauldron != null)
        {
            cauldron.Activate();
            Debug.Log("Cauldron is ready!");
        }
    }
    
    public void TryPlaceStars()
    {
        if (levelComplete) return;
    
        if (envelopesRead < totalEnvelopes)
        {
            Debug.Log("You need to find all envelopes first!");
            return;
        }
        
        if (audioSource != null && starsPlaceSound != null)
            audioSource.PlayOneShot(starsPlaceSound);
    
        if (playerMovementScript != null)
        {
            CharacterMovementController controller = playerMovementScript as CharacterMovementController;
            if (controller == null)
                controller = playerMovementScript.GetComponent<CharacterMovementController>();

            if (controller != null)
                controller.movementLocked = true;
        }

        StartCoroutine(FinishLevel2());
    }
    
    private IEnumerator FinishLevel2()
    {
        if (levelComplete) yield break;
        levelComplete = true;

        Debug.Log("Level 2 complete - transitioning to Level 3...");
        
        yield return new WaitForSeconds(3f);

        if (MusicManager.Instance != null)
            MusicManager.Instance.ResumeMusic();

        float completionTime = Time.time - startTime;

        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.RecordLevel2Stats(
                envelopesRead,
                totalEnvelopes,
                completionTime
            );
        }

        SaveSystem.SaveGame(nextSceneName, 3);
        SceneManager.LoadScene(nextSceneName);
    }
}