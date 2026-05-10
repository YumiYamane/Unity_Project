using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CinematicIntroManager : MonoBehaviour
{
    // ── Scriptable Object ─────────────────────────────────────────────────────
    [Header("Dialogue Content")]
    [Tooltip("The ScriptableObject that contains this scene's dialogue lines.")]
    public SceneDialogueData dialogueData;

    // ── UI References ─────────────────────────────────────────────────────────
    [Header("UI References")]
    [Tooltip("Full-screen panel that darkens the background during the intro.")]
    public CanvasGroup introPanel;

    [Tooltip("Text element showing 'Narrator', 'Hikari', or 'Kō'.")]
    public TextMeshProUGUI speakerLabel;

    [Tooltip("Text element where lines appear with the typewriter effect.")]
    public TextMeshProUGUI dialogueText;

    [Tooltip("Small portrait image — shown when Hikari speaks, hidden otherwise.")]
    public Image hikariPortrait;

    [Tooltip("Small portrait image — shown when Kō speaks, hidden otherwise.")]
    public Image koPortrait;

    [Tooltip("Optional: a decorative line/rule that separates speaker from text.")]
    public GameObject speakerDivider;

    [Tooltip("'Tap to continue' hint shown after each line finishes typing.")]
    public GameObject continueHint;

    // ── Gameplay Root ─────────────────────────────────────────────────────────
    [Header("Gameplay")]
    [Tooltip("Parent GameObject that holds all gameplay objects. Disabled until intro ends.")]
    public GameObject gameplayRoot;

    // ── Timing & Feel ────────────────────────────────────────────────────────
    [Header("Timing")]
    [Tooltip("Characters per second for the typewriter effect.")]
    [Range(20f, 120f)]
    public float defaultTypewriterSpeed = 40f;

    [Tooltip("Duration of the fade-in at the start of the intro.")]
    public float fadeInDuration = 0.8f;

    [Tooltip("Duration of the fade-out after the last line.")]
    public float fadeOutDuration = 1.0f;

    [Tooltip("If true the player can tap/click to skip typewriter animation and go to next line immediately.")]
    public bool allowTapToAdvance = true;
    
    public Color narratorColor   = new Color(0.85f, 0.85f, 0.85f);

    // ── Private state ────────────────────────────────────────────────────────
    private bool _skipTyping      = false;
    private bool _advanceLine     = false;
    private bool _introFinished   = false;
    private Coroutine _introCoroutine;

    // ─────────────────────────────────────────────────────────────────────────

    void Start()
    {
        // Make sure gameplay is hidden until the intro completes
        if (gameplayRoot != null)
            gameplayRoot.SetActive(false);

        if (introPanel != null)
        {
            introPanel.alpha          = 0f;
            introPanel.interactable   = true;
            introPanel.blocksRaycasts = true;
        }

        if (continueHint != null)
            continueHint.SetActive(false);

        SetPortraitsVisible(DialogueLine.Speaker.Narrator);

        if (dialogueData != null && dialogueData.lines != null && dialogueData.lines.Length > 0)
            _introCoroutine = StartCoroutine(RunIntro());
        else
            EndIntro();
    }

    void Update()
    {
        if (_introFinished) return;
        if (!allowTapToAdvance) return;

        // Any mouse click or touch counts as an advance
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            if (!_skipTyping)
                _skipTyping = true;   // first tap: finish current line instantly
            else
                _advanceLine = true;  // second tap: move to next line
        }
    }

    // ── Main coroutine ───────────────────────────────────────────────────────

    private IEnumerator RunIntro()
    {
        // 1. Fade in the intro panel
        yield return StartCoroutine(FadePanel(0f, 1f, fadeInDuration));

        // 2. Play each line
        foreach (DialogueLine line in dialogueData.lines)
        {
            _skipTyping  = false;
            _advanceLine = false;

            // Speaker label
            UpdateSpeakerLabel(line.speaker);
            SetPortraitsVisible(line.speaker);

            // Clear dialogue text
            if (dialogueText != null)
                dialogueText.text = "";

            // Typewriter
            float speed = (line.typewriterSpeedOverride > 0f)
                ? line.typewriterSpeedOverride
                : defaultTypewriterSpeed;

            yield return StartCoroutine(TypewriterEffect(line.text, speed));

            // Show continue hint
            if (continueHint != null)
                continueHint.SetActive(true);

            // Wait for tap or automatic pause
            float timer = 0f;
            while (!_advanceLine && timer < line.pauseAfter)
            {
                timer += Time.deltaTime;
                // After typing finishes, a single tap should advance immediately
                if (_skipTyping && Input.GetMouseButtonDown(0))
                {
                    _advanceLine = true;
                    break;
                }
                yield return null;
            }

            if (continueHint != null)
                continueHint.SetActive(false);
        }

        // Small breath before fade-out
        yield return new WaitForSeconds(0.3f);

        // 3. Fade out
        yield return StartCoroutine(FadePanel(1f, 0f, fadeOutDuration));

        EndIntro();
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private IEnumerator TypewriterEffect(string fullText, float charsPerSec)
    {
        if (dialogueText == null) yield break;

        float interval = 1f / charsPerSec;
        dialogueText.text = "";

        for (int i = 0; i < fullText.Length; i++)
        {
            if (_skipTyping)
            {
                dialogueText.text = fullText;
                yield break;
            }

            dialogueText.text += fullText[i];
            yield return new WaitForSeconds(interval);
        }

        // Finished naturally — allow a single tap to advance now
        _skipTyping = true;
    }

    private IEnumerator FadePanel(float from, float to, float duration)
    {
        if (introPanel == null) yield break;

        float elapsed = 0f;
        introPanel.alpha = from;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            introPanel.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        introPanel.alpha = to;

        // When fully transparent, stop blocking raycasts
        if (to <= 0f)
        {
            introPanel.interactable   = false;
            introPanel.blocksRaycasts = false;
        }
    }

    private void UpdateSpeakerLabel(DialogueLine.Speaker speaker)
    {
        if (speakerLabel == null) return;

        switch (speaker)
        {
            case DialogueLine.Speaker.Narrator:
                speakerLabel.text  = ""; 
                if (speakerDivider != null) speakerDivider.SetActive(false);
                break;

            case DialogueLine.Speaker.Hikari:
                speakerLabel.text  = "Hikari";
                if (speakerDivider != null) speakerDivider.SetActive(true);
                break;

            case DialogueLine.Speaker.Ko:
                speakerLabel.text  = "Kō";
                if (speakerDivider != null) speakerDivider.SetActive(true);
                break;
        }

        if (dialogueText != null)
        {
            dialogueText.color = (speaker == DialogueLine.Speaker.Narrator)
                ? narratorColor
                : Color.white;
        }
    }

    private void SetPortraitsVisible(DialogueLine.Speaker speaker)
    {
        if (hikariPortrait != null)
            hikariPortrait.gameObject.SetActive(speaker == DialogueLine.Speaker.Hikari);

        if (koPortrait != null)
            koPortrait.gameObject.SetActive(speaker == DialogueLine.Speaker.Ko);
    }

    private void EndIntro()
    {
        _introFinished = true;

        if (introPanel != null)
        {
            introPanel.alpha          = 0f;
            introPanel.interactable   = false;
            introPanel.blocksRaycasts = false;
        }

        if (gameplayRoot != null)
            gameplayRoot.SetActive(true);
    }
    
    public void SkipIntro()
    {
        if (_introCoroutine != null)
            StopCoroutine(_introCoroutine);

        EndIntro();
    }
}
