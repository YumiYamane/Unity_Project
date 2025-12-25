using UnityEngine;

public class CaveEntrance : MonoBehaviour
{
    public Transform teleportTarget; // inside cave position

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var cc = other.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            other.transform.position = teleportTarget.position;

            if (cc != null) cc.enabled = true;
        }
    }
}