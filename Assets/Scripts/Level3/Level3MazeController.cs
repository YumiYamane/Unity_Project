using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using CharacterMovement;
using TMPro;

public class Level3MazeController : MonoBehaviour
{
    public static Level3MazeController Instance;

    [Header("Maze State")]
    public bool mazeStarted = false;
    public bool mazeCompleted = false;

    [Header("Gameplay")]
    public int currentPoints = 0;
    public int requiredPoints = 10;
    public float maxLife = 5f;
    public float currentLife = 5f;
    public float timeLimit = 120f;
    private float remainingTime;
    
    [Header("Hole Fall")]
    public float holeFallDuration = 1f;
    public float holeFallDepth = 5f;
    private bool isRespawning = false;

    [Header("Scene Flow")]
    public string nextSceneName = "Final Scene";
    public string currentSceneName = "Level3 Luminous Maze";

    [Header("References")]
    public GameObject mazeRoot;
    public GameObject mazeUIRoot;
    public MazeExit sameSceneMazeExit;
    public Transform respawnPoint;
    public MonoBehaviour playerMovementScript;
    public RagdollController playerRagdoll;
    public BehindPlayerCamera cam;

    [Header("UI")]
    public TMP_Text pointsText;
    public TMP_Text lifeText;
    public TMP_Text timerText;
    public TMP_Text statusText;
    public TMP_Text messageText;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip levelFailSound;
    public AudioClip holeFallSound;
    public AudioClip correctLightSound;
    public AudioClip wrongLightSound;
    public AudioClip exitPoweredSound;
    public AudioClip respawnSound;

    private bool levelFailed = false;
    private bool exitAlreadyPowered = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        remainingTime = timeLimit;
        currentLife = maxLife;
        currentPoints = 0;
        mazeStarted = false;
        mazeCompleted = false;
        levelFailed = false;
        exitAlreadyPowered = false;

        if (mazeRoot != null)
            mazeRoot.SetActive(false);

        if (mazeUIRoot != null)
            mazeUIRoot.SetActive(false);

        if (statusText != null)
            statusText.text = "";

