using UnityEngine;

namespace Ricochet
{
    /// <summary>First-person walker: WASD on the ground, mouse look, cursor locked while playing (Esc frees it,
    /// click to lock again). No jump or sprint.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class FpsPlayer : MonoBehaviour
    {
        public float moveSpeed = 7f;
        public float lookSensitivity = 2f;
        public float gravity = 20f;
        [Tooltip("Camera height above the player's feet.")]
        public float eyeHeight = 1.6f;

        CharacterController cc;
        Transform cam;
        float pitch, fallSpeed;

        void Awake()
        {
            cc = GetComponent<CharacterController>();
            var c = GetComponentInChildren<Camera>();
            if (c == null)
            {
                c = new GameObject("FPS Camera").AddComponent<Camera>();
                c.tag = "MainCamera";
                c.transform.SetParent(transform, false);
            }
            cam = c.transform;
            cam.localPosition = new Vector3(0f, eyeHeight - cc.height / 2f, 0f);
            cam.localRotation = Quaternion.identity;
        }

        void Start() => LockCursor(true);

        void Update()
        {
            if (ProtoInput.UnlockCursorPressed()) LockCursor(false);
            else if (Cursor.lockState != CursorLockMode.Locked && ProtoInput.FireHeld()) LockCursor(true);

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 look = ProtoInput.LookDelta() * lookSensitivity;
                transform.Rotate(0f, look.x, 0f);
                pitch = Mathf.Clamp(pitch - look.y, -85f, 85f);
                cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }

            Vector2 m = ProtoInput.Move();
            Vector3 v = (transform.right * m.x + transform.forward * m.y) * moveSpeed;
            fallSpeed = cc.isGrounded ? -1f : fallSpeed - gravity * Time.deltaTime;
            v.y = fallSpeed;
            cc.Move(v * Time.deltaTime);
        }

        static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
