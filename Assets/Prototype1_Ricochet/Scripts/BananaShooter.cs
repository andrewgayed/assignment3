using UnityEngine;

namespace Ricochet
{
    /// <summary>FPS fire: left click throws a banana from the camera where you look. The banana is a
    /// RicochetBullet with full 3D bounces; its own model and materials are kept.</summary>
    public class BananaShooter : MonoBehaviour
    {
        [Tooltip("The banana model (FastMesh Fruit-Banana prefab). Empty = a yellow sphere.")]
        public GameObject bananaPrefab;
        [Tooltip("The banana is scaled so its longest side is this many meters.")]
        public float bananaLength = 0.4f;
        public float fireCooldown = 0.25f;
        [Tooltip("How far in front of the camera the banana appears.")]
        public float spawnOffset = 0.8f;

        [Header("Shot tuning (copied onto each banana)")]
        public float shotSpeed = 25f;
        public int maxBounces = 3;
        public float shotLifetime = 6f;
        public float speedMultiplierPerBounce = 1f;
        public bool canHitSelf = false;
        public float shotRadius = 0.15f;

        float cooldown;
        Collider col;
        Transform cam;

        void Awake()
        {
            col = GetComponent<Collider>();
            var c = GetComponentInChildren<Camera>();
            cam = c != null ? c.transform : transform;
        }

        void Update()
        {
            cooldown -= Time.deltaTime;
            if (Cursor.lockState == CursorLockMode.Locked && ProtoInput.FireHeld() && cooldown <= 0f)
            {
                Fire(cam.forward);
                cooldown = fireCooldown;
            }
        }

        void Fire(Vector3 dir)
        {
            Vector3 at = cam.position + dir * spawnOffset;
            GameObject go = bananaPrefab != null ? MakeBanana(at, dir) :
                ProtoShapes.Make(PrimitiveType.Sphere, "Shot", at, Vector3.one * shotRadius * 2f, Color.yellow,
                                 keepCollider: false);
            var b = go.AddComponent<RicochetBullet>();
            b.speed = shotSpeed;
            b.radius = shotRadius;
            b.maxBounces = maxBounces;
            b.lifetime = shotLifetime;
            b.speedMultiplierPerBounce = speedMultiplierPerBounce;
            b.canHitSelf = canHitSelf;
            b.flattenToPlane = false;
            b.tintShot = bananaPrefab == null;
            b.Launch(dir, col);
            ProtoStats.ShotsFired++;
        }

        GameObject MakeBanana(Vector3 at, Vector3 dir)
        {
            var go = Instantiate(bananaPrefab, at, Quaternion.identity); // measured unrotated, turned below
            go.name = "Banana";
            // The shot moves itself with sphere casts, so the model must not collide on its own.
            foreach (var c in go.GetComponentsInChildren<Collider>()) Destroy(c);
            foreach (var r in go.GetComponentsInChildren<Rigidbody>()) Destroy(r);

            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length > 0)
            {
                var bounds = renderers[0].bounds;
                foreach (var r in renderers) bounds.Encapsulate(r.bounds);
                float longest = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
                if (longest > 1e-4f) go.transform.localScale *= bananaLength / longest;
            }
            go.transform.rotation = Quaternion.LookRotation(dir);
            return go;
        }
    }
}
