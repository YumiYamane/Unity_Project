using UnityEngine;
using System.Collections;
using CharacterMovement;

public class River : MonoBehaviour
{
    public float drownDelay = 2f;

    private bool isDrowning = false;
    public WindZone windZone;

    private void OnTriggerEnter(Collider other)
    {
        if (isDrowning) return;
        if (!other.CompareTag("Player")) return;

        isDrowning = true;
        StartCoroutine(DrownSequence(other.gameObject));
    }

    IEnumerator DrownSequence(GameObject player)
    {
        var controller = player.GetComponent<CharacterMovementController>();
        CharacterController charController = player.GetComponent<CharacterController>();

        if (controller != null)
            controller.movementLocked = true;

        ChoiceMessageUI.Instance?.Show("The river takes the words away.");

        yield return new WaitForSeconds(drownDelay);

        Level2Manager.Instance.ResetEnvelopes();

        // TEMPORARILY DISABLE CharacterController
        if (charController != null)
            charController.enabled = false;
        
        controller?.ExitWind();
        if (windZone != null && windZone.windAudio != null)
            windZone.windAudio.Stop();
        
        player.transform.position = Level2Manager.Instance.respawnPoint.position;

        // RE-ENABLE CharacterController
        if (charController != null)
            charController.enabled = true;

        if (controller != null)
            controller.movementLocked = false;

        isDrowning = false;
    }
}