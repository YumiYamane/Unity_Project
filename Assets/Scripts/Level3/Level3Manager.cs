using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Level3Manager : MonoBehaviour
{
    public static Level3Manager Instance;
    
    [Header("References")]
    public KoCuriosity koCuriosity;
    public DialogueManager dialogueManager;
    
    [Header("Scene Transition")]
    public string nextSceneName = "Final Scene";
    public float fadeOutDuration = 2f;
    public float waitAfterDialogue = 1f;
    
    private bool dialogueComplete = false;
    
    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        // RESTORE PROGRESS IF RESUMING
        SaveData save = SaveSystem.LoadGame();
        if (save != null && save.currentLevel == 3 && GameProgress.Instance != null)
        {
            Debug.Log("Restoring Level 3 progress...");
            SaveSystem.RestoreGameProgress(save);
        }
        
        // Auto-find components if not assigned
        if (koCuriosity == null)
        {
            koCuriosity = FindObjectOfType<KoCuriosity>();
        }
        
        if (dialogueManager == null)
        {
            dialogueManager = FindObjectOfType<DialogueManager>();
        }
        
        // Connect Kō to start dialogue when ready
        if (koCuriosity != null)
        {
            koCuriosity.dialogueManager = dialogueManager;
        }
        
        Debug.Log("Level 3 started - Kō will analyze player, then start dialogue");
    }
    
    public void OnDialogueComplete()
    {
        if (dialogueComplete) return;
        dialogueComplete = true;
        
        Debug.Log("Level 3 dialogue complete!");
        
        // AUTO-SAVE before final scene
        SaveSystem.SaveGame(nextSceneName, 4); // Final scene is next
        
        // Start transition to final scene
        // StartCoroutine(TransitionToFinalScene());
        
        if (FateWheelManager.Instance != null)
        {
            FateWheelManager.Instance.ShowWheel();
        }
        else
        {
            Debug.LogError("FateWheelManager not found!");
        }
    }
    
    IEnumerator TransitionToFinalScene()
    {
        Debug.Log("Starting transition to Final Scene...");
        
        // Wait a moment
        yield return new WaitForSeconds(waitAfterDialogue);
        
        // Fade out (get canvas group from DialogueBox)
        CanvasGroup canvasGroup = null;
        if (dialogueManager != null && dialogueManager.dialogueBox != null)
        {
            canvasGroup = dialogueManager.dialogueBox.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = dialogueManager.dialogueBox.AddComponent<CanvasGroup>();
            }
        }
        
        if (canvasGroup != null)
        {
            float elapsed = 0f;
            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = 1f - (elapsed / fadeOutDuration);
                yield return null;
            }
            canvasGroup.alpha = 0f;
        }
        
        yield return new WaitForSeconds(0.5f);
        
        // Load next scene
        Debug.Log($"Loading scene: {nextSceneName}");
        SceneManager.LoadScene(nextSceneName);
    }
    
    public bool IsDialogueComplete()
    {
        return dialogueComplete;
    }
}