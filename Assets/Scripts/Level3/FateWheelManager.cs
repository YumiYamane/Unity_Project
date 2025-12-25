using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class FateWheelManager : MonoBehaviour
{
    public static FateWheelManager Instance;

    [Header("UI")]
    public GameObject wheelPanel;
    public RectTransform wheelTransform;
    public Button spinButton;
    public Button stopButton;
    public TextMeshProUGUI resultText;

    [Header("Spin Settings")]
    public float spinSpeed = 500f;
    public float deceleration = 300f;

    private float currentSpeed;
    private bool isSpinning;

    void Awake()
    {
        Instance = this;
        wheelPanel.SetActive(false);
    }

    void Update()
    {
        if (isSpinning)
        {
            wheelTransform.Rotate(0, 0, currentSpeed * Time.deltaTime);
            // currentSpeed = Mathf.Max(0, currentSpeed - deceleration * Time.deltaTime);
        }
    }

    public void ShowWheel()
    {
        wheelPanel.SetActive(true);
        resultText.text = "";
        spinButton.interactable = true;
        stopButton.interactable = false;
    }

    public void Spin()
    {
        currentSpeed = spinSpeed + Random.Range(0, 300f);
        isSpinning = true;
        spinButton.interactable = false;
        stopButton.interactable = true;
    }

    public void Stop()
    {
        isSpinning = false;
        stopButton.interactable = false;

        DetermineOutcome();
    }

    void DetermineOutcome()
    {
        float angle = wheelTransform.eulerAngles.z;
        float correctedAngle = (360f - angle) % 360f;

        // 3 equal slices: 0–120, 120–240, 240–360
        if (correctedAngle < 120f)
        {
            resultText.text = "Fate turns cold...";
            resultText.color = Color.red;
            StartCoroutine(WorstOutcome());
        }
        else if (correctedAngle < 240f)
        {
            resultText.text = "A second chance...";
            resultText.color = new Color(1f, 0.8f, 0.2f);
            StartCoroutine(MiddleOutcome());
        }
        else
        {
            resultText.text = "The stars smile upon you ^_^";
            resultText.color = Color.green;
            StartCoroutine(BestOutcome());
        }
        Debug.Log($"Raw Z: {angle}, Corrected: {correctedAngle}");
    }

    IEnumerator WorstOutcome()
    {
        yield return new WaitForSeconds(3f);
        SaveSystem.DeleteSave();
        GameProgress.Instance.ResetProgress();
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level1 Falling Stars");
    }

    IEnumerator MiddleOutcome()
    {
        yield return new WaitForSeconds(3f);

        // Keep Level 1, reset everything else
        GameProgress.Instance.envelopesFound = 0;
        GameProgress.Instance.level2CompletionTime = 0f;
        GameProgress.Instance.musicPlayed = false;
        GameProgress.Instance.dialogueChoices.Clear();
        GameProgress.Instance.level3CompletionTime = 0f;

        SaveSystem.SaveGame("Level2 Place of Reunion", 2);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level2 Place of Reunion");
    }

    IEnumerator BestOutcome()
    {
        yield return new WaitForSeconds(3f);
        SaveSystem.SaveGame("Final Scene", 4);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Final Scene");
    }
}
