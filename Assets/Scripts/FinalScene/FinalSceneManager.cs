using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FinalSceneManager : MonoBehaviour
{
    public static FinalSceneManager Instance;
    
    [Header("References")]
    public FinalMessage finalMessage;
    
    [Header("Pages")]
    public GameObject messagePage;
    public GameObject statsPage;
    
    [Header("Settings")]
    public string mainMenuScene = "Main Menu";
    public float pageTransitionDuration = 0.5f;
    
    [Header("Audio")]
    public AudioSource allGreenWinAudio;
    
    private bool onStatsPage = false;
    
    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        // Ensure correct page is shown
        if (messagePage != null)
            messagePage.SetActive(true);
        
        if (statsPage != null)
            statsPage.SetActive(false);
        
        if (GameProgress.Instance != null &&
            GameProgress.Instance.allWheelsGreen &&
            allGreenWinAudio != null)
        {
            allGreenWinAudio.Play();
        }
        
        CanvasGroup messageCanvas = messagePage.GetComponent<CanvasGroup>();
        if (messageCanvas == null)
            messageCanvas = messagePage.AddComponent<CanvasGroup>();

        messageCanvas.alpha = 0f;
        StartCoroutine(FadeInMessageText(messageCanvas, 1.2f));
    }
    
    public IEnumerator FadeInMessageText(CanvasGroup canvas, float duration)
    {
        canvas.alpha = 0f;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvas.alpha = Mathf.Lerp(0f, 1f, elapsed / duration);
            yield return null;
        }

        canvas.alpha = 1f;
    }
    
    public void TransitionToStatsPage()
    {
        StartCoroutine(ShowStatsPage());
    }
    
    IEnumerator ShowStatsPage()
    {
        // Fade out message page
        CanvasGroup messageCanvas = messagePage.GetComponent<CanvasGroup>();
        if (messageCanvas != null)
        {
            float elapsed = 0f;
            while (elapsed < pageTransitionDuration)
            {
                elapsed += Time.deltaTime;
                messageCanvas.alpha = 1f - (elapsed / pageTransitionDuration);
                yield return null;
            }
        }
        
        // Hide message page
        messagePage.SetActive(false);
        
        // Show stats page
        statsPage.SetActive(true);
        
        // Fade in stats page
        CanvasGroup statsCanvas = statsPage.GetComponent<CanvasGroup>();
        if (statsCanvas == null)
            statsCanvas = statsPage.AddComponent<CanvasGroup>();
        
        statsCanvas.alpha = 0f;
        float elapsed2 = 0f;
        while (elapsed2 < pageTransitionDuration)
        {
            elapsed2 += Time.deltaTime;
            statsCanvas.alpha = elapsed2 / pageTransitionDuration;
            yield return null;
        }
        
        yield return new WaitForSeconds(0.3f);
        
        // Tell FinalMessage to display stats
        if (finalMessage != null)
        {
            finalMessage.DisplayStatsOnPage();
        }
        
        onStatsPage = true;
    }
    
    public void ReturnToMainMenu()
    {
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.allWheelsGreen = false;
        }
        StartCoroutine(ReturnToMainMenuCoroutine());
    }
    
    IEnumerator ReturnToMainMenuCoroutine()
    {
        // Fade out current page
        GameObject currentPage = onStatsPage ? statsPage : messagePage;
        CanvasGroup canvasGroup = currentPage.GetComponent<CanvasGroup>();
        
        if (canvasGroup != null)
        {
            float elapsed = 0f;
            while (elapsed < 1f)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = 1f - elapsed;
                yield return null;
            }
        }
        
        yield return new WaitForSeconds(0.5f);
        
        // Clear save file (game completed)
        SaveSystem.DeleteSave();
        
        // Clean up GameProgress
        if (GameProgress.Instance != null)
            Destroy(GameProgress.Instance.gameObject);
        
        // Return to main menu
        SceneManager.LoadScene(mainMenuScene);
    }
    
    public bool IsOnStatsPage()
    {
        return onStatsPage;
    }
}