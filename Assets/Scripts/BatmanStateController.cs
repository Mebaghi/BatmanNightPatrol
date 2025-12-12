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
        Alert       // Warning mode (blinking light)
    }

    [Header("Current State")]
    public BatmanState currentState = BatmanState.Normal;

    [Header("References")]
    public BatmanMovement movementScript;   // Controls Batman movement speed
    public Light batmanLight;               // Light placed on Batman's head

    [Header("Alert Settings")]
    public float alertBlinkInterval = 0.3f; // Time between light blinks (seconds)

    private bool isAlertActive = false;      // Is Alert mode currently active?
    private float alertTimer = 0f;           // Timer for blinking logic

    void Update()
    {
        CheckInput();
        UpdateBatmanState();
        HandleAlertLight();
    }

    /// <summary>
    /// Checks keyboard input and changes Batman state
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

                // Normal movement and light
                movementScript.normalSpeed = 2f;
                movementScript.boostSpeed = 4f;
                batmanLight.intensity = 2f;
                break;

            case BatmanState.Stealth:
                // Disable alert behavior
                isAlertActive = false;
                batmanLight.enabled = true;

                // Slow movement and low light
                movementScript.normalSpeed = 1f;
                movementScript.boostSpeed = 2f;
                batmanLight.intensity = 0.4f;
                break;

            case BatmanState.Alert:
                // Enable alert blinking
                isAlertActive = true;
                break;
        }
    }

    /// <summary>
    /// Makes the Batman light blink when Alert mode is active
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
