using UnityEngine;

public class EnvelopeCollector : MonoBehaviour
{
    public AudioClip collectSound;
    public AudioSource audioSource;

    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Envelope"))
        {
            if (audioSource != null && collectSound != null)
                audioSource.PlayOneShot(collectSound);

            other.GetComponent<Envelope>().Collect();
        }
    }
}