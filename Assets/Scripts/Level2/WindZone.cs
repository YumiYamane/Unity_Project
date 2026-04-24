using UnityEngine;
using CharacterMovement;

[RequireComponent(typeof(Collider))]
public class WindZone : MonoBehaviour
{
    public Vector3 windDirection = Vector3.right;
    public float windStrength = 1.2f;

    [Header("Audio")]
    public AudioSource windAudio;
    public float maxVolume = 0.6f;

    void Start()
    {
        if (windAudio != null)
        {
            windAudio.loop = true;
            windAudio.playOnAwake = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var controller = other.GetComponent<CharacterMovementController>();
            if (controller != null)
                controller.EnterWind(windDirection.normalized, windStrength);

            if (windAudio != null)
                windAudio.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var controller = other.GetComponent<CharacterMovementController>();
            if (controller != null)
                controller.ExitWind();

            if (windAudio != null)
                windAudio.Stop();
        }
    }
}