        UpdateUI();
    }

    void Update()
    {
        if (!mazeStarted || mazeCompleted || levelFailed) return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateUI();
            StartCoroutine(FailMazeRoutine("Time is over..."));
            return;
        }

        UpdateUI();
    }

    public void StartMazePhase()
    {
        if (mazeStarted) return;

        mazeStarted = true;
        mazeCompleted = false;
        levelFailed = false;

        currentPoints = 0;
        currentLife = maxLife;
        remainingTime = timeLimit;

        if (mazeRoot != null)
            mazeRoot.SetActive(true);

        if (mazeUIRoot != null)
            mazeUIRoot.SetActive(true);

        if (statusText != null)
            statusText.text = "Find blooming lights and power the exit.";

        if (sameSceneMazeExit != null)
            sameSceneMazeExit.ResetExit();

        foreach (BloomingLight light in BloomingLight.All)
        {
            if (light != null)
                light.ResetLight();
        }

        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.level3DialogueComplete = true;
            GameProgress.Instance.level3MazeUnlocked = true;
        }

        SaveSystem.SaveGame(currentSceneName, 3);
        UpdateUI();

        Debug.Log("Level 3 maze phase started.");
    }

    public void RegisterCorrectDig(int points)
    {
        if (!mazeStarted || mazeCompleted || levelFailed) return;

        currentPoints += points;
        RestoreLife(0.5f);
        
        if (audioSource != null && correctLightSound != null)
            audioSource.PlayOneShot(correctLightSound);
        
        if (currentPoints >= requiredPoints)
            currentPoints = requiredPoints;

        if (currentPoints >= requiredPoints && !exitAlreadyPowered)
        {
            exitAlreadyPowered = true;

            if (sameSceneMazeExit != null)
                sameSceneMazeExit.UnlockExit();

            // Play exit powered sound after the blooming light sound finishes
            if (exitPoweredSound != null)
                StartCoroutine(PlayExitPoweredAfterDelay(correctLightSound != null ? correctLightSound.length : 1f));

            if (statusText != null)
                statusText.text = "The cave exit is now powered!";
        }

        UpdateUI();
    }

    private IEnumerator PlayExitPoweredAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (audioSource != null && exitPoweredSound != null)
            audioSource.PlayOneShot(exitPoweredSound);
    }

    public void RegisterWrongDig(int pointLoss, float damage)
    {
        if (!mazeStarted || mazeCompleted || levelFailed) return;

        currentPoints -= pointLoss;
        if (currentPoints < 0)
            currentPoints = 0;

        if (audioSource != null && wrongLightSound != null)
            audioSource.PlayOneShot(wrongLightSound);

        DamagePlayer(damage);
        UpdateUI();
        
        if (playerRagdoll != null)
            StartCoroutine(WrongDigRagdollRoutine());
    }
    
    private IEnumerator WrongDigRagdollRoutine()
    {
        CharacterMovementController controller = playerMovementScript as CharacterMovementController;
        if (controller == null && playerMovementScript != null)
            controller = playerMovementScript.GetComponent<CharacterMovementController>();
        if (controller != null)
            controller.movementLocked = true;
        
        yield return new WaitForSeconds(1f); 
        
        playerRagdoll.SetRagdoll(true);

        yield return new WaitForSeconds(3f); 
        
        if (levelFailed || mazeCompleted) yield break;
        
        playerRagdoll.SetRagdoll(false);
        if (controller != null)
            controller.movementLocked = false;
    }

    public void DamagePlayer(float amount)
    {
        if (!mazeStarted || mazeCompleted || levelFailed) return;

        currentLife -= amount;
        if (currentLife <= 0f)
        {
            currentLife = 0f;
            UpdateUI();
            StartCoroutine(FailMazeRoutine("Hikari lost all life..."));
            return;
        }

        UpdateUI();
    }

    public void RestoreLife(float amount)
    {
        currentLife += amount;
        if (currentLife > maxLife)
            currentLife = maxLife;
    }

    public void OnPlayerFellInHole(Transform playerTransform, float damage)
    {
        if (!mazeStarted || mazeCompleted || levelFailed) return;
        if (playerTransform == null) return;

        StartCoroutine(FallIntoHoleRoutine(playerTransform, damage));
    }
    
    private IEnumerator PlayClipped(AudioClip clip, float duration)
    {
        audioSource.PlayOneShot(clip);
        yield return new WaitForSeconds(duration);
        audioSource.Stop();
    }

    private IEnumerator FallIntoHoleRoutine(Transform playerTransform, float damage)
    {
        if (isRespawning) yield break;
        isRespawning = true;

        // Play fall sound at the start of the fall
        if (audioSource != null && holeFallSound != null)
            StartCoroutine(PlayClipped(holeFallSound, 3f));
        
        CharacterMovementController controller = null;

        if (playerMovementScript != null)
        {
            controller = playerMovementScript as CharacterMovementController;

            if (controller == null)
                controller = playerMovementScript.GetComponent<CharacterMovementController>();
            
            if (controller != null)
                controller.movementLocked = true;
        }

        DamagePlayer(damage);
        UpdateUI();
        
        playerTransform.position += Vector3.forward * 1.2f;
        
        if (playerRagdoll != null)
            playerRagdoll.SetRagdoll(true);
        
        StartCoroutine(DriveRootDown(playerTransform));
        
        if (cam != null)
        {
            Vector3 fallStart = playerTransform.position;
            Vector3 fallEnd = playerTransform.position + Vector3.down * holeFallDepth;
            cam.AnimateFollow(fallStart, fallEnd, holeFallDuration);
        }

        yield return new WaitForSeconds(holeFallDuration);
        
        yield return new WaitForSeconds(2f);
        
        if (levelFailed)
        {
            isRespawning = false;
            yield break;
        }

        if (!levelFailed && !mazeCompleted)
        {
            RespawnPlayer();
        }

        isRespawning = false;
    }
    
    private IEnumerator DriveRootDown(Transform playerTransform)
    {
        float elapsed = 0f;
        while (elapsed < holeFallDuration)
        {
            playerTransform.position += Vector3.down * 9.8f * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    public void CompleteMaze()
    {
        if (!mazeStarted || mazeCompleted || levelFailed) return;

        mazeCompleted = true;
        mazeStarted = false;

        if (statusText != null)
            statusText.text = "The path beyond the cave opens...";
        
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.level3CompletionTime = Time.timeSinceLevelLoad;
            GameProgress.Instance.level3FinalPoints = currentPoints;
            GameProgress.Instance.level3RemainingLife = currentLife;
        }

        SaveSystem.SaveGame(nextSceneName, 4);
        SceneManager.LoadScene(nextSceneName);
    }

    private IEnumerator FailMazeRoutine(string message)
    {
        if (levelFailed) yield break;

        levelFailed = true;
        mazeStarted = false;

        if (audioSource != null && levelFailSound != null)
            audioSource.PlayOneShot(levelFailSound);
        
        if (!isRespawning && playerMovementScript != null)
        {
            CharacterMovementController controller = playerMovementScript as CharacterMovementController;
            if (controller == null)
                controller = playerMovementScript.GetComponent<CharacterMovementController>();

            if (controller != null)
                controller.movementLocked = true;
        }

        if (messageText != null)
        {
            messageText.gameObject.SetActive(true);
            messageText.text = message + "\n\nRestarting...";
            messageText.color = new Color(1f, 0.7f, 0.3f);
        }

        yield return new WaitForSeconds(5f);

        ResetMazePhase();
    }

    public void ResetMazePhase()
    {
        messageText.gameObject.SetActive(false);
        levelFailed = false;
        mazeCompleted = false;
        mazeStarted = false;
        exitAlreadyPowered = false;

        currentPoints = 0;
        currentLife = maxLife;
        remainingTime = timeLimit;

        if (sameSceneMazeExit != null)
            sameSceneMazeExit.ResetExit();
        
        foreach (BloomingLight light in BloomingLight.All)
        {
            if (light != null)
                light.ResetLight();
        }

        RespawnPlayer();

        if (statusText != null)
            statusText.text = "";

        UpdateUI();
        StartMazePhase();

        Debug.Log("Maze phase reset.");
    }

    void UpdateUI()
    {
        if (pointsText != null)
            pointsText.text = "Points: " + currentPoints + " / " + requiredPoints;

        if (lifeText != null)
            lifeText.text = "Life: " + currentLife.ToString("0.0") + " / " + maxLife.ToString("0.0");

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(remainingTime / 60f);
            int seconds = Mathf.FloorToInt(remainingTime % 60f);

            timerText.text = $"Time: {minutes:00}:{seconds:00}";

            if (remainingTime < 30f)
                timerText.color = Color.red;
            else if (remainingTime < 60f)
                timerText.color = Color.yellow;
            else
                timerText.color = new Color(1f, 1f, 1f);
        }
    }
    
    private void RespawnPlayer()
    {
        if (respawnPoint == null || playerMovementScript == null) return;
        
        if (audioSource != null && respawnSound != null)
            audioSource.PlayOneShot(respawnSound);
        
        if (cam != null)
            cam.target = playerMovementScript.transform;
        
        if (playerRagdoll != null)
            playerRagdoll.SetRagdoll(false);

        CharacterMovementController controller = playerMovementScript as CharacterMovementController;

        if (controller == null)
            controller = playerMovementScript.GetComponent<CharacterMovementController>();

        if (controller != null)
        {
            controller.TeleportTo(respawnPoint.position);
            controller.movementLocked = false;
        }
        else
        {
            playerMovementScript.transform.position = respawnPoint.position;
        }
    }
}