using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Music Tracks")]
    public AudioClip[] backgroundMusicTracks; // Array of different music options
    
    [Header("Settings")]
    public float defaultVolume = 0.5f;
    
    private AudioSource audioSource;
    private int currentTrackIndex = 0;

    void Awake()
    {
        // Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Setup AudioSource
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.loop = true;
            audioSource.playOnAwake = false;
            
            // Load settings and apply
            LoadAndApplySettings();
        }
        else
        {
            Destroy(gameObject); // Only one instance allowed
        }
    }
    
    void LoadAndApplySettings()
    {
        GameSettingsData settings = GameSettings.CurrentSettings;
        
        // Set volume
        audioSource.volume = settings.musicVolume;
        
        // Set music track
        currentTrackIndex = settings.selectedMusicIndex;
        
        // Validate track index
        if (backgroundMusicTracks != null && backgroundMusicTracks.Length > 0)
        {
            currentTrackIndex = Mathf.Clamp(currentTrackIndex, 0, backgroundMusicTracks.Length - 1);
            audioSource.clip = backgroundMusicTracks[currentTrackIndex];
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("No background music tracks assigned!");
        }
    }
    
    // Change music track
    public void SetMusicTrack(int index)
    {
        if (backgroundMusicTracks == null || backgroundMusicTracks.Length == 0)
        {
            Debug.LogWarning("No background music tracks available!");
            return;
        }
        
        index = Mathf.Clamp(index, 0, backgroundMusicTracks.Length - 1);
        
        if (index == currentTrackIndex)
            return; // Already playing this track
        
        currentTrackIndex = index;
        
        // Save to settings
        GameSettings.SetSelectedMusic(index);
        
        // Switch track
        audioSource.clip = backgroundMusicTracks[currentTrackIndex];
        audioSource.Play();
        
        Debug.Log($"Switched to music track {index}");
    }
    
    public void SetVolume(float newVolume)
    {
        newVolume = Mathf.Clamp01(newVolume);
        audioSource.volume = newVolume;
        
        // Save to settings
        GameSettings.SetMusicVolume(newVolume);
    }
    
    public float GetVolume()
    {
        return audioSource != null ? audioSource.volume : defaultVolume;
    }
    
    public int GetCurrentTrackIndex()
    {
        return currentTrackIndex;
    }
    
    public int GetTrackCount()
    {
        return backgroundMusicTracks != null ? backgroundMusicTracks.Length : 0;
    }
    
    public string GetTrackName(int index)
    {
        if (backgroundMusicTracks != null && index >= 0 && index < backgroundMusicTracks.Length && backgroundMusicTracks[index] != null)
        {
            return backgroundMusicTracks[index].name;
        }
        return "Unknown";
    }
    
    public void PauseMusic() => audioSource.Pause();
    public void ResumeMusic() => audioSource.UnPause();
}