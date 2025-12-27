using UnityEngine;
using TMPro;
using System.Collections;

public class ChoiceMessageUI : MonoBehaviour
{
    public static ChoiceMessageUI Instance;

    public GameObject panel;
    public TMP_Text messageText;
    public float displayTime = 4f;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip choiceAppearSound;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void Show(string message)
    {
        if (audioSource != null && choiceAppearSound != null)
            audioSource.PlayOneShot(choiceAppearSound);

        StopAllCoroutines();
        messageText.text = message;
        panel.SetActive(true);
        StartCoroutine(HideAfterTime());
    }

    IEnumerator HideAfterTime()
    {
        yield return new WaitForSeconds(displayTime);
        panel.SetActive(false);
    }
}