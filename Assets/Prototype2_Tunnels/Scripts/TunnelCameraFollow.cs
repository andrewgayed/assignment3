using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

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
       
        [Header("Camera Zoom")]
        public float zoomSpeed = 0.75f;
        public float minZoom = 0.5f;
        public float maxZoom = 6f;

        float zoom = 1f;

        void LateUpdate()
        {
            if (target == null) return;
            Vector3 goal = target.position + offset * zoom;
            transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
            transform.LookAt(target.position + lookOffset);
            HandleZoom();
        }

        public void SnapNow()
        {
            if (target == null) return;
            transform.position = target.position + offset;
            transform.LookAt(target.position + lookOffset);
        }
        void HandleZoom()
        {
            float scroll = 0f;

        #if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
                scroll = Mouse.current.scroll.ReadValue().y / 120f;
        #elif ENABLE_LEGACY_INPUT_MANAGER
            scroll = Input.mouseScrollDelta.y;
        #endif

            zoom -= scroll * zoomSpeed;
            zoom = Mathf.Clamp(zoom, minZoom, maxZoom);
        }
    }
}
