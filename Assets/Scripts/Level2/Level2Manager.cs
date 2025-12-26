using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Muryotaisu;

public class Level2Manager : MonoBehaviour
{
    public static Level2Manager Instance;
    
    [Header("Level Settings")]
    public int totalEnvelopes = 5;
    
    [Header("References")]
    public Cauldron cauldron;
    public GameObject cave;
    public AudioSource audioSource;
    public AudioClip cauldronSound;
    public MonoBehaviour playerMovementScript;
    
    [Header("Scene Transition")]
    public string nextSceneName = "Level3 Echo of the Light";
    public float waitTimeAfterMusic = 26f;
    
    private int envelopesRead = 0;
    private float startTime;
    private bool levelComplete = false;
    private bool musicPlayed = false;
    
    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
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
        
        // Check if all envelopes found
        if (envelopesRead >= totalEnvelopes)
        {
            ActivateCauldron();
        }
    }
    
    private void ActivateCauldron()
    {
        if (cave != null)
        {
            cave.SetActive(true);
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