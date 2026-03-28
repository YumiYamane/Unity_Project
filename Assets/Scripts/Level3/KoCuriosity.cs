using UnityEngine;
using System.Collections;

public class KoCuriosity : MonoBehaviour
{
    public Transform player;
    public DialogueManager dialogueManager;
    
    [Header("Movement Settings")]
    public float circleRadius = 3f;
    public float circleSpeed = 30f;
    public float heightOffset = 1.5f;
    public int numberOfCircles = 2;
    public float approachSpeed = 2f;
    public float finalDistance = 2.5f;
    
    private float currentAngle = 180f;
    private float circlesCompleted = 0f;
    private bool isCircling = true;
    private bool isApproaching = false;
    private Vector3 targetPosition;

    // void Start()
    // {
    //     if (player == null)
    //         player = GameObject.FindGameObjectWithTag("Player").transform;
    //         
    //     StartCoroutine(AnalyzePlayer());
    // }
    //
    // void Update()
    // {
    //     if (isCircling)
    //     {
    //         // Circle around player
    //         currentAngle += circleSpeed * Time.deltaTime;
    //         
    //         if (currentAngle >= 360f)
    //         {
    //             currentAngle -= 360f;
    //             circlesCompleted++;
    //         }
    //         
    //         float rad = currentAngle * Mathf.Deg2Rad;
    //         float x = player.position.x + Mathf.Cos(rad) * circleRadius;
    //         float z = player.position.z + Mathf.Sin(rad) * circleRadius;
    //         float y = player.position.y + heightOffset + Mathf.Sin(Time.time * 2f) * 0.2f;
    //         
    //         transform.position = new Vector3(x, y, z);
    //     }
    //     else if (isApproaching)
    //     {
    //         transform.position = Vector3.MoveTowards(transform.position, targetPosition, approachSpeed * Time.deltaTime);
    //         
    //         if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
    //         {
    //             isApproaching = false;
    //         }
    //     }
    //     else
    //     {
    //         // Idle floating
    //         float y = targetPosition.y + Mathf.Sin(Time.time * 2f) * 0.15f;
    //         transform.position = new Vector3(transform.position.x, y, transform.position.z);
    //     }
    //     
    //     // Look at player
    //     Vector3 lookDir = player.position - transform.position;
    //     lookDir.y = 0;
    //     if (lookDir != Vector3.zero)
    //         transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 5f);
    // }
    //
    // IEnumerator AnalyzePlayer()
    // {
    //     // Circle around
    //     while (circlesCompleted < numberOfCircles)
    //     {
    //         yield return null;
    //     }
    //     
    //     // Approach
    //     isCircling = false;
    //     isApproaching = true;
    //     
    //     Vector3 direction = (player.position - transform.position).normalized;
    //     targetPosition = player.position - direction * finalDistance;
    //     targetPosition.y = player.position.y + heightOffset;
    //     
    //     // Wait to reach position
    //     while (isApproaching)
    //     {
    //         yield return null;
    //     }
    //     
    //     // Start dialogue
    //     yield return new WaitForSeconds(0.5f);
    //     if (dialogueManager != null)
    //         dialogueManager.StartDialogue();
    // }
}