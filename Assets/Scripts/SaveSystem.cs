using UnityEngine;
using System.IO;

[System.Serializable]
public class SaveData
{
    // Current progress
    public string currentScene;
    public int currentLevel; // 1, 2, 3, or 4 (final)
    
    // Level 1 data
    public int starsCollected;
    public int totalStars;
    public float level1Time;
    
    // Level 2 data
    public int envelopesFound;
    public int totalEnvelopes;
    public float level2Time;
    public bool musicPlayed;
    
    // Level 3 data
    public string[] dialogueChoices;
    public bool level3DialogueComplete;
    public bool level3MazeUnlocked;
    public bool allWheelsGreen;
    public float level3Time;
    public int level3FinalPoints;
    public float level3RemainingLife;
    
    // Game state
    public bool hasActiveSave;
}

public static class SaveSystem
{
    private static string SavePath => Application.persistentDataPath + "/savegame.json";
    
    // Save current game state
    public static void SaveGame(string sceneName, int level)
    {
        Debug.Log(Application.persistentDataPath);
        SaveData data = new SaveData();
        data.currentScene = sceneName;
        data.currentLevel = level;
        data.hasActiveSave = true;
        
        // Copy data from GameProgress if it exists
        if (GameProgress.Instance != null)
        {
            data.starsCollected = GameProgress.Instance.starsCollected;
            data.totalStars = GameProgress.Instance.totalStars;
            data.level1Time = GameProgress.Instance.level1CompletionTime;
            
            data.envelopesFound = GameProgress.Instance.envelopesFound;
            data.totalEnvelopes = GameProgress.Instance.totalEnvelopes;
            data.level2Time = GameProgress.Instance.level2CompletionTime;
            data.musicPlayed = GameProgress.Instance.musicPlayed;
            
            data.dialogueChoices = GameProgress.Instance.dialogueChoices.ToArray();
            data.level3DialogueComplete = GameProgress.Instance.level3DialogueComplete;
            data.level3MazeUnlocked = GameProgress.Instance.level3MazeUnlocked;
            data.allWheelsGreen = GameProgress.Instance.allWheelsGreen;
            data.level3Time = GameProgress.Instance.level3CompletionTime;
            data.level3FinalPoints = GameProgress.Instance.level3FinalPoints;
            data.level3RemainingLife = GameProgress.Instance.level3RemainingLife;
        }
        
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        
        Debug.Log($"Game saved! Scene: {sceneName}, Level: {level}");
    }
    
    // Load saved game
    public static SaveData LoadGame()
    {
        if (!HasSaveFile())
        {
            Debug.Log("No save file found");
            return null;
        }
        
        string json = File.ReadAllText(SavePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        
        Debug.Log($"Game loaded! Scene: {data.currentScene}, Level: {data.currentLevel}");
        return data;
    }
    
    // Restore GameProgress from save data
    public static void RestoreGameProgress(SaveData data)
    {
        if (GameProgress.Instance == null)
        {
            Debug.LogError("GameProgress.Instance is null! Cannot restore.");
            return;
        }
        
        GameProgress.Instance.starsCollected = data.starsCollected;
        GameProgress.Instance.totalStars = data.totalStars;
        GameProgress.Instance.level1CompletionTime = data.level1Time;
        
        GameProgress.Instance.envelopesFound = data.envelopesFound;
        GameProgress.Instance.totalEnvelopes = data.totalEnvelopes;
        GameProgress.Instance.level2CompletionTime = data.level2Time;
        GameProgress.Instance.musicPlayed = data.musicPlayed;
        
        GameProgress.Instance.dialogueChoices.Clear();
        if (data.dialogueChoices != null)
        {
            foreach (string choice in data.dialogueChoices)
            {
                GameProgress.Instance.dialogueChoices.Add(choice);
            }
        }
        GameProgress.Instance.level3DialogueComplete = data.level3DialogueComplete;
        GameProgress.Instance.level3MazeUnlocked = data.level3MazeUnlocked;
        GameProgress.Instance.allWheelsGreen = data.allWheelsGreen;
        GameProgress.Instance.level3CompletionTime = data.level3Time;
        GameProgress.Instance.level3FinalPoints = data.level3FinalPoints;
        GameProgress.Instance.level3RemainingLife = data.level3RemainingLife;
        
        Debug.Log("GameProgress restored from save data");
    }
    
    // Check if save file exists
    public static bool HasSaveFile()
    {
        return File.Exists(SavePath);
    }
    
    // Delete save file (for new game)
    public static void DeleteSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
            Debug.Log("Save file deleted");
        }
    }
    
    // Get save info without loading
    public static SaveData GetSaveInfo()
    {
        if (!HasSaveFile())
            return null;
        
        string json = File.ReadAllText(SavePath);
        return JsonUtility.FromJson<SaveData>(json);
    }
}
