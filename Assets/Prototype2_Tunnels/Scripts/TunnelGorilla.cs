using UnityEngine;

namespace Tunnels
{
    /// <summary>
    /// A blocky Rampage-style gorilla built from primitives (visual only, no colliders).
    /// Turns toward movement / the last shot, swings arms and legs while walking, and throws a
    /// punch with alternating arms on every shot. Flashes when hit or powered up.
    /// </summary>
    public class TunnelGorilla : MonoBehaviour
    {
        public static readonly Color Fur = new Color(0.38f, 0.23f, 0.12f);
        public static readonly Color Skin = new Color(0.78f, 0.6f, 0.42f);
        public static readonly Color Brow = new Color(0.2f, 0.12f, 0.06f);

        [Tooltip("Model's ground level relative to the player's center (center flies at play height).")]
        public float footOffset = -0.5f;
        public float turnSpeed = 720f;
        public float walkSwingDegrees = 30f;
        public float walkSwingSpeed = 11f;
        public float punchDuration = 0.16f;

        Transform model, leftShoulder, rightShoulder, leftHip, rightHip;
        Renderer[] renderers;
        Color[] baseColors;
        Rigidbody rb;
        Vector3 facing = Vector3.forward;
        float facingLock, walkPhase, punchTime = -1f, flash;
        bool punchLeft;

        /// <summary>The way the gorilla is facing on the ground plane (last move or shot).</summary>
        public Vector3 Facing => facing;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            model = new GameObject("GorillaModel").transform;
            model.SetParent(transform, false);
            model.localPosition = new Vector3(0f, footOffset, 0f);

            // Legs (pivot at the hip so they can swing).
            leftHip = Pivot("LeftHip", new Vector3(-0.27f, 0.6f, 0f));
            rightHip = Pivot("RightHip", new Vector3(0.27f, 0.6f, 0f));
            Part(leftHip, "LeftLeg", new Vector3(0f, -0.3f, 0f), new Vector3(0.36f, 0.6f, 0.42f), Fur);
            Part(rightHip, "RightLeg", new Vector3(0f, -0.3f, 0f), new Vector3(0.36f, 0.6f, 0.42f), Fur);

            // Torso with a lighter chest.
            Part(model, "Body", new Vector3(0f, 1.05f, 0f), new Vector3(1.05f, 0.95f, 0.72f), Fur);
            Part(model, "Chest", new Vector3(0f, 1.0f, 0.37f), new Vector3(0.62f, 0.55f, 0.04f), Skin);

            // Head: block, heavy brow, muzzle, eyes.
            Part(model, "Head", new Vector3(0f, 1.78f, 0.05f), new Vector3(0.62f, 0.52f, 0.56f), Fur);
            Part(model, "Brow", new Vector3(0f, 1.93f, 0.33f), new Vector3(0.66f, 0.1f, 0.14f), Brow);
            Part(model, "Muzzle", new Vector3(0f, 1.66f, 0.35f), new Vector3(0.42f, 0.22f, 0.14f), Skin);
            Part(model, "LeftEye", new Vector3(-0.14f, 1.83f, 0.34f), new Vector3(0.12f, 0.08f, 0.04f), Color.white);
            Part(model, "RightEye", new Vector3(0.14f, 1.83f, 0.34f), new Vector3(0.12f, 0.08f, 0.04f), Color.white);
            Part(model, "LeftPupil", new Vector3(-0.12f, 1.83f, 0.36f), new Vector3(0.05f, 0.06f, 0.02f), Color.black);
            Part(model, "RightPupil", new Vector3(0.12f, 1.83f, 0.36f), new Vector3(0.05f, 0.06f, 0.02f), Color.black);

            // Long gorilla arms (pivot at the shoulder) with big fists near the ground.
            leftShoulder = Pivot("LeftShoulder", new Vector3(-0.66f, 1.4f, 0f));
            rightShoulder = Pivot("RightShoulder", new Vector3(0.66f, 1.4f, 0f));
            foreach (var s in new[] { leftShoulder, rightShoulder })
            {
                Part(s, "Arm", new Vector3(0f, -0.48f, 0f), new Vector3(0.34f, 1.0f, 0.38f), Fur);
                Part(s, "Fist", new Vector3(0f, -1.02f, 0.02f), new Vector3(0.42f, 0.3f, 0.44f), Skin);
            }

            renderers = model.GetComponentsInChildren<Renderer>();
            baseColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) baseColors[i] = renderers[i].material.color;
        }

        Transform Pivot(string name, Vector3 localPos)
        {
            var p = new GameObject(name).transform;
            p.SetParent(model, false);
            p.localPosition = localPos;
            return p;
        }

        static void Part(Transform parent, string name, Vector3 localPos, Vector3 size, Color color)
        {
            var go = TunnelShapes.Make(PrimitiveType.Cube, name, Vector3.zero, Vector3.one, color, keepCollider: false);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = size;
        }

        /// <summary>Called by PlayerShooter on every shot: face the shot and punch.</summary>
        public void Punch(Vector3 dir)
        {
            facing = dir;
            facingLock = 0.35f;
            punchTime = 0f;
            punchLeft = !punchLeft;
        }

        Color flashColor = Color.white;

        public void Flash() { flash = 0.15f; flashColor = Color.white; }
        public void FlashColor(Color c, float seconds = 0.25f) { flash = seconds; flashColor = c; }

        void Update()
        {
            Vector3 v = Vector3.zero;
            if (rb != null)
            {
#if UNITY_6000_0_OR_NEWER
                v = rb.linearVelocity;
#else
                v = rb.velocity;
#endif
                v.y = 0f;
            }
            bool moving = v.sqrMagnitude > 0.05f;

            facingLock -= Time.deltaTime;
            if (facingLock <= 0f && moving) facing = v.normalized;
            var targetRot = Quaternion.LookRotation(facing, Vector3.up);
            model.rotation = Quaternion.RotateTowards(model.rotation, targetRot, turnSpeed * Time.deltaTime);

            // Walk cycle: legs and arms swing in opposition.
            walkPhase = moving ? walkPhase + Time.deltaTime * walkSwingSpeed : Mathf.MoveTowards(walkPhase, 0f, Time.deltaTime * 4f);
            float swing = Mathf.Sin(walkPhase) * walkSwingDegrees * (moving ? 1f : 0f);
            leftHip.localRotation = Quaternion.Euler(swing, 0f, 0f);
            rightHip.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            float leftArm = -swing * 0.8f, rightArm = swing * 0.8f;

            // Punch: the active arm snaps forward (-90 degrees around X) and returns.
            if (punchTime >= 0f)
            {
                punchTime += Time.deltaTime;
                float k = punchTime / punchDuration;
                float punch = -95f * Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI);
                if (punchLeft) leftArm = punch; else rightArm = punch;
                if (k >= 1f) punchTime = -1f;
            }
            leftShoulder.localRotation = Quaternion.Euler(leftArm, 0f, 0f);
            rightShoulder.localRotation = Quaternion.Euler(rightArm, 0f, 0f);

            if (flash > 0f)
            {
                flash -= Time.deltaTime;
                for (int i = 0; i < renderers.Length; i++)
                    renderers[i].material.color = flash > 0f ? flashColor : baseColors[i];
            }
        }
    }
}
