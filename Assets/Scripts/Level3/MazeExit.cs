using System.Collections;
using UnityEngine;

public class MazeExit : MonoBehaviour
{
    public bool isUnlocked = false;

    [Header("Glow Transition")]
    public Renderer exitRenderer;
    public float glowTransitionDuration = 2f;
    public float glowIntensity = 1.5f;

    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
    private Coroutine transitionCoroutine;

    void Start()
    {
        isUnlocked = false;
        if (exitRenderer != null)
            exitRenderer.material.DisableKeyword("_EMISSION");
    }

    public void UnlockExit()
    {
        isUnlocked = true;

        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        transitionCoroutine = StartCoroutine(TransitionToGlowing());
    }

    public void ResetExit()
    {
        isUnlocked = false;

        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        ResetGlow();
    }

    void ResetGlow()
    {
        if (exitRenderer == null) return;

        exitRenderer.material.color = Color.black;
        exitRenderer.material.DisableKeyword("_EMISSION");
        exitRenderer.material.SetColor(EmissionColor, Color.black);
    }

    private IEnumerator TransitionToGlowing()
    {
        if (exitRenderer == null) yield break;

        exitRenderer.material.EnableKeyword("_EMISSION");

        float elapsed = 0f;
        Color targetColor = Color.white;
        Color targetEmission = Color.white * glowIntensity;

        while (elapsed < glowTransitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / glowTransitionDuration);

            exitRenderer.material.color = Color.Lerp(Color.black, targetColor, t);
            exitRenderer.material.SetColor(EmissionColor, Color.Lerp(Color.black, targetEmission, t));

            yield return null;
        }

        exitRenderer.material.color = targetColor;
        exitRenderer.material.SetColor(EmissionColor, targetEmission);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isUnlocked) return;
        if (!other.CompareTag("Player")) return;

        if (Level3MazeController.Instance != null)
            Level3MazeController.Instance.CompleteMaze();
    }
}