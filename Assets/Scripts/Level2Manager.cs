using UnityEngine;
using UnityEngine.SceneManagement;

public class Level2Manager : MonoBehaviour {
    public static Level2Manager Instance;

    public int totalEnvelopes = 5;
    private int envelopesRead = 0;

    public Cauldron cauldron;
    public AudioClip cauldronSound;
    public AudioSource audioSource;
    public GameObject cave;

    void Awake() {
        Instance = this;
    }

    public void ReadEnvelope(string text) {
        envelopesRead++;

        if (envelopesRead >= totalEnvelopes) {
            ActivateCauldron();
        }
    }

    private void ActivateCauldron() {
        cave.SetActive(true); // now visible
        Debug.Log("Cave is revealed!");
        cauldron.Activate();
        Debug.Log("Cauldron is ready!");
    }

    public void TryPlaceStars() {
        if (envelopesRead < totalEnvelopes) return;
        
        StartCoroutine(PlayCauldronSequence());
    }

    private System.Collections.IEnumerator PlayCauldronSequence() {
        audioSource.PlayOneShot(cauldronSound);

        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene("Level3 Echo of the Light");
    }
}