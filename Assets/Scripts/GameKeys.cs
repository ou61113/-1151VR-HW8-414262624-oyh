using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// 全新專案使用內建輸入，也可放進已安裝新 Input System 的專案。
public static class GameKeys
{
#if ENABLE_INPUT_SYSTEM
    static Keyboard K => Keyboard.current;
    public static float Horizontal => K == null ? 0 : (K.rightArrowKey.isPressed ? 1 : 0) - (K.leftArrowKey.isPressed ? 1 : 0);
    public static bool Jump => K != null && K.spaceKey.wasPressedThisFrame;
    public static bool Restart => K != null && K.rKey.wasPressedThisFrame;
    public static bool Confirm => Jump || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        || (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame);
#else
    public static float Horizontal => (Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
    public static bool Jump => Input.GetKeyDown(KeyCode.Space);
    public static bool Restart => Input.GetKeyDown(KeyCode.R);
    public static bool Confirm => Jump || Input.GetMouseButtonDown(0) ||
        (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
#endif
}
