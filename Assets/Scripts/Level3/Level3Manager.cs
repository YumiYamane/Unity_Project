using UnityEngine;

public class Level3Manager : MonoBehaviour
{
    public static Level3Manager Instance;
    
    [Header("References")]
    [SerializeField] private KoCuriosity koCuriosity;           
    [SerializeField] private DialogueManager dialogueManager;   
    [SerializeField] private Level3MazeController mazeController; 
    
    private bool dialogueComplete = false;
    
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
        if (koCuriosity == null)
            Debug.LogError("KoCuriosity not assigned in Level3Manager Inspector!");
        if (dialogueManager == null)
            Debug.LogError("DialogueManager not assigned in Level3Manager Inspector!");
        if (mazeController == null)
            Debug.LogError("Level3MazeController not assigned in Level3Manager Inspector!");

        SaveData save = SaveSystem.LoadGame();
        if (save != null && save.currentLevel == 3 && GameProgress.Instance != null)
        {
            Debug.Log("Restoring Level 3 progress...");
            SaveSystem.RestoreGameProgress(save);
        }
        
        if (koCuriosity != null)
            koCuriosity.dialogueManager = dialogueManager;
        
        if (GameProgress.Instance != null)
        {
            dialogueComplete = GameProgress.Instance.level3DialogueComplete;
        
            if (GameProgress.Instance.level3MazeUnlocked)
            {
                Debug.Log("Level 3 maze already unlocked. Starting phase 2 directly.");
        
                if (mazeController != null)
                    mazeController.StartMazePhase();
        
                return;
            }
        }
        
        Debug.Log("Level 3 started - Kō will analyze player, then start dialogue");
    }
    
    public void OnDialogueComplete()
    {
        if (dialogueComplete) return;
        dialogueComplete = true;
        
        Debug.Log("Level 3 dialogue complete! Opening Fate Wheels...");
        
        if (GameProgress.Instance != null)
            GameProgress.Instance.level3DialogueComplete = true;

        SaveSystem.SaveGame("Level3 Luminous Maze", 3);
        
        if (ThreeWheelFateManager.Instance != null)
            ThreeWheelFateManager.Instance.ShowWheel();
        else
            Debug.LogError("ThreeWheelFateManager not found!");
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
            mazeController.StartMazePhase();
        else
            Debug.LogError("Level3MazeController not assigned!");
    }
    
    public bool IsDialogueComplete()
    {
        return dialogueComplete;
    }
}