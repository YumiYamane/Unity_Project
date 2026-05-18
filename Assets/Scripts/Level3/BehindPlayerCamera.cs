using UnityEngine;
using System.Collections;

public class BehindPlayerCamera : MonoBehaviour
{
    public Transform target;
    public float followSpeed = 3f;
    public float radius = 0f;
    public Vector3 offset = new Vector3(0, 2, -4);

    [Header("Rotation")]
    public float rotationLag = 5f;
    public float rotationDeadzone = 30f;

    [Header("Wall Collision")]
    public float collisionRadius = 0.3f;
    public float collisionPullSpeed = 10f;
    public float collisionPushSpeed = 2f;
    public float minDist = 1.5f;
    public LayerMask collisionMask;

    private float currentYaw;
    private float currentDist;

    void Start()
    {
        if (target)
        {
            currentYaw = target.eulerAngles.y;
            currentDist = offset.magnitude;
        }
    }

    void LateUpdate()
    {
        if (!target) return;

        // --- Rotation with deadzone ---
        float targetYaw = target.eulerAngles.y;
        float yawDiff = Mathf.DeltaAngle(currentYaw, targetYaw);

        if (Mathf.Abs(yawDiff) > rotationDeadzone)
        {
            float excess = yawDiff - Mathf.Sign(yawDiff) * rotationDeadzone;
            currentYaw += excess * rotationLag * Time.deltaTime;
        }

        Quaternion camRotation = Quaternion.Euler(0, currentYaw, 0);

        // --- Desired position ---
        Vector3 desiredPos = target.position + camRotation * offset;

        // --- Wall collision ---
        Vector3 castOrigin = target.position + Vector3.up * 0.5f;
        Vector3 dirToCamera = (desiredPos - castOrigin).normalized;
        float desiredDist = Vector3.Distance(castOrigin, desiredPos);

        if (Physics.SphereCast(castOrigin, collisionRadius, dirToCamera, out RaycastHit hit, desiredDist, collisionMask))
        {
            float targetDist = Mathf.Max(hit.distance - collisionRadius, minDist);
            currentDist = Mathf.Lerp(currentDist, targetDist, collisionPullSpeed * Time.deltaTime);
        }
        else
        {
            currentDist = Mathf.Lerp(currentDist, desiredDist, collisionPushSpeed * Time.deltaTime);
        }

        desiredPos = castOrigin + dirToCamera * currentDist;

        // --- Smooth position with radius deadzone ---
        Vector3 diff = desiredPos - transform.position;
        if (diff.magnitude > radius)
        {
            Vector3 move = diff.normalized * (diff.magnitude - radius);
            transform.position += move * followSpeed * Time.deltaTime;
        }

        // --- Look at player ---
        Vector3 lookTarget = target.position + Vector3.up * 1.5f;
        Quaternion targetRot = Quaternion.LookRotation(lookTarget - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, followSpeed * Time.deltaTime);
    }
    
    public void AnimateFollow(Vector3 startWorldPos, Vector3 endWorldPos, float duration)
    {
        StartCoroutine(AnimateFollowRoutine(startWorldPos, endWorldPos, duration));
    }

    private IEnumerator AnimateFollowRoutine(Vector3 startWorldPos, Vector3 endWorldPos, float duration)
    {
        target = null;

        Vector3 camStart = transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);

            // Move camera downward alongside the falling point
            Vector3 followPoint = Vector3.Lerp(startWorldPos, endWorldPos, t);

            // Keep camera behind and slightly above the follow point
            transform.position = followPoint + new Vector3(0f, 1.5f, -2.5f);

            // Look at the falling point
            Quaternion targetRot = Quaternion.Euler(80f, currentYaw, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);

            yield return null;
        }
    }
}