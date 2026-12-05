using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Chapter8
{
    /// <summary>
    /// 输入兼容层：旧 Input Manager 与新 Input System 均可编译、均可运行。
    /// </summary>
    public static class InputCompat
    {
        public static bool MouseDownThisFrame
        {
            get
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return Input.GetMouseButtonDown(0);
#elif ENABLE_INPUT_SYSTEM
                return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
                return false;
#endif
            }
        }

        public static bool MouseHeld
        {
            get
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return Input.GetMouseButton(0);
#elif ENABLE_INPUT_SYSTEM
                return Mouse.current != null && Mouse.current.leftButton.isPressed;
#else
                return false;
#endif
            }
        }

        public static Vector2 MousePosition
        {
            get
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return Input.mousePosition;
#elif ENABLE_INPUT_SYSTEM
                return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
                return Vector2.zero;
#endif
            }
        }

        /// <summary>左右输入：方向键 / A、D。</summary>
        public static float Horizontal
        {
            get
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return Input.GetAxisRaw("Horizontal");
#elif ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                if (k == null) return 0f;
                float x = ((k.dKey.isPressed || k.rightArrowKey.isPressed) ? 1f : 0f)
                        - ((k.aKey.isPressed || k.leftArrowKey.isPressed) ? 1f : 0f);
                return x;
#else
                return 0f;
#endif
            }
        }

        /// <summary>R 键：重新开始。</summary>
        public static bool RestartPressed
        {
            get
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return Input.GetKeyDown(KeyCode.R);
#elif ENABLE_INPUT_SYSTEM
                return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
                return false;
#endif
            }
        }

        /// <summary>Esc 键：结束场景返回游戏。</summary>
        public static bool CancelPressed
        {
            get
            {
#if ENABLE_LEGACY_INPUT_MANAGER
                return Input.GetKeyDown(KeyCode.Escape);
#elif ENABLE_INPUT_SYSTEM
                return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
                return false;
#endif
            }
        }
    }
}
