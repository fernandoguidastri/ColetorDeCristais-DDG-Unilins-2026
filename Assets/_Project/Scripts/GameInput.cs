using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Camada de entrada que funciona tanto com o Input Manager antigo
/// quanto com o novo Input System (padrão no Unity 6).
/// </summary>
public static class GameInput
{
    public static Vector2 Move
    {
        get
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#elif ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k == null) return Vector2.zero;
            float x = 0f, y = 0f;
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
            if (k.sKey.isPressed || k.downArrowKey.isPressed) y -= 1f;
            if (k.wKey.isPressed || k.upArrowKey.isPressed) y += 1f;
            return new Vector2(x, y);
#else
            return Vector2.zero;
#endif
        }
    }

    public static bool SprintHeld
    {
        get
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
#elif ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && (k.leftShiftKey.isPressed || k.rightShiftKey.isPressed);
#else
            return false;
#endif
        }
    }

    public static bool InteractPressed
    {
        get
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.E);
#elif ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && k.eKey.wasPressedThisFrame;
#else
            return false;
#endif
        }
    }

    public static bool DashPressed
    {
        get
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.Space);
#elif ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && k.spaceKey.wasPressedThisFrame;
#else
            return false;
#endif
        }
    }

    public static bool PulsePressed
    {
        get
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.Q);
#elif ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && k.qKey.wasPressedThisFrame;
#else
            return false;
#endif
        }
    }

    /// <summary>F3: liga/desliga o contador de FPS (para conferir o desempenho em outros PCs).</summary>
    public static bool FpsTogglePressed
    {
        get
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.F3);
#elif ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && k.f3Key.wasPressedThisFrame;
#else
            return false;
#endif
        }
    }

    public static bool ScreenshotPressed
    {
        get
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.F12);
#elif ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && k.f12Key.wasPressedThisFrame;
#else
            return false;
#endif
        }
    }

    public static bool PausePressed
    {
        get
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
#elif ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame);
#else
            return false;
#endif
        }
    }
}
