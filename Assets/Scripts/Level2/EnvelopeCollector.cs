using UnityEngine;

public class EnvelopeCollector : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Envelope")) {
            other.GetComponent<Envelope>().Collect();
        }
    }
}
