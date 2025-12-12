using UnityEngine;

public class SignalBatController : MonoBehaviour
{
    /// <summary>
    /// Reference to the Signal-Bat light
    /// </summary>
    public Light signalBatLight;

    /// <summary>
    /// Tracks whether the Signal-Bat is currently on or off
    /// </summary>
    private bool isSignalOn = false;

    void Update()
    {
        CheckInput();
    }

    /// <summary>
    /// Toggles the Signal-Bat light using the B key
    /// </summary>
    void CheckInput()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            isSignalOn = !isSignalOn;
            signalBatLight.enabled = isSignalOn;
        }
    }
}
