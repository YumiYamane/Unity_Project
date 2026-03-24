using UnityEngine;

public class HoleHazard : MonoBehaviour
{
    public float holeDamage = 1f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (Level3MazeController.Instance != null)
        {
            Level3MazeController.Instance.OnPlayerFellInHole(other.transform, holeDamage);
        }
    }
}