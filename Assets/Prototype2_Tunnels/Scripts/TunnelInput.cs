using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Tunnels
{
    /// <summary>WASD move, arrow keys 4-way fire, R restart. Works with the new or legacy Input System.</summary>
    public static class TunnelInput
    {
        public static Vector2 Move()
        {
            var v = new Vector2((Held(K.D) ? 1 : 0) - (Held(K.A) ? 1 : 0), (Held(K.W) ? 1 : 0) - (Held(K.S) ? 1 : 0));
            return v.sqrMagnitude > 1f ? v.normalized : v;
        }

        public static Vector2 FireDirection()
        {
            if (Held(K.Up)) return Vector2.up;
            if (Held(K.Down)) return Vector2.down;
            if (Held(K.Left)) return Vector2.left;
            if (Held(K.Right)) return Vector2.right;
            return Vector2.zero;
        }

        public static bool RestartPressed() => Pressed(K.R);

        enum K { W, A, S, D, Up, Down, Left, Right, R }

#if ENABLE_INPUT_SYSTEM
        static UnityEngine.InputSystem.Controls.KeyControl C(K k)
        {
            var kb = Keyboard.current;
            if (kb == null) return null;
            switch (k)
            {
                case K.W: return kb.wKey; case K.A: return kb.aKey; case K.S: return kb.sKey; case K.D: return kb.dKey;
                case K.Up: return kb.upArrowKey; case K.Down: return kb.downArrowKey;
                case K.Left: return kb.leftArrowKey; case K.Right: return kb.rightArrowKey;
                default: return kb.rKey;
            }
        }
        static bool Held(K k) { var c = C(k); return c != null && c.isPressed; }
        static bool Pressed(K k) { var c = C(k); return c != null && c.wasPressedThisFrame; }
#else
        static KeyCode C(K k)
        {
            switch (k)
            {
                case K.W: return KeyCode.W; case K.A: return KeyCode.A; case K.S: return KeyCode.S; case K.D: return KeyCode.D;
                case K.Up: return KeyCode.UpArrow; case K.Down: return KeyCode.DownArrow;
                case K.Left: return KeyCode.LeftArrow; case K.Right: return KeyCode.RightArrow;
                default: return KeyCode.R;
            }
        }
        static bool Held(K k) => Input.GetKey(C(k));
        static bool Pressed(K k) => Input.GetKeyDown(C(k));
#endif
    }
}
