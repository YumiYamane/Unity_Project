using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StarCollector : MonoBehaviour
{
    [Header("Collection")]
    public List<string> collectedColors = new List<string>();
    
    [Header("Effects")]
    public GameObject collectEffect;
    public AudioClip collectSound;
    
    [Header("References")]
    public Level1Manager level1Manager; // Reference to manager
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Star"))
        {
            // Get star color
            string color = other.GetComponent<Renderer>().material.name;
            
            // Check if new color
            if (!collectedColors.Contains(color))
            {
                collectedColors.Add(color);
                Debug.Log("Collected new color: " + color);
                
                // Notify manager
                if (level1Manager != null)
                {
                    level1Manager.OnStarCollected(color);
                }
            }
            
            // Visual effects
            if (collectEffect != null)
            {
                Instantiate(collectEffect, other.transform.position, Quaternion.identity);
            }
            
            // Sound effect
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, other.transform.position);
            }
            
            // Destroy star
            Destroy(other.gameObject);
        }
    }
}