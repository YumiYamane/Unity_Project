using UnityEngine;

public class Level3Manager : MonoBehaviour
{
    public static Level3Manager Instance;
    
    [Header("References")]
    public KoCuriosity koCuriosity;
    public DialogueManager dialogueManager;
    public Level3MazeController mazeController;
    
    private bool dialogueComplete = false;
    
    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        // // RESTORE PROGRESS IF RESUMING
        // SaveData save = SaveSystem.LoadGame();
        // if (save != null && save.currentLevel == 3 && GameProgress.Instance != null)
        // {
        //     Debug.Log("Restoring Level 3 progress...");
        //     SaveSystem.RestoreGameProgress(save);
        // }
        //
        // // Auto-find components if not assigned
        // if (koCuriosity == null)
        // {
        //     koCuriosity = FindObjectOfType<KoCuriosity>();
        // }
        //
        // if (dialogueManager == null)
        // {
        //     dialogueManager = FindObjectOfType<DialogueManager>();
        // }
        //
        // if (mazeController == null)
        // {
        //     mazeController = FindObjectOfType<Level3MazeController>();
        // }
        //
        // // Connect Kō to start dialogue when ready
        // if (koCuriosity != null)
        // {
        //     koCuriosity.dialogueManager = dialogueManager;
        // }
        //
        // // Restore state from GameProgress
        // if (GameProgress.Instance != null)
        // {
        //     dialogueComplete = GameProgress.Instance.level3DialogueComplete;
        //
        //     if (GameProgress.Instance.level3MazeUnlocked)
        //     {
        //         Debug.Log("Level 3 maze already unlocked. Starting phase 2 directly.");
        //
        //         if (mazeController != null)
        //         {
        //             mazeController.StartMazePhase();
        //         }
        //
        //         return;
        //     }
        // }
        //
        // Debug.Log("Level 3 started - Kō will analyze player, then start dialogue");
        
        //only for testing, remove later
        if (mazeController == null)
        {
            mazeController = FindObjectOfType<Level3MazeController>();
        }
        if (mazeController != null)
        {
            mazeController.StartMazePhase();
        }
    }
    
    public void OnDialogueComplete()
    {
        if (dialogueComplete) return;
        dialogueComplete = true;
        
        Debug.Log("Level 3 dialogue complete! Opening Fate Wheels...");
        
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.level3DialogueComplete = true;
        }

        // Save after phase 1 is complete
        SaveSystem.SaveGame("Level3 Luminous Maze", 3);
        
        // Show the three-wheel fate system
        if (ThreeWheelFateManager.Instance != null)
        {
            ThreeWheelFateManager.Instance.ShowWheel();
        }
        else
        {
            Debug.LogError("ThreeWheelFateManager not found!");
        }
    }

    public void OnFateWheelsPassed()
    {
        Debug.Log("Fate wheels passed! Unlocking maze phase...");
        
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.level3DialogueComplete = true;
            GameProgress.Instance.level3MazeUnlocked = true;
            GameProgress.Instance.allWheelsGreen = true;
        }

        SaveSystem.SaveGame("Level3 Luminous Maze", 3);

        if (mazeController != null)
        {
            mazeController.StartMazePhase();
        }
        else
        {
            Debug.LogError("Level3MazeController not found!");
        }
    }
    
    public bool IsDialogueComplete()
    {
        return dialogueComplete;
    }
}