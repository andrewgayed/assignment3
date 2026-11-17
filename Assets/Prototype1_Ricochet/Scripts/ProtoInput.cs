using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace Ricochet
{
    /// <summary>Keyboard input that works with either Input System setting (new or legacy).</summary>
    public static class ProtoInput
    {
        /// <summary>WASD movement, 8 directions, length at most 1.</summary>
        public static Vector2 Move()
        {
            float x = Axis(Key(KeyId.D), Key(KeyId.A));
            float y = Axis(Key(KeyId.W), Key(KeyId.S));
            var v = new Vector2(x, y);
            return v.sqrMagnitude > 1f ? v.normalized : v;
        }

        /// <summary>Held arrow key as a cardinal direction (Vanguard-style 4-way fire), or zero.</summary>
        public static Vector2 FireDirection()
        {
            if (Key(KeyId.Up)) return Vector2.up;
            if (Key(KeyId.Down)) return Vector2.down;
            if (Key(KeyId.Left)) return Vector2.left;
            if (Key(KeyId.Right)) return Vector2.right;
            return Vector2.zero;
        }

        public static bool RestartPressed() => KeyDown(KeyId.R);

        static float Axis(bool positive, bool negative) => (positive ? 1f : 0f) - (negative ? 1f : 0f);

        enum KeyId { W, A, S, D, Up, Down, Left, Right, R }

#if ENABLE_INPUT_SYSTEM
        static KeyControl Control(KeyId id)
        {
            var k = Keyboard.current;
            if (k == null) return null;
            switch (id)
            {
                case KeyId.W: return k.wKey;
                case KeyId.A: return k.aKey;
                case KeyId.S: return k.sKey;
                case KeyId.D: return k.dKey;
                case KeyId.Up: return k.upArrowKey;
                case KeyId.Down: return k.downArrowKey;
                case KeyId.Left: return k.leftArrowKey;
                case KeyId.Right: return k.rightArrowKey;
                default: return k.rKey;
            }
        }
        static bool Key(KeyId id) { var c = Control(id); return c != null && c.isPressed; }
        static bool KeyDown(KeyId id) { var c = Control(id); return c != null && c.wasPressedThisFrame; }
#else
        static KeyCode Code(KeyId id)
        {
            switch (id)
            {
                case KeyId.W: return KeyCode.W;
                case KeyId.A: return KeyCode.A;
                case KeyId.S: return KeyCode.S;
                case KeyId.D: return KeyCode.D;
                case KeyId.Up: return KeyCode.UpArrow;
                case KeyId.Down: return KeyCode.DownArrow;
                case KeyId.Left: return KeyCode.LeftArrow;
                case KeyId.Right: return KeyCode.RightArrow;
                default: return KeyCode.R;
            }
        }
        static bool Key(KeyId id) => Input.GetKey(Code(id));
        static bool KeyDown(KeyId id) => Input.GetKeyDown(Code(id));
#endif
    }
}
