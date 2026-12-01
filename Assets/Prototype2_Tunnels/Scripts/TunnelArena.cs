using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Tunnels
{
/// <summary>
/// Generates a combat arena with different sized colored tunnels
/// that modify projectile behavior.
/// RED = speed, BLUE = size, PURPLE = piercing,
/// YELLOW = split shot, WHITE = extra ricochets,
/// PINK = redirection, GREEN = temporary player boost.
/// Tunnel dimensions, counts, and arena size are configurable.
/// The layout uses a fixed seed to generate consistent positions.
/// Enemies spawn around the player and chase them.
/// Press R to restart.
/// </summary>
    public class TunnelArena : MonoBehaviour
    {
        [Header("Arena")]
        public Vector2 arenaSize = new Vector2(100f, 100f);
        public int layoutSeed = 170;
        public float wallThickness = 1f;
        public float wallHeight = 2.5f;
        public float playHeight = 0.5f;
        public Color skyColor = new Color(0.06f, 0.07f, 0.11f);
        public Color groundColorA = new Color(0.16f, 0.17f, 0.2f);
        public Color groundColorB = new Color(0.19f, 0.2f, 0.24f);
        public float floorTileSize = 4f;
        public Color wallColor = new Color(0.35f, 0.38f, 0.5f);

        [Header("Floor tiles")]
        public int redTiles = 3;
        public int purpleTiles = 3;
        public int blueTiles = 3;
        public int greenTiles = 3;
        public int yellowTiles = 3;
        public int whiteTiles = 3;
        public int pinkTiles = 3;
        
        [Header("Tunnel dimensions")]
        public Vector2 redTileSize = new Vector2(16f, 4f);
        public Vector2 blueTileSize = new Vector2(10f, 10f);
        public Vector2 purpleTileSize = new Vector2(14f, 4f);
        public Vector2 yellowTileSize = new Vector2(6f, 8f);
        public Vector2 whiteTileSize = new Vector2(6f, 10f);
        public Vector2 pinkTileSize = new Vector2(5f, 5f);
        
        public float greenTileSize = 5f;
        [Tooltip("Minimum gap between tiles.")]
        public float tileGap = 4f;

        [Header("Custom Layout")]
        public bool useCustomLayout = true;

        [System.Serializable]
        public class TunnelPlacement
        {
            public TunnelZone.Kind kind;
            public Vector2 position;
            public Vector2 size;
            public float redirectAngle = 90f;
        }
        public TunnelPlacement[] customTunnels =
        {
            // Northwest: speed and spread
            new TunnelPlacement {
                kind = TunnelZone.Kind.Red,
                position = new Vector2(-28f, 28f),
                size = new Vector2(16f, 5f)
            },
            new TunnelPlacement {
                kind = TunnelZone.Kind.Yellow,
                position = new Vector2(-13f, 28f),
                size = new Vector2(6f, 8f)
            },
            new TunnelPlacement {
                kind = TunnelZone.Kind.Blue,
                position = new Vector2(-28f, 13f),
                size = new Vector2(10f, 10f)
            },

            // Northeast: ricochet
            new TunnelPlacement {
                kind = TunnelZone.Kind.White,
                position = new Vector2(25f, 16f),
                size = new Vector2(6f, 12f)
            },
            new TunnelPlacement {
                kind = TunnelZone.Kind.Red,
                position = new Vector2(25f, 30f),
                size = new Vector2(6f, 10f)
            },

            // Southwest: crowd control
            new TunnelPlacement {
                kind = TunnelZone.Kind.Purple,
                position = new Vector2(-15f, -25f),
                size = new Vector2(14f, 5f)
            },
            new TunnelPlacement {
                kind = TunnelZone.Kind.Yellow,
                position = new Vector2(-30f, -25f),
                size = new Vector2(6f, 8f)
            },
            new TunnelPlacement {
                kind = TunnelZone.Kind.Blue,
                position = new Vector2(-15f, -38f),
                size = new Vector2(10f, 8f)
            },

            // Southeast: redirected attacks
            new TunnelPlacement {
                kind = TunnelZone.Kind.Red,
                position = new Vector2(15f, -22f),
                size = new Vector2(12f, 5f)
            },
            new TunnelPlacement {
                kind = TunnelZone.Kind.Pink,
                position = new Vector2(30f, -22f),
                size = new Vector2(5f, 5f),
                redirectAngle = -90f
            },
            new TunnelPlacement {
                kind = TunnelZone.Kind.Blue,
                position = new Vector2(28f, -9f),
                size = new Vector2(10f, 8f)
            },
            new TunnelPlacement {
                kind = TunnelZone.Kind.Pink,
                position = new Vector2(30f, -38f),
                size = new Vector2(5f, 5f),
                redirectAngle = 90f
            }
        };
        
        [Header("Interior Walls")]
        public bool useInteriorWalls = true;
        public float interiorWallHeight = 2.5f;
        public float interiorWallThickness = 1.5f;

        [Header("Enemies")]
        public float spawnInterval = 2f;
        public int maxEnemies = 10;
        public float minSpawnDistanceFromPlayer = 10f;
        public float maxSpawnDistanceFromPlayer = 25f;
        public float enemySize = 0.9f;

        [Header("Follow camera (offset from the player)")]
        public Vector3 cameraOffset = new Vector3(0f, 16f, -12f);
        public float cameraFov = 55f;
        public float cameraSmoothTime = 0.25f;

        Transform player, enemyRoot;
        float spawnTimer;
        System.Random rng;
        readonly List<Bounds> occupied = new List<Bounds>();

        void Awake()
        {
            TunnelStats.Reset();
            rng = new System.Random(layoutSeed);

            SetupCamera();
            BuildGroundAndWalls();
            MakePlayer(Vector3.zero);
            occupied.Add(new Bounds(Vector3.zero, new Vector3(6f, 1f, 6f))); // keep the start spot clear

            var tiles = new GameObject("Tiles").transform;
            if (useCustomLayout)
            {
                BuildCustomLayout(tiles);

                if (useInteriorWalls)
                    BuildInteriorWalls();
            }
            else
            {

            // Alternate between tunnel types to spread them out.
            int maxTiles = Mathf.Max(
                redTiles,
                blueTiles,
                purpleTiles,
                yellowTiles,
                whiteTiles,
                pinkTiles);

            for (int i = 0; i < maxTiles; i++)
            {
                if (i < redTiles)
                    PlaceTile(tiles, redTileSize,
                        p => MakeEffectTile(
                            tiles, p, TunnelZone.Kind.Red, redTileSize));

                if (i < blueTiles)
                    PlaceTile(tiles, blueTileSize,
                        p => MakeEffectTile(
                            tiles, p, TunnelZone.Kind.Blue, blueTileSize));

                if (i < purpleTiles)
                    PlaceTile(tiles, purpleTileSize,
                        p => MakeEffectTile(
                            tiles, p, TunnelZone.Kind.Purple, purpleTileSize));

                if (i < yellowTiles)
                    PlaceTile(tiles, yellowTileSize,
                        p => MakeEffectTile(
                            tiles, p, TunnelZone.Kind.Yellow, yellowTileSize));

                if (i < whiteTiles)
                    PlaceTile(tiles, whiteTileSize,
                        p => MakeEffectTile(
                            tiles, p, TunnelZone.Kind.White, whiteTileSize));

                if (i < pinkTiles)
                    PlaceTile(tiles, pinkTileSize,
                        p => MakeEffectTile(
                            tiles, p, TunnelZone.Kind.Pink,pinkTileSize));
            }
            for (int i = 0; i < greenTiles; i++)
                PlaceTile(tiles, new Vector2(greenTileSize, greenTileSize), p =>
                {
                    var go = new GameObject("GreenTile");
                    go.transform.SetParent(tiles);
                    go.transform.position = p;
                    var pad = go.AddComponent<TunnelPowerStation>();
                    pad.tileSize = greenTileSize;
                    pad.Init(player);
                });
            }
            enemyRoot = new GameObject("Enemies").transform;
            spawnTimer = spawnInterval;
            if (GetComponent<TunnelHUD>() == null) gameObject.AddComponent<TunnelHUD>();
        }

        void Update()
        {
            if (TunnelInput.RestartPressed()) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            if (player == null) return;
            spawnTimer -= Time.deltaTime;
            if (spawnTimer > 0f) return;
            spawnTimer = spawnInterval;
            if (enemyRoot.childCount < maxEnemies) TrySpawnEnemy();
        }

        // ---------- tiles ----------
        void BuildCustomLayout(Transform parent)
        {
            foreach (var tunnel in customTunnels)
            {
                Vector3 position = new Vector3(
                    tunnel.position.x,
                    0f,
                    tunnel.position.y);

                MakeEffectTile(
                    parent,
                    position,
                    tunnel.kind,
                    tunnel.size,
                    tunnel.redirectAngle);
            }

            // Green boost stations
            MakeGreenTile(parent, new Vector3(-38f, 0f, -38f));
            MakeGreenTile(parent, new Vector3(38f, 0f, 38f));
            MakeGreenTile(parent, new Vector3(0f, 0f, -38f));
        }
        void MakeGreenTile(Transform parent, Vector3 position)
        {
            var go = new GameObject("GreenTile");

            go.transform.SetParent(parent);
            go.transform.position = position;

            var pad = go.AddComponent<TunnelPowerStation>();

            pad.tileSize = greenTileSize;
            pad.Init(player);
        }

        void MakeEffectTile(Transform parent, Vector3 center, TunnelZone.Kind kind,Vector2 size, float redirectAngle = 90f)
        {
            Color c = TunnelZone.GetColor(kind);
            var tile = TunnelShapes.Make(PrimitiveType.Cube, kind + "Tile", center + Vector3.up * 0.02f, new Vector3(size.x, 0.04f, size.y), c * 0.85f, keepCollider: false, parent: parent);
            // Trigger at shot height covering the tile: shots crossing it get the effect.
            var zone = new GameObject(kind + "Zone");
            zone.transform.SetParent(parent);
            zone.transform.position = new Vector3(center.x, playHeight, center.z);
            var trig = zone.AddComponent<BoxCollider>();
            trig.isTrigger = true;
            trig.size = new Vector3(size.x, 1.5f, size.y);
            //zone.AddComponent<TunnelZone>().kind = kind;
            var effect = zone.AddComponent<TunnelZone>();
            effect.kind = kind;
            effect.redirectAngle = redirectAngle;
        }

        void PlaceTile(Transform parent, Vector2 size, System.Action<Vector3> make)
        {
            float hx = arenaSize.x / 2f - size.x / 2f - 2f, hz = arenaSize.y / 2f - size.y / 2f - 2f;
            if (hx <= 0f || hz <= 0f) return;
            for (int attempt = 0; attempt < 80; attempt++)
            {
                var p = new Vector3(Range(-hx, hx), 0f, Range(-hz, hz));
                var b = new Bounds(p, new Vector3(size.x, 1f, size.y));
                var padded = b;
                padded.Expand(new Vector3(tileGap * 2f, 0f, tileGap * 2f));
                bool free = true;
                foreach (var o in occupied) if (padded.Intersects(o)) { free = false; break; }
                if (!free) continue;
                occupied.Add(b);
                make(p);
                return;
            }
        }

        float Range(float a, float b) => a + (float)rng.NextDouble() * (b - a);

        // ---------- enemies, player, ground ----------

        void TrySpawnEnemy()
        {
            float hx = arenaSize.x / 2f - 2f, hz = arenaSize.y / 2f - 2f;
            for (int attempt = 0; attempt < 40; attempt++)
            {
                float a = Random.Range(0f, Mathf.PI * 2f);
                float r = Random.Range(minSpawnDistanceFromPlayer, maxSpawnDistanceFromPlayer);
                var pos = new Vector3(player.position.x + Mathf.Cos(a) * r, playHeight, player.position.z + Mathf.Sin(a) * r);
                if (Mathf.Abs(pos.x) > hx || Mathf.Abs(pos.z) > hz) continue;
                if (Physics.CheckBox(pos, Vector3.one * (enemySize / 2f + 0.3f), Quaternion.identity,
                                     Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;

                var e = TunnelShapes.Make(PrimitiveType.Cube, "Enemy", pos, Vector3.one * enemySize, TunnelEnemy.EnemyColor,
                                          parent: enemyRoot);
                e.AddComponent<Rigidbody>();
                e.AddComponent<TunnelEnemy>().Init(player);
                TunnelFlash.Spawn(pos, TunnelEnemy.EnemyColor, 1.5f);
                return;
            }
        }

        void MakePlayer(Vector3 at)
        {
            var p = new GameObject("Player (Gorilla)");
            p.transform.position = new Vector3(at.x, playHeight, at.z);
            var box = p.AddComponent<BoxCollider>();
            box.size = new Vector3(1.4f, 2.1f, 1.4f);
            box.center = new Vector3(0f, 0.55f, 0f);
            p.AddComponent<Rigidbody>();
            p.AddComponent<TunnelGorilla>();
            p.AddComponent<TunnelPlayerMovement>();
            p.AddComponent<TunnelPlayerShooter>();
            p.AddComponent<TunnelPlayerBoost>();
            player = p.transform;

            var camGo = Camera.main.gameObject;
            var follow = camGo.GetComponent<TunnelCameraFollow>();
            if (follow == null) follow = camGo.AddComponent<TunnelCameraFollow>();
            follow.target = player;
            follow.offset = cameraOffset;
            follow.smoothTime = cameraSmoothTime;
            follow.SnapNow();
        }
        /// <summary>
        /// Creates an interior wall with a configurable
        /// position, length, and rotation.
        /// </summary>
        void MakeInteriorWall(
            Transform parent,
            Vector3 position,
            float length,
            float angle)
        {
            position.y = interiorWallHeight / 2f;

            var wall = TunnelShapes.Make(
                PrimitiveType.Cube,
                "InteriorWall",
                position,
                new Vector3(
                    length,
                    interiorWallHeight,
                    interiorWallThickness),
                wallColor,
                parent: parent);

            wall.transform.rotation =
                Quaternion.Euler(0f, angle, 0f);
        }
        /// <summary>
        /// Creates cover, angled reflectors, and corridors
        /// that encourage strategic projectile combinations.
        /// </summary>
        void BuildInteriorWalls()
        {
            var walls = new GameObject("InteriorWalls").transform;

            // Central cover
            MakeInteriorWall(walls,
                new Vector3(0f, 0f, 15f), 12f, 0f);

            MakeInteriorWall(walls,
                new Vector3(0f, 0f, -15f), 12f, 0f);

            MakeInteriorWall(walls,
                new Vector3(-15f, 0f, 0f), 12f, 90f);

            MakeInteriorWall(walls,
                new Vector3(15f, 0f, 0f), 12f, 90f);

            // Angled reflectors
            MakeInteriorWall(walls,
                new Vector3(-35f, 0f, 38f), 12f, 45f);

            MakeInteriorWall(walls,
                new Vector3(25f, 0f, 41f), 12f, -45f);

            MakeInteriorWall(walls,
                new Vector3(40f, 0f, 16f), 12f, 45f);

            MakeInteriorWall(walls,
                new Vector3(40f, 0f, -10f), 12f, -45f);

            // Piercing corridor
            MakeInteriorWall(walls,
                new Vector3(-28f, 0f, -18f), 16f, 0f);

            MakeInteriorWall(walls,
                new Vector3(-28f, 0f, -32f), 16f, 0f);
        }
        void BuildGroundAndWalls()
        {
            float w = arenaSize.x, d = arenaSize.y, t = wallThickness;
            var ground = TunnelShapes.Make(PrimitiveType.Cube, "Ground", new Vector3(0, -0.05f, 0),
                                           new Vector3(w + 2 * t, 0.1f, d + 2 * t), Color.white, keepCollider: false);
            var tex = new Texture2D(2, 2) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            tex.SetPixels(new[] { groundColorA, groundColorB, groundColorB, groundColorA });
            tex.Apply();
            var mat = ground.GetComponent<Renderer>().material;
            mat.mainTexture = tex;
            mat.mainTextureScale = new Vector2((w + 2 * t) / (2f * floorTileSize), (d + 2 * t) / (2f * floorTileSize));

            var walls = new GameObject("Walls").transform;
            Box(walls, "Wall_North", new Vector3(0, 0, d / 2 + t / 2), new Vector3(w + 2 * t, wallHeight, t), wallColor);
            Box(walls, "Wall_South", new Vector3(0, 0, -d / 2 - t / 2), new Vector3(w + 2 * t, wallHeight, t), wallColor);
            Box(walls, "Wall_West", new Vector3(-w / 2 - t / 2, 0, 0), new Vector3(t, wallHeight, d), wallColor);
            Box(walls, "Wall_East", new Vector3(w / 2 + t / 2, 0, 0), new Vector3(t, wallHeight, d), wallColor);
        }

        static void Box(Transform parent, string name, Vector3 center, Vector3 size, Color color)
        {
            TunnelShapes.Make(PrimitiveType.Cube, name, new Vector3(center.x, size.y / 2f, center.z), size, color,
                              parent: parent);
        }

        void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                cam = new GameObject("Main Camera").AddComponent<Camera>();
                cam.tag = "MainCamera";
            }
            cam.orthographic = false;
            cam.fieldOfView = cameraFov;
            cam.farClipPlane = 300f;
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
                light.shadows = LightShadows.Soft;
                light.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
            }
        }
    }
}
