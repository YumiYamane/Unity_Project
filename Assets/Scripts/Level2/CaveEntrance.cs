using UnityEngine;

public class CaveEntrance : MonoBehaviour
{
    public static CaveEntrance Instance;
    
    public Transform teleportTarget; // inside cave position
    public AudioSource audioSource;
    
    private void Awake()
    {
        Instance = this;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var cc = other.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            other.transform.position = teleportTarget.position;

            if (cc != null) cc.enabled = true;
            
            // Pause background music
            if (MusicManager.Instance != null)
            {
                MusicManager.Instance.PauseMusic();
            }
            
            if (audioSource != null)
                audioSource.Play();
        }
    }
    
    public void StopMusic()
    {
        if (audioSource != null)
            audioSource.Stop();
    }
}