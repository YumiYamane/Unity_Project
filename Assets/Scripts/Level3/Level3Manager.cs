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
        
        Debug.Log("Level 3 dialogue complete! Opening Fate Wheels...");
        
        // AUTO-SAVE before fate wheels
        SaveSystem.SaveGame("Level3 Echo of the Light", 3);
        
        // Show the three-wheel fate system
        if (ThreeWheelFateManager.Instance != null)
        {
            ThreeWheelFateManager.Instance.ShowWheel();
        }
        else
        {
            Debug.LogError("ThreeWheelFateManager not found! Falling back to direct scene transition.");
            // Fallback: go directly to final scene
            SaveSystem.SaveGame(nextSceneName, 4);
            SceneManager.LoadScene(nextSceneName);
        }
    }
    
    IEnumerator TransitionToFinalScene()
    {
        Debug.Log("Starting transition to Final Scene...");
        
        yield return new WaitForSeconds(waitAfterDialogue);
        
        // Fade out effect (optional)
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
        
        Debug.Log($"Loading scene: {nextSceneName}");
        SceneManager.LoadScene(nextSceneName);
    }
    
    public bool IsDialogueComplete()
    {
        return dialogueComplete;
    }
}