using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;

    [Header("UI")]
    public GameObject pausePanel;

    public bool IsPaused { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // ESC works in build
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (IsPaused)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void SaveAndQuit()
    {
        SaveSystem.SaveGame(
            SceneManager.GetActiveScene().name,
            GetCurrentLevel()
        );

        Time.timeScale = 1f;
        Application.Quit();
    }

    int GetCurrentLevel()
    {
        string scene = SceneManager.GetActiveScene().name;
        if (scene.Contains("Level1 Falling Stars")) return 1;
        if (scene.Contains("Level2 Place of Reunion")) return 2;
        if (scene.Contains("Level3 Echo of the Light")) return 3;
        return 0;
    }
}