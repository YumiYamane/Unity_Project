using UnityEngine;
using TMPro;
using System;

public class EnvelopeUI : MonoBehaviour
{
    public static EnvelopeUI Instance;

    public GameObject panel;
    public TMP_Text text;
    public static event Action OnEnvelopeClosed;

    void Awake() {
        Instance = this;
    }

    public void Show(string message) {
        text.text = message;
        panel.SetActive(true);
        Time.timeScale = 0f; // pause game
    }

    public void Hide() {
        panel.SetActive(false);
        Time.timeScale = 1f;
        
        OnEnvelopeClosed?.Invoke();
    }
}
