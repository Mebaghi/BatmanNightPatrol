using UnityEngine;

public class BatmanStateController : MonoBehaviour
{
    /// <summary>
    /// حالت‌های بتمن:
    /// Normal = حالت عادی
    /// Stealth = مخفی‌کاری (سرعت و نور کم)
    /// Alert = هشدار (در گام بعد فعال می‌کنیم)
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
    public BatmanMovement movementScript;   // اسکریپت کنترل حرکت
    public Light batmanLight;               // نوری که روی سر بتمن قرار دارد

    void Update()
    {
        CheckInput();        // دریافت کلیدها برای تغییر حالت
        UpdateBatmanState(); // اعمال رفتار حالت‌ها
    }

    /// <summary>
    /// بررسی کلیدهای N، C و Space برای تغییر حالت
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
    /// رفتار مربوط به هر حالت را اعمال می‌کند
    /// Normal = نور و سرعت عادی
    /// Stealth = سرعت کمتر + نور ضعیف‌تر
    /// Alert = در گام بعد کامل می‌کنیم
    /// </summary>
    void UpdateBatmanState()
    {
        switch (currentState)
        {
            case BatmanState.Normal:
                movementScript.normalSpeed = 2f;   // سرعت عادی
                batmanLight.intensity = 2f;        // نور عادی
                break;

            case BatmanState.Stealth:
                movementScript.normalSpeed = 1f;   // سرعت کمتر
                batmanLight.intensity = 0.4f;      // نور خیلی کم
                break;

            case BatmanState.Alert:
                // در گام ۵ کامل می‌شود (نور چشمک‌زن + آلارم)
                break;
        }
    }
}
