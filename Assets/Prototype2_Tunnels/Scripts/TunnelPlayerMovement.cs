using UnityEngine;

namespace Tunnels
{
    /// <summary>WASD movement on the ground plane. A power-up multiplies the speed for a few seconds.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TunnelPlayerMovement : MonoBehaviour
    {
        public float moveSpeed = 7f;
        [HideInInspector] public float speedMultiplier = 1f;

        Rigidbody rb;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        void FixedUpdate()
        {
            Vector2 m = TunnelInput.Move();
            Vector3 v = new Vector3(m.x, 0f, m.y) * moveSpeed * speedMultiplier;
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = v;
#else
            rb.velocity = v;
#endif
        }
    }
}
