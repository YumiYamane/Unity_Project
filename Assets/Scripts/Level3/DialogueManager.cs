using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using CharacterMovement;

public class DialogueManager : MonoBehaviour
{
    [System.Serializable]
    public class DialogueLine
    {
        public string speaker;
        [TextArea(2, 4)]
        public string text;
        public bool hasChoices = false;
        public List<Choice> choices = new List<Choice>();
        
        [Header("Manual Jump (optional)")]
        public bool jumpToNextLine = false;
        public int jumpToIndex = -1;
    }

    [System.Serializable]
    public class Choice
    {
        public string choiceText;
        public int nextDialogueIndex;
        public string choiceTag;
    }

    [Header("UI References")]
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI speakerNameText;
    public GameObject dialogueBox;
    public Image hikariSprite;
    public Image koSprite;
    public GameObject continueIndicator;

    [Header("Choice System")]
    public GameObject choicePanel;
    public GameObject choiceButtonPrefab;
    public Transform choiceContainer;

    [Header("Dialogue")]
    public List<DialogueLine> dialogue;

    [Header("Settings")]
    public float typingSpeed = 0.03f;
    
    [Header("Player Control")]
    public MonoBehaviour playerMovementScript;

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
                            EndDialogue();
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
                EndDialogue();
            }
        }
    }

    public void StartDialogue()
    {
        dialogueStarted = true;
        dialogueBox.SetActive(true);
        choicePanel.SetActive(false);
        playerChoices.Clear();
        
        if (playerMovementScript != null)
        {
            CharacterMovementController controller = playerMovementScript as CharacterMovementController;
            if (controller == null)
                controller = playerMovementScript.GetComponent<CharacterMovementController>();

            if (controller != null)
                controller.movementLocked = true;
        }
        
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
                Choice capturedChoice = choice;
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
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        dialogueBox.SetActive(false);
        if (playerMovementScript != null)
        {
            CharacterMovementController controller = playerMovementScript as CharacterMovementController;
            if (controller == null)
                controller = playerMovementScript.GetComponent<CharacterMovementController>();
        
            if (controller != null)
                controller.movementLocked = false;
        }
        
        // Save choices to GameProgress
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.RecordDialogueChoices(playerChoices);
            Debug.Log("Dialogue choices saved to GameProgress");
        }
        
        if (Level3Manager.Instance != null)
        {
            Level3Manager.Instance.OnDialogueComplete();
        }
        else
        {
            Debug.LogError("Level3Manager not found! Cannot complete level.");
        }
    }
}