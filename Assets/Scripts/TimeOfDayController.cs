using UnityEngine;

public class TimeOfDayController : MonoBehaviour
{
    public Material nightSky;
    public Material daySky;
    public float transitionDuration = 10f; // seconds
    private float t = 0f;
    private bool transitioning = false;

    void Start()
    {
        RenderSettings.skybox = nightSky; // start with night
    }

    void Update()
    {
        if (transitioning)
        {
            t += Time.deltaTime / transitionDuration;

            // Lerp between night and day
            RenderSettings.skybox.Lerp(nightSky, daySky, t);

            // Optionally rotate the sky for dynamic effect
            RenderSettings.skybox.SetFloat("_Rotation", Time.time * 1f);

            if (t >= 1f)
            {
                transitioning = false;
            }
        }

        // For testing: press space to start transition
        if (Input.GetKeyDown(KeyCode.Space))
        {
            t = 0f;
            transitioning = true;
        }
    }
}
