using UnityEngine;
using TMPro;

public class CaveHintUI : MonoBehaviour
{
    public static CaveHintUI Instance;

    public TextMeshProUGUI hintText;
    public float displayDuration = 3f;
    public float fadeSpeed = 2f;

    void Awake()
    {
        Instance = this;
        hintText.text = "";
        hintText.alpha = 0f;
    }

    public void ShowHint(string message)
    {
        StopAllCoroutines();
        StartCoroutine(ShowAndFade(message));
    }

    private System.Collections.IEnumerator ShowAndFade(string message)
    {
        hintText.text = message;

        // Fade in
        while (hintText.alpha < 1f)
        {
            hintText.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }

        yield return new WaitForSeconds(displayDuration);

        // Fade out
        while (hintText.alpha > 0f)
        {
            hintText.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }

        hintText.text = "";
    }
}
