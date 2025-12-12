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
        Alert       // Alert mode (blinking light + alarm sound)
    }

    [Header("Current State")]
    public BatmanState currentState = BatmanState.Normal;

    [Header("References")]
    public BatmanMovement movementScript;   // Controls Batman movement
    public Light batmanLight;               // Light placed on Batman's head
    public AudioSource alarmAudio;           // Alarm sound source

    [Header("Alert Settings")]
    public float alertBlinkInterval = 0.3f; // Time between light blinks (seconds)

    private bool isAlertActive = false;      // Is Alert mode active?
    private float alertTimer = 0f;           // Timer for blinking logic

    void Update()
    {
        CheckInput();
        UpdateBatmanState();
        HandleAlertLight();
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
        {
            currentState = BatmanState.Normal;
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            currentState = BatmanState.Stealth;
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            currentState = BatmanState.Alert;
        }
    }

    /// <summary>
    /// Applies behavior based on the current Batman state
    /// </summary>
    void UpdateBatmanState()
    {
        switch (currentState)
        {
            case BatmanState.Normal:
                // Disable alert behavior
                isAlertActive = false;
                batmanLight.enabled = true;

                // Stop alarm sound
                if (alarmAudio.isPlaying)
                    alarmAudio.Stop();

                // Normal movement and light
                movementScript.normalSpeed = 2f;
                movementScript.boostSpeed = 4f;
                batmanLight.intensity = 2f;
                break;

            case BatmanState.Stealth:
                // Disable alert behavior
                isAlertActive = false;
                batmanLight.enabled = true;

                // Stop alarm sound
                if (alarmAudio.isPlaying)
                    alarmAudio.Stop();

                // Slow movement and low light
                movementScript.normalSpeed = 1f;
                movementScript.boostSpeed = 2f;
                batmanLight.intensity = 0.4f;
                break;

            case BatmanState.Alert:
                // Enable alert behavior
                isAlertActive = true;

                // Play alarm sound (looped)
                if (!alarmAudio.isPlaying)
                    alarmAudio.Play();

                break;
        }
    }

    /// <summary>
    /// Makes the Batman light blink on and off during Alert mode
    /// </summary>
    void HandleAlertLight()
    {
        if (!isAlertActive)
            return;

        alertTimer += Time.deltaTime;

        if (alertTimer >= alertBlinkInterval)
        {
            batmanLight.enabled = !batmanLight.enabled;
            alertTimer = 0f;
        }
    }
}
