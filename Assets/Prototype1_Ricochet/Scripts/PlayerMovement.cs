using UnityEngine;

namespace Ricochet
{
    /// <summary>WASD movement in 8 directions on the ground plane; the ship collides with buildings.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        public static readonly Color ShipColor = new Color(0.3f, 0.95f, 1f);
        public float moveSpeed = 7f;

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
            Vector2 m = ProtoInput.Move();
            Vector3 v = new Vector3(m.x, 0f, m.y) * moveSpeed; // W = +Z (away from the camera)
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = v;
#else
            rb.velocity = v;
#endif
        }
    }
}
