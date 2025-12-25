using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI References")]
    public Button playButton;
    public Button resumeButton;
    public Button quitButton;
    
    [Header("Settings")]
    public string firstLevelScene = "Level1 Falling Stars";
    
    [Header("GameProgress Prefab")]
    public GameObject gameProgressPrefab;
    
    void Start()
    {
        // Setup button listeners
        if (playButton != null)
        {
            playButton.onClick.AddListener(OnNewGameClicked);
        }
        
        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(OnResumeClicked);
            
            // Show/hide resume button based on save file
            bool hasSave = SaveSystem.HasSaveFile();
            resumeButton.gameObject.SetActive(hasSave);
        }
        
        if (quitButton != null)
        {
            quitButton.onClick.AddListener(OnQuitClicked);
        }
        
        // Clean up old game progress
        if (GameProgress.Instance != null)
        {
            Destroy(GameProgress.Instance.gameObject);
        }
    }
    
    void OnNewGameClicked()
    {
        // Delete any existing save
        SaveSystem.DeleteSave();
        
        // Disable buttons
        if (playButton != null) playButton.interactable = false;
        if (resumeButton != null) resumeButton.interactable = false;
        if (quitButton != null) quitButton.interactable = false;
        
        // Create fresh GameProgress for new game
        CreateGameProgress();
        
        // Load first level
        SceneManager.LoadScene(firstLevelScene);
    }
    
    void OnResumeClicked()
    {
        SaveData save = SaveSystem.LoadGame();
        
        if (save == null || !save.hasActiveSave)
        {
            return;
        }
        
        // Disable buttons
        if (playButton != null) playButton.interactable = false;
        if (resumeButton != null) resumeButton.interactable = false;
        if (quitButton != null) quitButton.interactable = false;
        
        // Create GameProgress and restore data BEFORE loading scene
        CreateAndRestoreGameProgress(save);
        
        // Load the saved scene
        SceneManager.LoadScene(save.currentScene);
    }
    
    void CreateGameProgress()
    {
        // Create fresh GameProgress GameObject
        GameObject gpObject;
        
        if (gameProgressPrefab != null)
        {
            gpObject = Instantiate(gameProgressPrefab);
        }
        else
        {
            // Create manually if no prefab
            gpObject = new GameObject("GameProgress");
            gpObject.AddComponent<GameProgress>();
        }
        
        // Make it persist across scenes
        DontDestroyOnLoad(gpObject);
        
        Debug.Log("Fresh GameProgress created for new game");
    }
    
    void CreateAndRestoreGameProgress(SaveData save)
    {
        // Create GameProgress GameObject
        GameObject gpObject;
        
        if (gameProgressPrefab != null)
        {
            gpObject = Instantiate(gameProgressPrefab);
        }
        else
        {
            // Create manually if no prefab
            gpObject = new GameObject("GameProgress");
            gpObject.AddComponent<GameProgress>();
        }
        
        // Make it persist
        DontDestroyOnLoad(gpObject);
        
        // Get the GameProgress component
        GameProgress gp = gpObject.GetComponent<GameProgress>();
        if (gp != null)
        {
            StartCoroutine(RestoreAfterAwake(save));
        }
    }
    
    IEnumerator RestoreAfterAwake(SaveData save)
    {
        // Wait one frame for Awake() to execute
        yield return null;
        
        // Now restore the data
        SaveSystem.RestoreGameProgress(save);
        
        Debug.Log("GameProgress created and restored from save");
    }
    
    void OnQuitClicked()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}