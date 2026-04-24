using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using CharacterMovement;

public class Mirror : MonoBehaviour
{
    public float pullDuration = 3f;

    private bool activated = false;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip appearFailSound;
    
    void OnEnable()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null && appearFailSound != null)
            audioSource.PlayOneShot(appearFailSound);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        if (other.CompareTag("Player"))
        {
            activated = true;
            StartCoroutine(MirrorSequence(other.gameObject));
        }
    }

    IEnumerator MirrorSequence(GameObject player)
    {
        // Lock movement
        var controller = player.GetComponent<CharacterMovementController>();
        if (controller != null)
            controller.movementLocked = true;

        // pull player
        float t = 0f;
        Vector3 start = player.transform.position;
        Vector3 end = transform.position;
        
        start.y = player.transform.position.y;
        end.y = player.transform.position.y;

        while (t < pullDuration)
        {
            Camera.main.fieldOfView = Mathf.Lerp(60f, 38f, t / pullDuration);
            player.transform.position = Vector3.Lerp(start, end, t / pullDuration);
            t += Time.deltaTime;
            yield return null;
        }

        // RESET EVERYTHING
        ResetGame();
    }

    void ResetGame()
    {
        // Delete save
        SaveSystem.DeleteSave();

        // Reset runtime progress
        if (GameProgress.Instance != null)
        {
            GameProgress.Instance.ResetProgress();
        }

        // Reload Level 1
        SceneManager.LoadScene("Level1 Falling Stars");
    }
}