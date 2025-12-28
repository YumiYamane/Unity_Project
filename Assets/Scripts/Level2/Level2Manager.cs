using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Muryotaisu;
using TMPro;

public class Level2Manager : MonoBehaviour
{
    public static Level2Manager Instance;
    
    [Header("Level Settings")]
    public int totalEnvelopes = 5;
    
    [Header("Timer")]
    public float levelTimeLimit = 150f; // 2.5 minutes
    private float timeRemaining;

    [Header("UI")]
    public TMP_Text timerText;
    public TMP_Text envelopeCounterText;
    public TMP_Text messageText;
    
    [Header("References")]
    public Cauldron cauldron;
    public GameObject cave;
    public AudioClip cauldronSound;
    public MonoBehaviour playerMovementScript;
    
    [Header("Scene Transition")]
    public string nextSceneName = "Level3 Echo of the Light";
    public float waitTimeAfterMusic = 26f;
    
    private int envelopesRead = 0;
    private float startTime;
    private bool levelComplete = false;
    private bool levelFailed = false;
    private bool musicPlayed = false;
    
    [Header("Progress Unlocks")]
    public GameObject bridge; // Revealed after 2nd envelope
    
    [Header("Respawn")]
    public Transform respawnPoint;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip levelFailSound;
    public AudioClip caveRevealSound;
    
    private Envelope[] allEnvelopes;
    
    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        allEnvelopes = FindObjectsOfType<Envelope>(true); // include inactive

        timeRemaining = levelTimeLimit;
        UpdateTimerUI();
        UpdateEnvelopeUI();
        startTime = Time.time;
        
        // RESTORE PROGRESS IF RESUMING
        SaveData save = SaveSystem.LoadGame();
        if (save != null && save.currentLevel == 2 && GameProgress.Instance != null)
        {
            Debug.Log("Restoring Level 2 progress...");
            SaveSystem.RestoreGameProgress(save);
        }
        
        // Initialize GameProgress
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.totalEnvelopes = totalEnvelopes;
            GameProgress.Instance.envelopesFound = 0;
        }
        
        // Make sure cave is hidden at start
        if (cave != null)
        {
            cave.SetActive(false);
        }
        
        if (bridge != null)
        {
            bridge.SetActive(false);
        }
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
    
        Debug.Log("Level 1 Failed - Daybreak arrived!");
    
        if (playerMovementScript != null)
        {
            MuryotaisuController controller = playerMovementScript as MuryotaisuController;
            if (controller == null)
                controller = playerMovementScript.GetComponent<MuryotaisuController>();

            if (controller != null)
                controller.movementLocked = true;
        }
        
        // Play failure sound
        if (audioSource != null && levelFailSound != null)
        {
            audioSource.PlayOneShot(levelFailSound);
        }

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
        
        // Update GameProgress
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.AddEnvelope();
        }
        
        // Reveal bridge after 2nd envelope
        if (envelopesRead == 2 && bridge != null)
        {
            bridge.SetActive(true);
        }
        
        // Check if all envelopes found
        if (envelopesRead >= totalEnvelopes)
        {
            ActivateCauldron();
        }
        
        UpdateEnvelopeUI();
    }
    
    void UpdateEnvelopeUI()
    {
        if (envelopeCounterText == null) return;

        envelopeCounterText.text =
            $"Envelopes:\n{envelopesRead} / {totalEnvelopes}";
    }
    
    public void ResetEnvelopes()
    {
        envelopesRead = 0;

        if (GameProgress.Instance != null)
            GameProgress.Instance.envelopesFound = 0;

        // Reset envelope visibility
        foreach (var env in allEnvelopes)
        {
            // Only reset envelopes that belong to this level
            if (env != null)
                env.gameObject.SetActive(env.envelopeIndex == 0);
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
            {
                audioSource.PlayOneShot(caveRevealSound);
            }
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
        
        if (playerMovementScript != null)
        {
            MuryotaisuController controller = playerMovementScript as MuryotaisuController;
            if (controller == null)
                controller = playerMovementScript.GetComponent<MuryotaisuController>();

            if (controller != null)
                controller.movementLocked = true;
        }
        
        StartCoroutine(PlayCauldronSequence());
    }
    
    private IEnumerator PlayCauldronSequence()
    {
        if (levelComplete) yield break;
        levelComplete = true;
        musicPlayed = true;
        
        Debug.Log("Playing cauldron sequence...");
        
        // Pause background music
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PauseMusic();
        }
        
        if (CaveEntrance.Instance != null)
        {
            CaveEntrance.Instance.StopMusic();
        }
        
        // Make Hikari face the gamer and dance
        if (playerMovementScript != null)
        {
            MuryotaisuController controller =
                playerMovementScript.GetComponent<MuryotaisuController>();

            if (controller != null)
                controller.FaceCameraAndDance();
        }
        
        // Play music
        if (audioSource != null && cauldronSound != null)
        {
            audioSource.PlayOneShot(cauldronSound);
        }
        
        // Record that music was played
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.SetMusicPlayed();
        }
        
        // Wait for music to finish
        yield return new WaitForSeconds(waitTimeAfterMusic);
        
        // Resume background music
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.ResumeMusic();
        }
        
        // Calculate completion time
        float completionTime = Time.time - startTime;
        
        // Record Level 2 stats in GameProgress
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.RecordLevel2Stats(
                envelopesRead,
                totalEnvelopes,
                completionTime,
                musicPlayed
            );
            
            Debug.Log($"Level 2 Complete! Time: {completionTime:F1}s, Envelopes: {envelopesRead}/{totalEnvelopes}");
        }
        
        // AUTO-SAVE before transitioning
        SaveSystem.SaveGame(nextSceneName, 3); // Level 3 is next
        
        // Load next scene
        SceneManager.LoadScene(nextSceneName);
    }
    
    // Public getter for UI or other scripts
    public int GetEnvelopesRead()
    {
        return envelopesRead;
    }
    
    public bool IsLevelComplete()
    {
        return levelComplete;
    }
}