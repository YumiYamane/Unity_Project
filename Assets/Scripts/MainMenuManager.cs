using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI References")]
    public Button playButton;
    public Button quitButton;
    
    [Header("Settings")]
    public string firstLevelScene = "Level1 Falling Stars";
    public float fadeDuration = 1f;
    
    void Start()
    {
        // Setup buttons
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayClicked);
        
        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);
        
        // Make sure GameProgress from previous playthrough is destroyed
        if (GameProgress.Instance != null)
        {
            Destroy(GameProgress.Instance.gameObject);
        }
    }
    
    void OnPlayClicked()
    {
        StartCoroutine(StartGame());
    }
    
    IEnumerator StartGame()
    {
        // Disable buttons
        if (playButton != null) playButton.interactable = false;
        if (quitButton != null) quitButton.interactable = false;
        
        yield return new WaitForSeconds(0.3f);
        
        // Load first level
        SceneManager.LoadScene(firstLevelScene);
    }
    void OnQuitClicked()
    {
        Debug.Log("Quitting game...");
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}