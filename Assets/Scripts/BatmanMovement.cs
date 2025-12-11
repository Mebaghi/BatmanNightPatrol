using UnityEngine;

public class BatmanMovement : MonoBehaviour
{
    [Header("Speed Settings")]
    public float normalSpeed = 2f;        // سرعت عادی
    public float boostSpeed = 4f;         // سرعت در حالت بوست (Shift)

    [Header("Turn Settings")]
    public float normalTurnSpeed = 120f;  // سرعت چرخش عادی
    public float boostTurnSpeed = 200f;   // سرعت چرخش در حالت بوست

    private float currentSpeed;           // سرعت فعلی
    private float currentTurnSpeed;       // سرعت چرخش فعلی

    void Update()
    {
        HandleSpeed();
        HandleMovement();
        HandleRotation();
    }

    /// <summary>
    /// انتخاب سرعت عادی یا بوست بر اساس کلید Shift
    /// </summary>
    void HandleSpeed()
    {
        bool isBoosting = Input.GetKey(KeyCode.LeftShift);

        currentSpeed = isBoosting ? boostSpeed : normalSpeed;
        currentTurnSpeed = isBoosting ? boostTurnSpeed : normalTurnSpeed;
    }

    /// <summary>
    /// حرکت جلو و عقب بر اساس جهت نگاه بتمن
    /// </summary>
    void HandleMovement()
    {
        float moveInput = Input.GetAxis("Vertical");
        Vector3 movement = transform.forward * moveInput * currentSpeed * Time.deltaTime;
        transform.position += movement;
    }

    /// <summary>
    /// چرخش به چپ و راست با جهت صحیح (A = چپ ، D = راست)
    /// </summary>
    void HandleRotation()
    {
        float rotInput = Input.GetAxis("Horizontal");

        if (rotInput != 0f)
        {
            // ضرب در -۱ برای اصلاح جهت چرخش
            float turnAmount = -rotInput * currentTurnSpeed * Time.deltaTime;
            transform.rotation *= Quaternion.Euler(0f, turnAmount, 0f);
        }
    }
}
