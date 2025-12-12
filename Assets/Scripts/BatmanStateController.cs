using UnityEngine;

public class BatmanStateController : MonoBehaviour
{
    /// <summary>
    /// All possible states of Batman
    /// </summary>
    public enum BatmanState
    {
        Normal,     // Normal patrol mode
        Stealth,    // Slow movement + low light
        Alert       // Alert mode (red/blue blinking + alarm)
    }

    [Header("Current State")]
    public BatmanState currentState = BatmanState.Normal;

    [Header("References")]
    public BatmanMovement movementScript;   // Controls movement speed
    public Light batmanLight;               // Main light on Batman's head
    public Light redAlertLight;             // Red alert light
    public Light blueAlertLight;            // Blue alert light
    public AudioSource alarmAudio;           // Alarm sound source

    [Header("Alert Settings")]
    public float alertBlinkInterval = 0.3f; // Time between red/blue switches

    private bool isAlertActive = false;      // Is Alert mode active?
    private float alertTimer = 0f;           // Timer for blinking

    void Update()
    {
        CheckInput();
        UpdateBatmanState();
        HandleAlertLights();
    }

    /// <summary>
    /// Checks keyboard input and switches Batman state
    /// N     -> Normal
    /// C     -> Stealth
    /// Space -> Alert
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
        isAlertActive = true;

        batmanLight.enabled = false;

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
            redAlertLight.enabled = !redAlertLight.enabled;
            blueAlertLight.enabled = !blueAlertLight.enabled;
            alertTimer = 0f;
        }
    }
}
