using UnityEngine;

public class Cauldron : MonoBehaviour {
    private bool isActivated = false;

    private void OnTriggerEnter(Collider other) {
        if (!isActivated) return;

        if (other.CompareTag("Player")) {
            Level2Manager.Instance.TryPlaceStars();
        }
    }

    public void Activate() {
        isActivated = true;
        // Optional: glow animation, particle effect
    }
}