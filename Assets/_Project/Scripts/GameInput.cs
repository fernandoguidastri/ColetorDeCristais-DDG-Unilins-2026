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

    /// <summary>Teclas 1, 2 e 3 (escolha de melhoria ao subir de nível). Devolve 1 a 3, ou 0 se nenhuma foi apertada.</summary>
    public static int ChoicePressed
    {
        get
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) return 1;
            if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) return 2;
            if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) return 3;
            return 0;
#elif ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k == null) return 0;
            if (k.digit1Key.wasPressedThisFrame || k.numpad1Key.wasPressedThisFrame) return 1;
            if (k.digit2Key.wasPressedThisFrame || k.numpad2Key.wasPressedThisFrame) return 2;
            if (k.digit3Key.wasPressedThisFrame || k.numpad3Key.wasPressedThisFrame) return 3;
            return 0;
#else
            return 0;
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
