using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Ricochet
{
    /// <summary>Space throws a boomerang the way the gorilla is facing. One in the air at a time.</summary>
    public class BoomerangThrower : MonoBehaviour
    {
        public float spawnOffset = 1.1f;
        [Tooltip("Copied onto each boomerang. Higher = tighter curve to the right.")]
        public float curveDegreesPerSecond = 150f;
        public float speed = 13f;

        Boomerang current;
        GorillaModel gorilla;
        Collider col;

        void Awake()
        {
            gorilla = GetComponent<GorillaModel>();
            col = GetComponent<Collider>();
        }

        void Update()
        {
            if (!ThrowPressed() || current != null) return;
            Vector3 dir = gorilla != null ? gorilla.Facing : transform.forward;
            dir.y = 0f;
            if (dir.sqrMagnitude < 1e-4f) dir = Vector3.forward;
            dir.Normalize();

            var go = new GameObject("Boomerang");
            go.transform.position = transform.position + dir * spawnOffset;
            current = go.AddComponent<Boomerang>();
            current.speed = speed;
            current.curveDegreesPerSecond = curveDegreesPerSecond;
            current.Throw(dir, transform, col);
            if (gorilla != null) gorilla.Punch(dir);
        }

        static bool ThrowPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Space);
#endif
        }
    }
}
