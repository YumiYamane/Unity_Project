using UnityEngine;
using System.Collections;

public class Level4Ko : MonoBehaviour
{
    public Transform player;

    [Header("Floating Settings")]
    public float floatAmplitude = 0.15f;
    public float floatSpeed = 2f;
    public float dialogueStartDelay = 5f;
    public bool lookAtPlayer = true;

    [Header("Following Settings")]
    public float followSpeed = 3f;
    public float followDistance = 1.5f; 
    public Vector3 followOffset = new Vector3(1f, 1f, -1f); 

    private Vector3 basePosition; 
    private bool isFollowing = false;
    private bool isStopped = false;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        basePosition = transform.position;
        StartCoroutine(StartDialogueAfterDelay());
    }

    void Update()
    {
        if (isFollowing && !isStopped && player != null)
        {
            Vector3 targetBase = player.position + 
                                 player.TransformDirection(followOffset);

            float distanceToPlayer = Vector3.Distance(basePosition, player.position);

            // Only move if player is far enough
            if (distanceToPlayer > followDistance)
            {
                basePosition = Vector3.Lerp(
                    basePosition,
                    targetBase,
                    Time.deltaTime * followSpeed
                );
            }
        }

        // Apply float on top of base position
        float floatY = Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = basePosition + new Vector3(0, floatY, 0);

        // Face player
        if (lookAtPlayer && player != null)
        {
            Vector3 lookDir = player.position - transform.position;
            lookDir.y = 0;

            if (lookDir != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(lookDir),
                    Time.deltaTime * 5f
                );
            }
        }
    }

    public void StartFollowing()
    {
        isFollowing = true;
        isStopped = false;
    }

    public void StopFollowing()
    {
        isStopped = true;
    }

    IEnumerator StartDialogueAfterDelay()
    {
        yield return new WaitForSeconds(dialogueStartDelay);

        if (Level4Manager.Instance != null)
        {
            Level4Manager.Instance.StartIntroDialogue();
        }
        else
        {
            Debug.LogWarning("Level4Manager not found!");
        }
    }
}