using UnityEngine;

public class BatmanStateController : MonoBehaviour
{
    /// <summary>
    /// حالت‌های ممکن برای بتمن:
    /// Normal = حالت عادی
    /// Stealth = حالت مخفی‌کاری
    /// Alert = حالت هشدار
    /// </summary>
    public enum BatmanState
    {
        Normal,
        Stealth,
        Alert
    }

    [Header("Current State")]
    public BatmanState currentState = BatmanState.Normal;

    void Update()
    {
        CheckInput();        // گرفتن ورودی از صفحه کلید
        UpdateBatmanState(); // اجرا کردن حالت انتخاب شده
    }

    /// <summary>
    /// بررسی اینکه کاربر چه کلیدی زده و تغییر حالت بر اساس آن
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
    /// اجرای منطق مربوط به هر حالت بتمن
    /// فعلاً فقط پیام در کنسول چاپ می‌کنیم
    /// بعداً رفتار کامل می‌کنیم
    /// </summary>
    void UpdateBatmanState()
    {
        switch (currentState)
        {
            case BatmanState.Normal:
                Debug.Log("Batman is in NORMAL mode");
                break;

            case BatmanState.Stealth:
                Debug.Log("Batman is in STEALTH mode");
                break;

            case BatmanState.Alert:
                Debug.Log("Batman is in ALERT mode");
                break;
        }
    }
}
