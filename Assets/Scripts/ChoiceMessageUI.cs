using UnityEngine;
using TMPro;
using System.Collections;

public class ChoiceMessageUI : MonoBehaviour
{
    public static ChoiceMessageUI Instance;

    public GameObject panel;
    public TMP_Text messageText;
    public float displayTime = 4f;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Show(string message)
    {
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