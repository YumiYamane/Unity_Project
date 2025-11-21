using UnityEngine;

public class RadiusFollowCamera : MonoBehaviour
{
    public Transform target;       // player
    public float followSpeed = 3f; // how fast camera moves
    public float radius = 5f;      // dead zone radius in world units
    public Vector3 offset = new Vector3(0, 4, -1); // camera offset

    void LateUpdate()
    {
        if (!target) return;

        // Desired camera position
        Vector3 desiredPos = target.position + offset;

        // Vector from camera to desired position
        Vector3 diff = desiredPos - transform.position;

        // Check distance
        if (diff.magnitude > radius)
        {
            // Only move enough to stay inside the radius
            Vector3 move = diff.normalized * (diff.magnitude - radius);
            transform.position += move * followSpeed * Time.deltaTime;
        }

        // Always look at player
        Quaternion targetRot = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, followSpeed * Time.deltaTime);
    }
}
