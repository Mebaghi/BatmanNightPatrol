using UnityEngine;

public class AlertController : MonoBehaviour
{
    /// <summary>
    /// Red alert light
    /// </summary>
    public Light redLight;

    /// <summary>
    /// Blue alert light
    /// </summary>
    public Light blueLight;

    /// <summary>
    /// Time between switching lights
    /// </summary>
    public float switchTime = 0.3f;

    private float timer = 0f;
    private bool redOn = false;
    private bool alertActive = false;

    void Update()
    {
        if (!alertActive)
            return;

        timer += Time.deltaTime;

        if (timer >= switchTime)
        {
            timer = 0f;
            ToggleLights();
        }
    }

    /// <summary>
    /// Start alert mode
    /// </summary>
    public void StartAlert()
    {
        alertActive = true;
        redOn = false;
        timer = 0f;
        ToggleLights();
    }

    /// <summary>
    /// Stop alert mode
    /// </summary>
    public void StopAlert()
    {
        alertActive = false;
        redLight.enabled = false;
        blueLight.enabled = false;
    }

    /// <summary>
    /// Switch between red and blue lights
    /// </summary>
    void ToggleLights()
    {
        redOn = !redOn;
        redLight.enabled = redOn;
        blueLight.enabled = !redOn;
    }
}
