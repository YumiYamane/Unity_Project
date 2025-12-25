using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenuManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject settingsPanel;
    public Button settingsButton;
    public Button closeButton;
    
    [Header("Music Selection")]
    public Button previousMusicButton;
    public Button nextMusicButton;
    public TextMeshProUGUI musicNameText;
    
    [Header("Volume Control")]
    public Slider volumeSlider;
    public TextMeshProUGUI volumeText;
    
    private int currentMusicIndex = 0;
    
    void Start()
    {
        // Hide settings panel initially
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        
        // Setup button listeners
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OpenSettings);
        }
        
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseSettings);
        }
        
        if (previousMusicButton != null)
        {
            previousMusicButton.onClick.AddListener(OnPreviousMusic);
        }
        
        if (nextMusicButton != null)
        {
            nextMusicButton.onClick.AddListener(OnNextMusic);
        }
        
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }
        
        // Load current settings
        LoadCurrentSettings();
    }
    
    void LoadCurrentSettings()
    {
        if (MusicManager.Instance != null)
        {
            // Get current music index
            currentMusicIndex = MusicManager.Instance.GetCurrentTrackIndex();
            
            // Update volume slider
            if (volumeSlider != null)
            {
                volumeSlider.value = MusicManager.Instance.GetVolume();
            }
            
            // Update UI
            UpdateMusicUI();
        }
    }
    
    void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
        
        // Refresh settings display
        LoadCurrentSettings();
    }
    
    void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }
    
    void OnPreviousMusic()
    {
        if (MusicManager.Instance == null) return;
        
        int trackCount = MusicManager.Instance.GetTrackCount();
        if (trackCount == 0) return;
        
        currentMusicIndex--;
        if (currentMusicIndex < 0)
        {
            currentMusicIndex = trackCount - 1;
        }
        
        MusicManager.Instance.SetMusicTrack(currentMusicIndex);
        UpdateMusicUI();
    }
    
    void OnNextMusic()
    {
        if (MusicManager.Instance == null) return;
        
        int trackCount = MusicManager.Instance.GetTrackCount();
        if (trackCount == 0) return;
        
        currentMusicIndex++;
        if (currentMusicIndex >= trackCount)
        {
            currentMusicIndex = 0;
        }
        
        MusicManager.Instance.SetMusicTrack(currentMusicIndex);
        UpdateMusicUI();
    }
    
    void OnVolumeChanged(float value)
    {
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.SetVolume(value);
        }
        
        if (volumeText != null)
        {
            volumeText.text = Mathf.RoundToInt(value * 100) + "%";
        }
    }
    
    void UpdateMusicUI()
    {
        if (MusicManager.Instance == null) return;
        
        if (musicNameText != null)
        {
            string trackName = MusicManager.Instance.GetTrackName(currentMusicIndex);
            musicNameText.text = trackName;
        }
        
        // Update button interactability
        int trackCount = MusicManager.Instance.GetTrackCount();
        if (previousMusicButton != null)
        {
            previousMusicButton.interactable = trackCount > 1;
        }
        
        if (nextMusicButton != null)
        {
            nextMusicButton.interactable = trackCount > 1;
        }
    }
}