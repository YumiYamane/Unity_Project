using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Level4Manager : MonoBehaviour
{
    public static Level4Manager Instance;

    [Header("References")]
    public Level4DialogueManager dialogueManager;

    [Header("Scene Transition")]
    public string finalSceneName = "Final Scene";

    private bool introDialogueDone = false;
    private bool endingDialogueDone = false;
    
    public Level4Ko ko;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        SaveData save = SaveSystem.LoadGame();
        if (save != null && save.currentLevel == 4 && GameProgress.Instance != null)
        {
            Debug.Log("Restoring Level 4 progress...");
            SaveSystem.RestoreGameProgress(save);
        }
        
        if (dialogueManager == null)
        {
            dialogueManager = FindObjectOfType<Level4DialogueManager>();
        }
        
        if (ko == null)
            ko = FindObjectOfType<Level4Ko>();
    }

    public void StartIntroDialogue()
    {
        if (dialogueManager != null)
        {
            dialogueManager.StartIntroDialogue();
        }
        else
        {
            Debug.LogError("Level4DialogueManager not found!");
        }
    }

    public void StartEndingDialogue()
    {
        if (dialogueManager != null)
        {
            dialogueManager.StartEndingDialogue();
        }
        else
        {
            Debug.LogError("Level4DialogueManager not found!");
        }
    }

    public void OnIntroDialogueComplete()
    {
        if (introDialogueDone) return;
        introDialogueDone = true;
        
        if (ko != null)
            ko.StartFollowing();

        Debug.Log("Intro dialogue complete. Player can now reach the jewelry box.");
    }
    
    public bool IsIntroDialogueComplete()
    {
        return introDialogueDone;
    }

    public void OnEndingDialogueComplete()
    {
        if (endingDialogueDone) return;
        endingDialogueDone = true;
        
        if (ko != null)
            ko.StopFollowing();

        Debug.Log("Ending dialogue complete! Moving to final scene...");

        SaveSystem.SaveGame("Level4 Echo of the Light", 4);
        StartCoroutine(LoadFinalSceneDelayed());
    }
    
    IEnumerator LoadFinalSceneDelayed()
    {
        yield return new WaitForSeconds(2f);
        LoadFinalScene();
    }

    public void LoadFinalScene()
    {
        if (!string.IsNullOrEmpty(finalSceneName))
        {
            SceneManager.LoadScene(finalSceneName);
        }
        else
        {
            Debug.LogError("Final scene name is not assigned in Level4Manager!");
        }
    }
}