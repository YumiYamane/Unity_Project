using UnityEngine;

public class PlayerDigController : MonoBehaviour
{
    public float digRange = 2f;
    public KeyCode digKey = KeyCode.E;
    public LayerMask diggableLayer;

    void Update()
    {
        if (Input.GetKeyDown(digKey))
        {
            TryDig();
        }
    }

    void TryDig()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, digRange, diggableLayer);

        foreach (Collider hit in hits)
        {
            BloomingLight light = hit.GetComponent<BloomingLight>();
            if (light != null)
            {
                light.Dig();
                return;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, digRange);
    }
}