using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ricochet
{
    /// <summary>
    /// Builds the whole 3D test arena at runtime: ground, low border walls, "city building" blocks of
    /// different heights, targets, the player, an angled overhead camera and a light. Everything happens
    /// on the ground plane (X = left/right, Z = forward). Edit the layout in the Inspector; press R to restart.
    /// </summary>
    public class ArenaBootstrap : MonoBehaviour
    {
        [Header("Arena (X width, Z depth)")]
        public Vector2 arenaSize = new Vector2(30f, 16f);
        public float wallThickness = 1f;
        public float wallHeight = 1.2f;
        [Tooltip("Height of the play plane: ship, shots and targets fly at this height.")]
        public float playHeight = 0.5f;
        public Color skyColor = new Color(0.06f, 0.07f, 0.11f);
        public Color groundColor = new Color(0.16f, 0.17f, 0.2f);
        public Color wallColor = new Color(0.35f, 0.38f, 0.5f);
        public Color buildingColor = new Color(0.62f, 0.5f, 0.4f);

        [Header("City buildings: (center x, center z, width, depth) and heights")]
        public Rect[] buildings =
        {
            new Rect(-8f, 3f, 3f, 5f),
            new Rect(-2f, -4f, 6f, 2f),
            new Rect(4f, 3.5f, 2f, 6f),
            new Rect(9.5f, -2.5f, 3f, 3f),
            new Rect(-10f, -4.5f, 2f, 3f),
        };
        public float[] buildingHeights = { 6f, 3f, 8f, 4f, 5f };

        [Header("Targets (x, z): some are only reachable with a bank shot")]
        public Vector2[] targets =
        {
            new Vector2(-8f, 7f),
            new Vector2(-2f, -6.5f),
            new Vector2(6.5f, 6f),
            new Vector2(12.5f, -6f),
            new Vector2(-12.5f, -6.5f),
            new Vector2(1f, 1f),
            new Vector2(12.5f, 5.5f),
        };
        public float targetSize = 0.8f;

        [Header("Player (x, z)")]
        public Vector2 playerStart = new Vector2(-1f, 4f);

        [Header("Camera")]
        public Vector3 cameraPosition = new Vector3(0f, 20f, -16f);
        public Vector3 cameraLookAt = new Vector3(0f, 0f, -1f);
        public float cameraFov = 50f;

        void Awake()
        {
            ProtoStats.Reset();
            SetupCameraAndLight();

            float w = arenaSize.x, d = arenaSize.y, t = wallThickness;
            ProtoShapes.Make(PrimitiveType.Cube, "Ground", new Vector3(0, -0.05f, 0),
                             new Vector3(w + 2 * t, 0.1f, d + 2 * t), groundColor, keepCollider: false);

            var walls = new GameObject("Walls").transform;
            Block(walls, "Wall_North", new Rect(0, d / 2 + t / 2, w + 2 * t, t), wallHeight, wallColor);
            Block(walls, "Wall_South", new Rect(0, -d / 2 - t / 2, w + 2 * t, t), wallHeight, wallColor);
            Block(walls, "Wall_West", new Rect(-w / 2 - t / 2, 0, t, d), wallHeight, wallColor);
            Block(walls, "Wall_East", new Rect(w / 2 + t / 2, 0, t, d), wallHeight, wallColor);

            var city = new GameObject("Buildings").transform;
            for (int i = 0; i < buildings.Length; i++)
            {
                if (i == 1 || i == 0)
                    continue;

                float h = i < buildingHeights.Length
                    ? buildingHeights[i]
                    : 4f;

                Color color = buildingColor;
                SpecialObject.ObjectType type = SpecialObject.ObjectType.Speed;

                if (i == 2)
                {
                    color = Color.red;
                    type = SpecialObject.ObjectType.Speed;
                }
                else if (i == 3)
                {
                    color = Color.blue;
                    type = SpecialObject.ObjectType.Slow;
                }
                else if (i == 4)
                {
                    color = Color.green;
                    type = SpecialObject.ObjectType.ExtraBounce;
                }

                GameObject building = Block(
                    city,
                    "Building_" + i,
                    buildings[i],
                    h,
                    color
                );

                SpecialObject special =
                    building.AddComponent<SpecialObject>();

                special.objectType = type;
            }

            //dif builing types
            var diagonalBuilding = ProtoShapes.Make(
                PrimitiveType.Cube, "Building_Angled", new Vector3(-4f,2f,0f), new Vector3(0.8f, 4f, 4f), buildingColor, parent : city
            );
            diagonalBuilding.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
            diagonalBuilding.GetComponent<Renderer>().material.color = Color.black;

            var diagonalSpecial =
                diagonalBuilding.AddComponent<SpecialObject>();

            diagonalSpecial.objectType =
                SpecialObject.ObjectType.DestroyBullet;

            // Round building for curved ricochets
            var roundBuilding = ProtoShapes.Make(
                PrimitiveType.Cylinder,"Building_Round",new Vector3(4f, 2f, -3f),new Vector3(2.5f, 2f, 2.5f),buildingColor,parent: city,keepCollider: false
            );
            // Use cylinder shape for accurate collision surfaces
            var meshCollider = roundBuilding.AddComponent<MeshCollider>();
            meshCollider.sharedMesh =
                roundBuilding.GetComponent<MeshFilter>().sharedMesh;

            roundBuilding.GetComponent<Renderer>().material.color = Color.yellow;

            var roundSpecial =
                roundBuilding.AddComponent<SpecialObject>();

            roundSpecial.objectType =
                SpecialObject.ObjectType.Speed;

            var targetRoot = new GameObject("Targets").transform;
            foreach (var p in targets)
            {
                var go = ProtoShapes.Make(PrimitiveType.Sphere, "Target", new Vector3(p.x, playHeight, p.y),
                                          Vector3.one * targetSize, new Color(1f, 0.3f, 0.6f), parent: targetRoot);
                go.AddComponent<Target>();
            }

            // The player: a Rampage-style gorilla. One box collider for walls and shots; the model is visual only.
            var player = new GameObject("Player (Gorilla)");
            player.transform.position = new Vector3(playerStart.x, playHeight, playerStart.y);
            var box = player.AddComponent<BoxCollider>();
            box.size = new Vector3(1.4f, 2.1f, 0.9f);
            box.center = new Vector3(0f, 0.55f, 0f);
            player.AddComponent<Rigidbody>();
            player.AddComponent<GorillaModel>();
            player.AddComponent<PlayerMovement>();
            player.AddComponent<PlayerShooter>();

            if (GetComponent<HUD>() == null) gameObject.AddComponent<HUD>();
        }

        void Update()
        {
            if (ProtoInput.RestartPressed())
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        void SetupCameraAndLight()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                cam = new GameObject("Main Camera").AddComponent<Camera>();
                cam.tag = "MainCamera";
            }
            cam.orthographic = false;
            cam.fieldOfView = cameraFov;
            cam.transform.position = cameraPosition;
            cam.transform.LookAt(cameraLookAt);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = skyColor;

#if UNITY_2023_1_OR_NEWER
            bool hasLight = FindAnyObjectByType<Light>() != null;
#else
            bool hasLight = FindObjectOfType<Light>() != null;
#endif
            if (!hasLight)
            {
                var light = new GameObject("Sun").AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.1f;
                light.shadows = LightShadows.Soft;
                light.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
            }
        }

        // A box standing on the ground: r = (center x, center z, width, depth).
        static GameObject Block(Transform parent, string name, Rect r, float height, Color color)
        {
            return ProtoShapes.Make(
                PrimitiveType.Cube,
                name,
                new Vector3(r.x, height / 2f, r.y),
                new Vector3(r.width, height, r.height),
                color,
                parent: parent
            );
        }
    }
}
