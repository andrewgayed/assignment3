using UnityEngine;

namespace Tunnels
{
    /// <summary>Angled overhead camera that smoothly follows the player around the big arena.</summary>
    public class TunnelCameraFollow : MonoBehaviour
    {
        public Transform target;
        [Tooltip("Camera position relative to the player.")]
        public Vector3 offset = new Vector3(0f, 16f, -12f);
        [Tooltip("Point the camera looks at, relative to the player (a little ahead).")]
        public Vector3 lookOffset = new Vector3(0f, 0f, 1.5f);
        public float smoothTime = 0.25f;

        Vector3 velocity;

        void LateUpdate()
        {
            if (target == null) return;
            Vector3 goal = target.position + offset;
            transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
            transform.LookAt(target.position + lookOffset);
        }

        public void SnapNow()
        {
            if (target == null) return;
            transform.position = target.position + offset;
            transform.LookAt(target.position + lookOffset);
        }
    }
}
