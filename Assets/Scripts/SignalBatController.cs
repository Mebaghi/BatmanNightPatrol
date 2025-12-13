using UnityEngine;

public class SignalBatController : MonoBehaviour
{
    /// <summary>
    /// Reference to the Bat-Signal light
    /// </summary>
    public Light batSignalLight;

    /// <summary>
    /// Amount of horizontal movement (very small)
    /// </summary>
    public float swayAmount = 1.5f;

    /// <summary>
    /// Speed of the sway movement
    /// </summary>
    public float swaySpeed = 1f;

    private bool isActive = false;
    private Vector3 startPosition;

    void Start()
    {
        // Store the original position of the Bat-Signal
        startPosition = transform.position;
    }

    void Update()
    {
        HandleInput();
        SwaySignal();
    }

    /// <summary>
    /// Toggle Bat-Signal using B key
    /// </summary>
    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            isActive = !isActive;
            batSignalLight.enabled = isActive;

            // Reset position when turning off
            if (!isActive)
                transform.position = startPosition;
        }
    }

    /// <summary>
    /// Creates a gentle left-right sway while the signal is active
    /// </summary>
    void SwaySignal()
    {
        if (!isActive)
            return;

        float offset = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
        transform.position = startPosition + new Vector3(offset, 0f, 0f);
    }
}
