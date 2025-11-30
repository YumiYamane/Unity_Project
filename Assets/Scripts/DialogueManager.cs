using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro; // ADD THIS LINE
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
    }

    [Header("UI References")]
    public TextMeshProUGUI dialogueText; // CHANGED from Text
    public TextMeshProUGUI speakerNameText; // CHANGED from Text
    public GameObject dialogueBox;
    public Image hikariSprite;
    public Image koSprite;
    public GameObject continueIndicator; // Can be TextMeshProUGUI or Image

    [Header("Dialogue")]
    public List<DialogueLine> dialogue;

    [Header("Settings")]
    public float typingSpeed = 0.03f;

    private int currentLine = 0;
    private bool isTyping = false;
    private bool dialogueStarted = false;

    void Update()
    {
        if (!dialogueStarted) return;
        
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                // Skip typing
                StopAllCoroutines();
                dialogueText.text = dialogue[currentLine].text;
                isTyping = false;
                continueIndicator.SetActive(true);
            }
            else if (currentLine < dialogue.Count - 1)
            {
                // Next line
                currentLine++;
                StartCoroutine(ShowLine());
            }
            else
            {
                // End dialogue
                StartCoroutine(EndDialogue());
            }
        }
    }

    public void StartDialogue()
    {
        dialogueStarted = true;
        dialogueBox.SetActive(true);
        StartCoroutine(ShowLine());
    }

    IEnumerator ShowLine()
    {
        continueIndicator.SetActive(false);
        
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
        continueIndicator.SetActive(true);
    }

    IEnumerator EndDialogue()
    {
        continueIndicator.SetActive(false);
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
        
        SceneManager.LoadScene("Final Scene");
    }
}