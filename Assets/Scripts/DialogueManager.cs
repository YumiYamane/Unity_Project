using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    [System.Serializable]
    public class DialogueLine
    {
        public string speaker; // "Hikari" or "Kō"
        [TextArea(2, 4)]
        public string text;
        public bool hasChoices = false; // Does this line have player choices?
        public List<Choice> choices = new List<Choice>(); // Choices for THIS line
        
        [Header("Manual Jump (optional)")]
        public bool jumpToNextLine = false; // NEW!
        public int jumpToIndex = -1; // NEW! Where to jump after this line
    }

    [System.Serializable]
    public class Choice
    {
        public string choiceText;
        public int nextDialogueIndex; // Which dialogue line to jump to
        public string choiceTag; // Tag for tracking (e.g., "kind", "curious", "brave")
    }

    [Header("UI References")]
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI speakerNameText;
    public GameObject dialogueBox;
    public Image hikariSprite;
    public Image koSprite;
    public GameObject continueIndicator;

    [Header("Choice System")]
    public GameObject choicePanel; // Panel that holds choice buttons
    public GameObject choiceButtonPrefab; // Button prefab for choices
    public Transform choiceContainer; // Where buttons spawn

    [Header("Dialogue")]
    public List<DialogueLine> dialogue;

    [Header("Settings")]
    public float typingSpeed = 0.03f;
    public string nextSceneName = "Final Scene";

    private int currentLine = 0;
    private bool isTyping = false;
    private bool dialogueStarted = false;
    private bool waitingForChoice = false;

    // Track player choices for the final message
    public static List<string> playerChoices = new List<string>();

    void Update()
    {
        if (!dialogueStarted || waitingForChoice) return;
    
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                // Skip typing
                StopAllCoroutines();
                dialogueText.text = dialogue[currentLine].text;
                isTyping = false;
            
                if (dialogue[currentLine].hasChoices)
                {
                    ShowChoices();
                }
                else
                {
                    continueIndicator.SetActive(true);
                }
            }
            else if (currentLine < dialogue.Count - 1)
            {
                if (dialogue[currentLine].hasChoices)
                {
                    ShowChoices();
                }
                else
                {
                    // Check for manual jump
                    if (dialogue[currentLine].jumpToNextLine)
                    {
                        if (dialogue[currentLine].jumpToIndex == -1)
                        {
                            // Jump to -1 means END dialogue
                            StartCoroutine(EndDialogue());
                            return;
                        }
                        else if (dialogue[currentLine].jumpToIndex >= 0)
                        {
                            // Jump to specified line
                            currentLine = dialogue[currentLine].jumpToIndex;
                        }
                        else
                        {
                            // Normal: next line
                            currentLine++;
                        }
                    }
                    else
                    {
                        // Normal: next line
                        currentLine++;
                    }
                    StartCoroutine(ShowLine());
                }
            }
            else
            {
                // End dialogue (reached last line)
                StartCoroutine(EndDialogue());
            }
        }
    }
    
    public void StartDialogue()
    {
        dialogueStarted = true;
        dialogueBox.SetActive(true);
        choicePanel.SetActive(false);
        playerChoices.Clear(); // Reset choices for new playthrough
        StartCoroutine(ShowLine());
    }

    IEnumerator ShowLine()
    {
        continueIndicator.SetActive(false);
        waitingForChoice = false;
    
        DialogueLine line = dialogue[currentLine];
        speakerNameText.text = line.speaker;
    
        // Highlight speaker
        if (line.speaker == "Hikari")
        {
            hikariSprite.color = Color.white;
            koSprite.color = new Color(1f, 1f, 1f, 0.5f);
        }
        else
        {
            hikariSprite.color = new Color(1f, 1f, 1f, 0.5f);
            koSprite.color = Color.white;
        }
    
        // Type text
        dialogueText.text = "";
        isTyping = true;
    
        foreach (char c in line.text)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    
        isTyping = false;
    
        // Check if this line has choices
        if (line.hasChoices)
        {
            ShowChoices();
        }
        else
        {
            continueIndicator.SetActive(true);
        }
    }

    void ShowChoices()
    {
        waitingForChoice = true;
        continueIndicator.SetActive(false);
        choicePanel.SetActive(true);
        
        // Clear existing buttons
        foreach (Transform child in choiceContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Get choices for current line
        DialogueLine currentDialogue = dialogue[currentLine];
        
        if (currentDialogue.choices != null && currentDialogue.choices.Count > 0)
        {
            foreach (Choice choice in currentDialogue.choices)
            {
                // Create button
                GameObject buttonObj = Instantiate(choiceButtonPrefab, choiceContainer);
                
                // Set button text
                TextMeshProUGUI buttonText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
                if (buttonText != null)
                {
                    buttonText.text = choice.choiceText;
                }
                
                // Add click listener
                Button button = buttonObj.GetComponent<Button>();
                Choice capturedChoice = choice; // Capture for lambda
                button.onClick.AddListener(() => OnChoiceSelected(capturedChoice));
            }
        }
    }

    void OnChoiceSelected(Choice choice)
    {
        // Record the choice
        playerChoices.Add(choice.choiceTag);
        Debug.Log("Player chose: " + choice.choiceTag);
        
        // Hide choices
        choicePanel.SetActive(false);
        waitingForChoice = false;
        
        // Jump to next dialogue
        if (choice.nextDialogueIndex >= 0 && choice.nextDialogueIndex < dialogue.Count)
        {
            currentLine = choice.nextDialogueIndex;
            StartCoroutine(ShowLine());
        }
        else
        {
            // End dialogue if no valid next index
            StartCoroutine(EndDialogue());
        }
    }

    IEnumerator EndDialogue()
    {
        continueIndicator.SetActive(false);
        
        // Save choices to GameProgress
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.RecordDialogueChoices(playerChoices);
        }
        
        yield return new WaitForSeconds(1f);
        
        // Fade out (optional)
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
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
        
        SceneManager.LoadScene(nextSceneName);
    }
}