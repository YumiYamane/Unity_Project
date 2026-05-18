using UnityEngine;
using System.Collections;
using CharacterMovement;

public class JewelryBox : MonoBehaviour
{
    [Header("Interaction")]
    public bool playerInRange = false;
    public bool hasOpened = false;

    [Header("References")]
    public Transform lidPivot;
    public MonoBehaviour playerMovementScript;
    public Animator playerAnimator;
    public AudioSource audioSource;
    public AudioClip jewelrySong;
    public GameObject interactPrompt;

    [Header("Animation")]
    public float openAngle = -80f;
    public float openSpeed = 2f;
    
    [Header("Audio")]
    public AudioClip lidOpenSound;

    [Header("Timing")]
    public float songDuration = 26f;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        if (lidPivot != null)
        {
            closedRotation = lidPivot.localRotation;
            openRotation = closedRotation * Quaternion.Euler(openAngle, 0f, 0f);
        }

        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    public void OpenJewelryBox()
    {
        if (hasOpened) return;

        // Prevent opening before intro dialogue is done
        if (Level4Manager.Instance != null && !Level4Manager.Instance.IsIntroDialogueComplete())
        {
            Debug.Log("Finish the intro dialogue first.");
            return;
        }

        hasOpened = true;

        if (interactPrompt != null)
            interactPrompt.SetActive(false);
        
        // Ko stops following when box opens
        if (Level4Manager.Instance?.ko != null)
            Level4Manager.Instance.ko.StopFollowing();

        Debug.Log("Jewelry box opened!");
        StartCoroutine(OpenSequence());
    }

    IEnumerator OpenSequence()
    {
        LockPlayerMovement(true);
        
        FaceJewelryBox();

        // Open lid
        yield return StartCoroutine(OpenLid());

        // Start dance animation
        if (playerAnimator != null)
        {
            playerAnimator.SetBool("IsDancing", true);
        }

        // Play song
        if (audioSource != null && jewelrySong != null)
        {
            audioSource.clip = jewelrySong;
            audioSource.Play();
        }

        // Wait until song finishes
        yield return new WaitForSeconds(songDuration);
        
        playerAnimator.SetBool("IsDancing", false);
        
        yield return new WaitForSeconds(2f);

        // Start ending dialogue
        if (Level4Manager.Instance != null)
        {
            Level4Manager.Instance.StartEndingDialogue();
        }
    }

    IEnumerator OpenLid()
    {
        if (lidPivot == null) yield break;
        
        if (audioSource != null && lidOpenSound != null)
            audioSource.PlayOneShot(lidOpenSound);

        float t = 0f;
        Quaternion startRot = lidPivot.localRotation;

        while (t < 1f)
        {
            t += Time.deltaTime * openSpeed;
            lidPivot.localRotation = Quaternion.Slerp(startRot, openRotation, t);
            yield return null;
        }

        lidPivot.localRotation = openRotation;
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

    void FaceJewelryBox()
    {
        if (playerMovementScript == null) return;

        Transform playerTransform = playerMovementScript.transform;
        Vector3 lookDir = transform.position - playerTransform.position;
        lookDir.y = 0f;

        if (lookDir != Vector3.zero)
        {
            playerTransform.rotation = Quaternion.LookRotation(lookDir);
        }
    }
}