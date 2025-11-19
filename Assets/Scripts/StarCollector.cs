using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class StarCollector : MonoBehaviour
{
    public List<string> collectedColors = new List<string>();
    public int totalColors = 5;
    public GameObject collectEffect;
    public AudioClip collectSound;
    public TMP_Text colorCounterText;
    
    public StarSpawner starSpawner; 
    public CanvasGroup fadePanel;   
    public TMP_Text messageText;    
    public float fadeDuration = 2f;
    public float waitBeforeNextLevel = 3f;

    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Star")) {
            string color = other.GetComponent<Renderer>().material.name;
            if (!collectedColors.Contains(color)) {
                collectedColors.Add(color);
                Debug.Log("Collected new color: " + color);
                UpdateColorCounter();
            }
            
            if (collectEffect != null)
            {
                Instantiate(collectEffect, other.transform.position, Quaternion.identity);
            }
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, other.transform.position);
            }
            
            Destroy(other.gameObject);

            if (collectedColors.Count >= totalColors) {
                Debug.Log("All colors collected! Level Complete!");
                StartCoroutine(LevelCompleteSequence());
            }
        }
    }
    
    void UpdateColorCounter() {
        if (colorCounterText != null)
            colorCounterText.text = $"Colors Collected: {collectedColors.Count} / {totalColors}";
    }
    
    IEnumerator LevelCompleteSequence() {
        if (starSpawner != null)
            starSpawner.StopSpawning();
        
        if (fadePanel != null) {
            float t = 0f;
            while (t < fadeDuration) {
                t += Time.deltaTime;
                fadePanel.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
                yield return null;
            }
            fadePanel.alpha = 1;
        }

        yield return new WaitForSeconds(waitBeforeNextLevel);
        SceneManager.LoadScene("Level2 Place of Reunion"); 
    }
}
