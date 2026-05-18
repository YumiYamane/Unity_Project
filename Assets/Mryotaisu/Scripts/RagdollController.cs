using UnityEngine;

public class RagdollController : MonoBehaviour
{
    public Animator animator;

    private Rigidbody[] ragdollBodies;
    private Collider[] ragdollColliders;
    private Collider rootCollider;

    public bool IsRagdolling { get; private set; }

    void Awake()
    {
        ragdollBodies = GetComponentsInChildren<Rigidbody>();
        ragdollColliders = GetComponentsInChildren<Collider>();
        rootCollider = GetComponent<Collider>();

        SetRagdoll(false);
    }

    public void SetRagdoll(bool enable)
    {
        IsRagdolling = enable;

        if (animator != null)
            animator.enabled = !enable;

        foreach (Rigidbody rb in ragdollBodies)
        {
            rb.isKinematic = !enable;
        }

        foreach (Collider col in ragdollColliders)
        {
            if (col == rootCollider) continue;
            col.enabled = enable;
        }
    }
}