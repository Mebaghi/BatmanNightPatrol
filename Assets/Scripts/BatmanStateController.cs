using UnityEngine;

public class BatmanStateController : MonoBehaviour
{
    /// <summary>
    /// All possible states of Batman
    /// </summary>
    public enum BatmanState
    {
        Normal,
        Stealth,
        Alert
    }

    [Header("Current State")]
    public BatmanState currentState = BatmanState.Normal;

    [Header("References")]
    public BatmanMovement movementScript;
    public Light batmanLight;
    public Light redAlertLight;
    public Light blueAlertLight;
    public AudioSource alarmAudio;

    [Header("Alert Settings")]
    public float alertBlinkInterval = 0.3f;

    private bool isAlertActive = false;
    private float alertTimer = 0f;
    private bool isRedLightOn = true;   // 👈 کلید حل مشکل

    void Update()
    {
        CheckInput();
        UpdateBatmanState();
        HandleAlertLights();
    }

    /// <summary>
    /// Checks keyboard input and switches Batman state
    /// </summary>
    void CheckInput()
    {
        if (Input.GetKeyDown(KeyCode.N))
            currentState = BatmanState.Normal;

        else if (Input.GetKeyDown(KeyCode.C))
            currentState = BatmanState.Stealth;

        else if (Input.GetKeyDown(KeyCode.Space))
            currentState = BatmanState.Alert;
    }

    /// <summary>
    /// Applies behavior based on the current Batman state
    /// </summary>
    void UpdateBatmanState()
    {
        switch (currentState)
        {
            case BatmanState.Normal:
                DisableAlert();

                movementScript.normalSpeed = 2f;
                movementScript.boostSpeed = 4f;
                batmanLight.enabled = true;
                batmanLight.intensity = 2f;
                break;

            case BatmanState.Stealth:
                DisableAlert();

                movementScript.normalSpeed = 1f;
                movementScript.boostSpeed = 2f;
                batmanLight.enabled = true;
                batmanLight.intensity = 0.4f;
                break;

            case BatmanState.Alert:
                EnableAlert();
                break;
        }
    }

    /// <summary>
    /// Enables alert mode (lights + alarm)
    /// </summary>
    void EnableAlert()
    {
        if (isAlertActive)
            return;

        isAlertActive = true;
        alertTimer = 0f;
        isRedLightOn = true;

        batmanLight.enabled = false;

        redAlertLight.enabled = true;
        blueAlertLight.enabled = false;

        if (!alarmAudio.isPlaying)
            alarmAudio.Play();
    }

    /// <summary>
    /// Disables alert mode and resets lights and sound
    /// </summary>
    void DisableAlert()
    {
        isAlertActive = false;
        alertTimer = 0f;

        redAlertLight.enabled = false;
        blueAlertLight.enabled = false;

        if (alarmAudio.isPlaying)
            alarmAudio.Stop();
    }

    /// <summary>
    /// Alternates red and blue lights while Alert mode is active
    /// </summary>
    void HandleAlertLights()
    {
        if (!isAlertActive)
            return;

        alertTimer += Time.deltaTime;

        if (alertTimer >= alertBlinkInterval)
        {
            isRedLightOn = !isRedLightOn;

            redAlertLight.enabled = isRedLightOn;
            blueAlertLight.enabled = !isRedLightOn;

            alertTimer = 0f;
        }
    }
}
