using UnityEngine;

[RequireComponent(typeof(Collider))]
public class WindZone : MonoBehaviour
{
    public Vector3 windDirection = Vector3.right;
    public float windStrength = 1.2f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var controller = other.GetComponent<Muryotaisu.MuryotaisuController>();
            if (controller != null)
            {
                controller.EnterWind(windDirection.normalized, windStrength);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var controller = other.GetComponent<Muryotaisu.MuryotaisuController>();
            if (controller != null)
            {
                controller.ExitWind();
            }
        }
    }
}