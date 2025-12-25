using UnityEngine;
using System.IO;

[System.Serializable]
public class GameSettingsData
{
    public int selectedMusicIndex = 0;
    public float musicVolume = 0.5f;
}

public static class GameSettings
{
    private static string SettingsPath => Application.persistentDataPath + "/gamesettings.json";
    private static GameSettingsData _currentSettings;
    
    // Get current settings (loads if not loaded)
    public static GameSettingsData CurrentSettings
    {
        get
        {
            if (_currentSettings == null)
            {
                LoadSettings();
            }
            return _currentSettings;
        }
    }
    
    // Save settings to file
    public static void SaveSettings()
    {
        if (_currentSettings == null)
        {
            _currentSettings = new GameSettingsData();
        }
        
        string json = JsonUtility.ToJson(_currentSettings, true);
        File.WriteAllText(SettingsPath, json);
        
        Debug.Log($"Settings saved! Music Index: {_currentSettings.selectedMusicIndex}, Volume: {_currentSettings.musicVolume}");
    }
    
    // Load settings from file
    public static void LoadSettings()
    {
        if (File.Exists(SettingsPath))
        {
            string json = File.ReadAllText(SettingsPath);
            _currentSettings = JsonUtility.FromJson<GameSettingsData>(json);
            Debug.Log($"Settings loaded! Music Index: {_currentSettings.selectedMusicIndex}");
        }
        else
        {
            // Create default settings
            _currentSettings = new GameSettingsData();
            Debug.Log("No settings file found, using defaults");
        }
    }
    
    // Set selected music
    public static void SetSelectedMusic(int index)
    {
        CurrentSettings.selectedMusicIndex = index;
        SaveSettings();
    }
    
    // Set music volume
    public static void SetMusicVolume(float volume)
    {
        CurrentSettings.musicVolume = Mathf.Clamp01(volume);
        SaveSettings();
    }
}