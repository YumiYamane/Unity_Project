using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class ThreeWheelFateManager : MonoBehaviour
{
    public static ThreeWheelFateManager Instance;

    [System.Serializable]
    public class WheelData
    {
        public GameObject containerObject;
        public RectTransform wheelTransform;
        public Button spinButton;
        public Button stopButton;
        public TextMeshProUGUI outcomeText;
        public Image wheelImage; // The actual wheel sprite image
        public Image arrowImage; 
        
        [HideInInspector] public float currentSpeed;
        [HideInInspector] public bool isSpinning;
        [HideInInspector] public bool isCompleted;
        [HideInInspector] public WheelOutcome outcome;
        
        [Header("Audio")]
        public AudioSource spinAudio;
        public float minPitch = 0.8f;
        public float maxPitch = 1.6f;
    }

    public enum WheelOutcome
    {
        None,
        Green,  // Best - proceed to next wheel or final scene
        Yellow, // Middle - return to Level 2
        Red     // Worst - return to Level 1
    }

    [Header("Main Panel")]
    public GameObject wheelPanel;

    [Header("Wheels (Assign in Inspector)")]
    public WheelData wheel1; // Slow
    public WheelData wheel2; // Normal
    public WheelData wheel3; // Fast

    [Header("Speed Settings")]
    public float wheel1SpinSpeed = 300f;  // Slow
    public float wheel2SpinSpeed = 500f;  // Normal
    public float wheel3SpinSpeed = 800f;  // Fast
    public float deceleration = 200f;

    [Header("Visual Settings")]
    public Color activeColor = Color.white;
    public Color inactiveColor = new Color(0.5f, 0.5f, 0.5f, 0.5f); // Dimmed gray
    public Color completedColor = new Color(0.7f, 0.7f, 0.7f, 0.8f); // Slightly less dim

    [Header("Timing")]
    public float resultDisplayTime = 3f;
    
    [Header("UI Audio")]
    public AudioSource uiAudioSource;
    public AudioClip buttonClickClip;

    private int currentWheelIndex = 0; // 0 = wheel1, 1 = wheel2, 2 = wheel3
    private WheelData[] wheels;

    void Awake()
    {
        Instance = this;
        
        // Store wheels in array for easy iteration
        wheels = new WheelData[] { wheel1, wheel2, wheel3 };
        
        wheelPanel.SetActive(false);
    }

    void Update()
    {
        // Update all spinning wheels
        foreach (var wheel in wheels)
        {
            if (wheel.isSpinning && wheel.wheelTransform != null)
            {
                wheel.wheelTransform.Rotate(0, 0, wheel.currentSpeed * Time.deltaTime);
            }
            
            if (wheel.spinAudio != null)
            {
                float speed01 = Mathf.InverseLerp(0f, wheel3SpinSpeed + 200f, wheel.currentSpeed);
                wheel.spinAudio.pitch = Mathf.Lerp(wheel.minPitch, wheel.maxPitch, speed01);
            }
        }
    }

    public void ShowWheel()
    {
        wheelPanel.SetActive(true);
        ResetAllWheels();
        SetupWheel1();
    }

    void ResetAllWheels()
    {
        foreach (var wheel in wheels)
        {
            wheel.isSpinning = false;
            wheel.isCompleted = false;
            wheel.outcome = WheelOutcome.None;
            wheel.currentSpeed = 0f;
            
            if (wheel.outcomeText != null)
                wheel.outcomeText.text = "";
            
            if (wheel.spinButton != null)
                wheel.spinButton.interactable = false;
            
            if (wheel.stopButton != null)
                wheel.stopButton.interactable = false;
            
            // KEEP all containers ACTIVE but dim them
            if (wheel.containerObject != null)
                wheel.containerObject.SetActive(true);
        }
        
        // Dim all wheels initially
        SetWheelVisualState(wheel1, false, false);
        SetWheelVisualState(wheel2, false, false);
        SetWheelVisualState(wheel3, false, false);
        
        currentWheelIndex = 0;
    }

    void SetWheelVisualState(WheelData wheel, bool isActive, bool isCompleted)
    {
        Color targetColor;
        
        if (isActive)
        {
            targetColor = activeColor; // Bright and active
        }
        else if (isCompleted)
        {
            targetColor = completedColor; // Slightly dimmed (completed)
        }
        else
        {
            targetColor = inactiveColor; // Very dim (locked)
        }
        
        // Apply color to wheel image
        if (wheel.wheelImage != null)
        {
            wheel.wheelImage.color = targetColor;
        }
        
        // Apply color to arrow
        if (wheel.arrowImage != null)
        {
            wheel.arrowImage.color = targetColor;
        }
        
        // Show/hide or dim text
        if (wheel.outcomeText != null)
        {
            Color textColor = wheel.outcomeText.color;
            textColor.a = isActive ? 1f : 0.3f;
            wheel.outcomeText.color = textColor;
        }
    }

    void SetupWheel1()
    {
        Debug.Log("Setting up Wheel 1 (Slow)");
        currentWheelIndex = 0;
        ActivateWheel(wheel1);
    }

    void SetupWheel2()
    {
        Debug.Log("Setting up Wheel 2 (Normal)");
        currentWheelIndex = 1;
        
        // Mark wheel1 as completed
        SetWheelVisualState(wheel1, false, true);
        
        ActivateWheel(wheel2);
    }

    void SetupWheel3()
    {
        Debug.Log("Setting up Wheel 3 (Fast)");
        currentWheelIndex = 2;
        
        // Mark wheel1 and wheel2 as completed
        SetWheelVisualState(wheel1, false, true);
        SetWheelVisualState(wheel2, false, true);
        
        ActivateWheel(wheel3);
    }

    void ActivateWheel(WheelData wheel)
    {
        SetWheelVisualState(wheel, true, false);

        if (wheel.outcomeText != null)
        {
            wheel.outcomeText.text = "Spin the wheel of fate...";
            wheel.outcomeText.color = Color.white;
        }

        if (wheel.spinButton != null)
        {
            wheel.spinButton.interactable = true;
            wheel.spinButton.onClick.RemoveAllListeners();
            wheel.spinButton.onClick.AddListener(PlayButtonClick);
            wheel.spinButton.onClick.AddListener(SpinCurrentWheel);
        }

        if (wheel.stopButton != null)
        {
            wheel.stopButton.interactable = false;
            wheel.stopButton.onClick.RemoveAllListeners();
            wheel.stopButton.onClick.AddListener(PlayButtonClick);
            wheel.stopButton.onClick.AddListener(StopCurrentWheel);
        }
    }

    public void SpinCurrentWheel()
    {
        WheelData currentWheel = wheels[currentWheelIndex];

        float baseSpeed = 0f;
        switch (currentWheelIndex)
        {
            case 0: baseSpeed = wheel1SpinSpeed; break;
            case 1: baseSpeed = wheel2SpinSpeed; break;
            case 2: baseSpeed = wheel3SpinSpeed; break;
        }

        currentWheel.currentSpeed = baseSpeed + Random.Range(0, 200f);
        currentWheel.isSpinning = true;

        if (currentWheel.spinAudio != null)
        {
            currentWheel.spinAudio.pitch = currentWheel.minPitch;
            currentWheel.spinAudio.volume = 1f;
            currentWheel.spinAudio.Play();
        }

        currentWheel.spinButton.interactable = false;
        currentWheel.stopButton.interactable = true;
    }

    public void StopCurrentWheel()
    {
        WheelData currentWheel = wheels[currentWheelIndex];

        currentWheel.isSpinning = false;
        currentWheel.isCompleted = true;

        if (currentWheel.spinAudio != null)
        {
            StartCoroutine(FadeOutSpinSound(currentWheel.spinAudio, 0.4f));
        }

        currentWheel.stopButton.interactable = false;
        DetermineOutcome(currentWheel, currentWheelIndex);
    }

    IEnumerator FadeOutSpinSound(AudioSource audio, float duration)
    {
        float startVolume = audio.volume;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            audio.volume = Mathf.Lerp(startVolume, 0f, t / duration);
            yield return null;
        }

        audio.Stop();
        audio.volume = startVolume;
    }

    void DetermineOutcome(WheelData wheel, int wheelIndex)
    {
        // Get the final angle
        float angle = wheel.wheelTransform.eulerAngles.z;
        float correctedAngle = (360f - angle) % 360f;
        
        // Determine which segment (6 segments of 60° each)
        // 0-60: Green, 60-120: Yellow, 120-180: Red
        // 180-240: Green, 240-300: Yellow, 300-360: Red
        
        WheelOutcome outcome = WheelOutcome.None;
        
        if ((correctedAngle >= 0f && correctedAngle < 60f) || 
            (correctedAngle >= 180f && correctedAngle < 240f))
        {
            outcome = WheelOutcome.Green;
        }
        else if ((correctedAngle >= 60f && correctedAngle < 120f) || 
                 (correctedAngle >= 240f && correctedAngle < 300f))
        {
            outcome = WheelOutcome.Yellow;
        }
        else // 120-180 or 300-360
        {
            outcome = WheelOutcome.Red;
        }
        
        wheel.outcome = outcome;
        
        Debug.Log($"Wheel {wheelIndex + 1} - Angle: {correctedAngle:F1}° - Outcome: {outcome}");
        
        // Display result and handle consequences
        StartCoroutine(HandleOutcome(wheel, wheelIndex, outcome));
    }

    IEnumerator HandleOutcome(WheelData wheel, int wheelIndex, WheelOutcome outcome)
    {
        // Display the result
        string message = "";
        Color textColor = Color.white;
        
        switch (outcome)
        {
            case WheelOutcome.Green:
                message = "You win!";
                textColor = Color.green;
                break;
            case WheelOutcome.Yellow:
                message = "A little bit more..";
                textColor = new Color(1f, 0.8f, 0.2f); // Yellow-orange
                break;
            case WheelOutcome.Red:
                message = "Try another game.";
                textColor = Color.red;
                break;
        }
        
        if (wheel.outcomeText != null)
        {
            wheel.outcomeText.text = message;
            wheel.outcomeText.color = textColor;
        }
        
        // Wait to show result
        yield return new WaitForSeconds(resultDisplayTime);
        
        // // Handle outcome based on color
        // if (outcome == WheelOutcome.Green)
        // {
        //     // Green: proceed to next wheel or final scene
        //     if (wheelIndex == 0)
        //     {
        //         // Show wheel 2 (wheel 1 becomes dimmed/completed)
        //         SetupWheel2();
        //     }
        //     else if (wheelIndex == 1)
        //     {
        //         // Show wheel 3 (wheels 1 & 2 become dimmed/completed)
        //         SetupWheel3();
        //     }
        //     else if (wheelIndex == 2 && outcome == WheelOutcome.Green)
        //     {
        //         Debug.Log("ALL WHEELS GREEN - Starting maze continuation!");
        //
        //         if (GameProgress.Instance != null)
        //         {
        //             GameProgress.Instance.allWheelsGreen = true;
        //         }
        //
        //         wheelPanel.SetActive(false);
        //
        //         if (Level3MazeController.Instance != null)
        //         {
        //             Level3MazeController.Instance.StartMazePhase();
        //         }
        //         else
        //         {
        //             Debug.LogError("Level3MazeController not found!");
        //         }
        //     }
        // }
        // else if (outcome == WheelOutcome.Yellow)
        // {
        //     // Yellow: return to Level 2
        //     Debug.Log("Yellow outcome - Returning to Level 2");
        //     ReturnToLevel2();
        // }
        // else if (outcome == WheelOutcome.Red)
        // {
        //     // Red: return to Level 1
        //     Debug.Log("Red outcome - Returning to Level 1");
        //     ReturnToLevel1();
        // }
        
        
        // only for testing purposes
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.allWheelsGreen = true;
        }
        
        wheelPanel.SetActive(false);
        
        if (Level3MazeController.Instance != null)
        {
            Level3MazeController.Instance.StartMazePhase();
        }
        else
        {
            Debug.LogError("Level3MazeController not found!");
        }
    }

    void ReturnToLevel1()
    {
        // Reset all progress
        SaveSystem.DeleteSave();
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.ResetProgress();
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level1 Falling Stars");
    }

    void ReturnToLevel2()
    {
        // Keep Level 1 progress, reset Level 2 and 3
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.envelopesFound = 0;
            GameProgress.Instance.level2CompletionTime = 0f;
            GameProgress.Instance.musicPlayed = false;
            GameProgress.Instance.dialogueChoices.Clear();
            GameProgress.Instance.level3CompletionTime = 0f;
            GameProgress.Instance.level3DialogueComplete = false;
            GameProgress.Instance.level3MazeUnlocked = false;
            GameProgress.Instance.allWheelsGreen = false;
        }
        
        SaveSystem.SaveGame("Level2 Place of Reunion", 2);
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level2 Place of Reunion");
    }

    // Public method to get current wheel status (for UI/debugging)
    public string GetWheelStatus()
    {
        return $"Current Wheel: {currentWheelIndex + 1}/3\n" +
               $"Wheel 1: {wheel1.outcome}\n" +
               $"Wheel 2: {wheel2.outcome}\n" +
               $"Wheel 3: {wheel3.outcome}";
    }
    
    void PlayButtonClick()
    {
        if (uiAudioSource != null && buttonClickClip != null)
        {
            uiAudioSource.PlayOneShot(buttonClickClip);
        }
    }
}