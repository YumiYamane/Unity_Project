using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using CharacterMovement;

public class Level4DialogueManager : MonoBehaviour
{
    [System.Serializable]
    public class DialogueLine
    {
        public string speaker;

        [TextArea(2, 4)]
        public string text;

        [Header("Manual Jump (optional)")]
        public bool jumpToNextLine = false;
        public int jumpToIndex = -1;
    }

    public enum DialoguePhase
    {
        None,
        Intro,
        Ending
    }

    [Header("UI References")]
    public TextMeshProUGUI dialogueText;
    public TextMeshProUGUI speakerNameText;
    public GameObject dialogueBox;
    public Image hikariSprite;
    public Image koSprite;
    public GameObject continueIndicator;

    [Header("Intro Dialogue")]
    public List<DialogueLine> introDialogue = new List<DialogueLine>();

    [Header("Ending Dialogue")]
    public List<DialogueLine> endingDialogue = new List<DialogueLine>();

    [Header("Settings")]
    public float typingSpeed = 0.03f;

    [Header("Player Control")]
    public MonoBehaviour playerMovementScript;

    private List<DialogueLine> currentDialogue;
    private int currentLine = 0;
    private bool isTyping = false;
    private bool dialogueStarted = false;
    private DialoguePhase currentPhase = DialoguePhase.None;

    void Update()
    {
        if (!dialogueStarted) return;

        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                StopAllCoroutines();
                dialogueText.text = currentDialogue[currentLine].text;
                isTyping = false;
                continueIndicator.SetActive(true);
            }
            else
            {
                NextLine();
            }
        }
    }

    public void StartIntroDialogue()
    {
        StartDialogue(introDialogue, DialoguePhase.Intro);
    }

    public void StartEndingDialogue()
    {
        StartDialogue(endingDialogue, DialoguePhase.Ending);
    }

    void StartDialogue(List<DialogueLine> dialogueToPlay, DialoguePhase phase)
    {
        if (dialogueToPlay == null || dialogueToPlay.Count == 0)
        {
            Debug.LogWarning($"No dialogue assigned for {phase}.");
            return;
        }

        currentDialogue = dialogueToPlay;
        currentPhase = phase;
        dialogueStarted = true;
        dialogueBox.SetActive(true);
        currentLine = 0;

        LockPlayerMovement(true);
        StartCoroutine(ShowLine());
    }

    IEnumerator ShowLine()
    {
        continueIndicator.SetActive(false);

        DialogueLine line = currentDialogue[currentLine];
        speakerNameText.text = line.speaker;

        // Highlight active speaker
        if (line.speaker == "Hikari")
        {
            hikariSprite.color = Color.white;
            koSprite.color = new Color(1f, 1f, 1f, 0.5f);
        }
        else if (line.speaker == "Kō" || line.speaker == "Ko")
        {
            hikariSprite.color = new Color(1f, 1f, 1f, 0.5f);
            koSprite.color = Color.white;
        }
        else
        {
            hikariSprite.color = new Color(1f, 1f, 1f, 0.7f);
            koSprite.color = new Color(1f, 1f, 1f, 0.7f);
        }

        dialogueText.text = "";
        isTyping = true;

        foreach (char c in line.text)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        continueIndicator.SetActive(true);
    }

    void NextLine()
    {
        DialogueLine line = currentDialogue[currentLine];

        if (line.jumpToNextLine)
        {
            if (line.jumpToIndex == -1)
            {
                EndDialogue();
                return;
            }
            else if (line.jumpToIndex >= 0 && line.jumpToIndex < currentDialogue.Count)
            {
                currentLine = line.jumpToIndex;
                StartCoroutine(ShowLine());
                return;
            }
        }

        currentLine++;

        if (currentLine >= currentDialogue.Count)
        {
            EndDialogue();
        }
        else
        {
            StartCoroutine(ShowLine());
        }
    }

    void EndDialogue()
    {
        dialogueStarted = false;
        dialogueBox.SetActive(false);
        LockPlayerMovement(false);

        if (Level4Manager.Instance != null)
        {
            if (currentPhase == DialoguePhase.Intro)
            {
                Level4Manager.Instance.OnIntroDialogueComplete();
            }
            else if (currentPhase == DialoguePhase.Ending)
            {
                Level4Manager.Instance.OnEndingDialogueComplete();
            }
        }

        currentPhase = DialoguePhase.None;
    }

    void LockPlayerMovement(bool shouldLock)
    {
        if (playerMovementScript == null) return;

        CharacterMovementController controller = playerMovementScript as CharacterMovementController;
        if (controller == null)
            controller = playerMovementScript.GetComponent<CharacterMovementController>();

        if (controller != null)
            controller.movementLocked = shouldLock;
    }
}