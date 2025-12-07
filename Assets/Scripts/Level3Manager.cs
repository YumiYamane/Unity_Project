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
        
        // Save dialogue choices to GameProgress (already done in DialogueManager.EndDialogue())
        // No time tracking needed - this is just a story moment
        
        // Start transition to final scene
        StartCoroutine(TransitionToFinalScene());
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