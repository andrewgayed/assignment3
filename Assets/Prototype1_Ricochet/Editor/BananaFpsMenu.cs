#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ricochet.EditorTools
{
    /// <summary>
    /// Menu: Prototype > Create Banana FPS Scene. Copies the Urban Skyscrapers City scene (the pack's original is
    /// left untouched), keeps 5 blocks in a plus shape (09 in the middle; 10, 14, 08, 07 around it) and removes the
    /// other blocks and the lone far-south tower. Then adds invisible walls that stop the player (bananas fly
    /// through them), the FPS player (in open street facing block 09's buildings), targets on the streets around
    /// those buildings, colour-coded special skyscrapers near the spawn (SpecialObject), and the game object.
    /// </summary>
    public static class BananaFpsMenu
    {
        const string SourceScene = "Assets/Urban Skyscrapers/Scenes/City.unity";
        const string ScenePath = "Assets/Prototype1_Ricochet/Scenes/Banana_FPS.unity";
        const string BananaPath = "Assets/FastMesh/Prefabs/Vegetable/Fruit-Banana.prefab";
        const string TargetMaterialPath = "Assets/Prototype1_Ricochet/Materials/Target.mat";
        const string CenterBlock = "block 09";
        static readonly string[] KeepBlocks = { "block 07", "block 08", CenterBlock, "block 10", "block 14" };
        const string LoneTower = "building 19.1.1";

        const float StreetMargin = 12f;   // how far past a block's buildings the play area reaches
        const float WallCell = 4f;        // resolution of the wall outline
        const float WallHeight = 30f;
        const int IgnoreRaycastLayer = 2; // shots' sphere casts skip this layer; the player still collides
        // Spawn: a street spot SpawnBackoffMin..Max from the middle block's buildings, with a clear view of them,
        // that has buildings within EnclosureRange in as many directions as possible (no big empty space around).
        const float SpawnBackoffMin = 10f, SpawnBackoffMax = 40f, EnclosureRange = 60f;
        // Targets: within TargetMaxDist of a point TargetAreaAhead in front of the spawn (towards the buildings).
        // At least TargetsNearSpawn within NearSpawnDist of the spawn, and TargetsNearBuildings with a building
        // wall within NearBuildingDist.
        const int TargetCount = 24, TargetsNearSpawn = 6, TargetsNearBuildings = 8;
        const float TargetAreaAhead = 20f, NearSpawnDist = 20f, NearBuildingDist = 6f;
        const float TargetMinDist = 6f, TargetMaxDist = 45f, TargetSpacing = 7f;
        const float TargetSize = 2.5f;
        // Most targets at the original height above the street (floor level), a quarter raised slightly.
        const float TargetHeight = 1.5f, TargetRaisedBy = 1.5f;
        // Special skyscrapers (same colours and effects as the top-down arena's HUD legend): the buildings nearest
        // the spawn get these, in this order. Tinted copies of their materials go in TintedMaterialsFolder.
        static readonly (Color color, SpecialObject.ObjectType type)[] SpecialBuildings =
        {
            (Color.red, SpecialObject.ObjectType.Speed),
            (Color.blue, SpecialObject.ObjectType.Slow),
            (Color.green, SpecialObject.ObjectType.ExtraBounce),
            (Color.black, SpecialObject.ObjectType.DestroyBullet),
            (Color.yellow, SpecialObject.ObjectType.Speed),
            (Color.red, SpecialObject.ObjectType.Speed),
            (Color.blue, SpecialObject.ObjectType.Slow),
            (Color.green, SpecialObject.ObjectType.ExtraBounce),
        };
        const string TintedMaterialsFolder = "Assets/Prototype1_Ricochet/Materials/Tinted";

        [MenuItem("Prototype/Create Banana FPS Scene")]
        public static void Create()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScene) == null)
            {
                EditorUtility.DisplayDialog("Banana FPS", "Can't find " + SourceScene + ". Import Urban Skyscrapers first.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                if (!EditorUtility.DisplayDialog("Banana FPS", ScenePath + " already exists. Replace it? " +
                        "Anything you changed in it by hand is lost.", "Replace", "Cancel")) return;
                AssetDatabase.DeleteAsset(ScenePath);
            }
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ScenePath));
            AssetDatabase.Refresh();
            if (!AssetDatabase.CopyAsset(SourceScene, ScenePath)) { Debug.LogError("Could not copy " + SourceScene); return; }
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            // 1. Trim the city to the 5 blocks.
            var blockRects = new Dictionary<string, Rect>();
            var keptBlocks = new List<GameObject>();
            GameObject centerBlock = null;
            foreach (var root in scene.GetRootGameObjects())
            {
                string n = root.name;
                if (n.StartsWith("block "))
                {
                    if (!KeepBlocks.Contains(n)) Object.DestroyImmediate(root);
                    else { blockRects[n] = FootprintXZ(root); keptBlocks.Add(root); }
                    if (n == CenterBlock) centerBlock = root;
                }
                else if (n.StartsWith(LoneTower)) Object.DestroyImmediate(root);
                else if (root.GetComponent<Camera>() != null) root.SetActive(false); // the pack's overview camera
            }
            if (!blockRects.ContainsKey(CenterBlock)) { Debug.LogError("City scene has no '" + CenterBlock + "'."); return; }
            Physics.SyncTransforms();

            // 2. Play area = the 5 blocks plus the streets joining the middle block to its neighbours.
            var center = blockRects[CenterBlock];
            var areas = blockRects.Values.ToList();
            foreach (var r in blockRects.Values) if (r != center) { var c = Connector(center, r); if (c.HasValue) areas.Add(c.Value); }
            float groundY = FindStreetHeight(areas);

            BuildWalls(areas, groundY);

            // 3. Player backed off into open street, facing the middle block's buildings.
            Vector3 spawn = FindSpawn(centerBlock, areas, groundY, out Vector3 mainBuildings);
            Vector3 eye = spawn + Vector3.up * 1.6f;

            // 4. Targets in front of the player around those buildings: some near the spawn, some against walls,
            //    the rest split between plain view and bank-shot-only.
            Vector3 ahead = mainBuildings - spawn; ahead.y = 0f;
            Vector3 targetArea = spawn + ahead.normalized * TargetAreaAhead;
            var targets = PickTargets(areas, groundY, targetArea, spawn, eye);

            // 5. Colour-coded special skyscrapers: the ones nearest the spawn.
            var specials = MarkSpecialBuildings(keptBlocks, eye);

            var targetMat = TargetMaterial();
            var targetRoot = new GameObject("Targets").transform;
            foreach (var p in targets)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.name = "Target";
                go.transform.SetParent(targetRoot);
                go.transform.position = p;
                go.transform.localScale = Vector3.one * TargetSize;
                go.GetComponent<Renderer>().sharedMaterial = targetMat;
                go.AddComponent<Target>();
            }

            var player = MakePlayer(spawn, mainBuildings);
            new GameObject("Game").AddComponent<FpsGame>();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!list.Exists(s => s.path == ScenePath))
            {
                list.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = list.ToArray();
            }
            Selection.activeGameObject = player;
            Debug.Log($"Banana FPS scene created at {ScenePath}: {blockRects.Count} blocks, {targets.Count} targets, " +
                      $"{specials} special buildings, street height {groundY:0.0}. Press Play.");
        }

        // A block's buildings seen from above (x, z), grown by StreetMargin.
        static Rect FootprintXZ(GameObject block)
        {
            var rs = block.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Rect(block.transform.position.x, block.transform.position.z, 0, 0);
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return Rect.MinMaxRect(b.min.x - StreetMargin, b.min.z - StreetMargin, b.max.x + StreetMargin, b.max.z + StreetMargin);
        }

        // The street strip between the middle block and a neighbour, if there is a gap between them.
        static Rect? Connector(Rect a, Rect b)
        {
            float xLo = Mathf.Max(a.xMin, b.xMin), xHi = Mathf.Min(a.xMax, b.xMax);
            float zLo = Mathf.Max(a.yMin, b.yMin), zHi = Mathf.Min(a.yMax, b.yMax);
            if (xHi > xLo && zHi < zLo)   // neighbour north/south
                return Rect.MinMaxRect(xLo, Mathf.Min(a.yMax, b.yMax), xHi, Mathf.Max(a.yMin, b.yMin));
            if (zHi > zLo && xHi < xLo)   // neighbour east/west
                return Rect.MinMaxRect(Mathf.Min(a.xMax, b.xMax), zLo, Mathf.Max(a.xMin, b.xMin), zHi);
            return null;
        }

        static bool Inside(List<Rect> areas, float x, float z)
        {
            foreach (var r in areas) if (r.Contains(new Vector2(x, z))) return true;
            return false;
        }

        // Streets are the most common height you hit looking straight down (roofs vary, streets don't).
        static float FindStreetHeight(List<Rect> areas)
        {
            var counts = new Dictionary<int, int>();
            foreach (var r in areas)
                for (float x = r.xMin; x < r.xMax; x += 8f)
                    for (float z = r.yMin; z < r.yMax; z += 8f)
                        if (Physics.Raycast(new Vector3(x, 2000f, z), Vector3.down, out var hit, 4000f))
                        {
                            int key = Mathf.RoundToInt(hit.point.y * 2f);
                            counts[key] = counts.TryGetValue(key, out int c) ? c + 1 : 1;
                        }
            return counts.Count == 0 ? 0f : counts.OrderByDescending(kv => kv.Value).First().Key / 2f;
        }

        // A spot on the street (not a roof) with room for the player. Returns the point on the ground.
        static bool StreetPoint(float x, float z, float groundY, out Vector3 point)
        {
            point = default;
            if (!Physics.Raycast(new Vector3(x, 2000f, z), Vector3.down, out var hit, 4000f)) return false;
            if (Mathf.Abs(hit.point.y - groundY) > 0.75f) return false;
            point = hit.point;
            return !Physics.CheckCapsule(point + Vector3.up * 0.6f, point + Vector3.up * 1.8f, 0.5f,
                                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }

        // Spawn: scans street spots SpawnBackoffMin..Max from the block's buildings that have a clear view of them
        // and room to move, and keeps the one with buildings close by in the most directions (ties: nearer the
        // buildings). mainBuildings = the buildings' centre at street height (what the player faces).
        static Vector3 FindSpawn(GameObject block, List<Rect> areas, float groundY, out Vector3 mainBuildings)
        {
            var rs = block.GetComponentsInChildren<Renderer>();
            var b = rs.Length > 0 ? rs[0].bounds : new Bounds(block.transform.position, Vector3.zero);
            foreach (var r in rs) b.Encapsulate(r.bounds);
            mainBuildings = new Vector3(b.center.x, groundY, b.center.z);
            Vector3 aim = mainBuildings + Vector3.up * 10f;

            Vector3 best = default;
            int bestEnclosed = -1;
            float bestDist = float.MaxValue;
            for (float x = b.min.x - SpawnBackoffMax; x <= b.max.x + SpawnBackoffMax; x += 4f)
                for (float z = b.min.z - SpawnBackoffMax; z <= b.max.z + SpawnBackoffMax; z += 4f)
                {
                    // Distance from the buildings' footprint (0 inside it).
                    float dx = Mathf.Max(0f, Mathf.Abs(x - b.center.x) - b.extents.x);
                    float dz = Mathf.Max(0f, Mathf.Abs(z - b.center.z) - b.extents.z);
                    float dist = Mathf.Sqrt(dx * dx + dz * dz);
                    if (dist < SpawnBackoffMin || dist > SpawnBackoffMax) continue;
                    if (!Inside(areas, x, z) || !StreetPoint(x, z, groundY, out var p)) continue;
                    Vector3 eye = p + Vector3.up * 1.6f;
                    if (!Physics.Raycast(eye, aim - eye, out var hit, 1000f) || !hit.transform.IsChildOf(block.transform)) continue;
                    if (OpenSpace(p, groundY) < 10) continue; // room to move around
                    int enclosed = Enclosure(eye);
                    if (enclosed > bestEnclosed || (enclosed == bestEnclosed && dist < bestDist))
                    { bestEnclosed = enclosed; bestDist = dist; best = p; }
                }
            if (bestEnclosed >= 0) return best;

            Debug.LogWarning("No open spot with a view of the middle block's buildings; using the nearest free street spot.");
            for (float radius = 0f; radius < 200f; radius += 3f)
                for (int i = 0, steps = Mathf.Max(1, Mathf.RoundToInt(radius / 3f) * 6); i < steps; i++)
                {
                    float ang = i * Mathf.PI * 2f / steps;
                    if (StreetPoint(mainBuildings.x + Mathf.Cos(ang) * radius, mainBuildings.z + Mathf.Sin(ang) * radius, groundY, out var p)) return p;
                }
            return mainBuildings;
        }

        // In how many of 12 directions a building is within EnclosureRange of eye: higher = less empty space around.
        static int Enclosure(Vector3 eye)
        {
            int n = 0;
            for (int i = 0; i < 12; i++)
                if (Physics.Raycast(eye, Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward, EnclosureRange)) n++;
            return n;
        }

        // A building wall within NearBuildingDist of p, looking level in 8 directions.
        static bool NearBuilding(Vector3 p)
        {
            for (int i = 0; i < 8; i++)
                if (Physics.Raycast(p, Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward, NearBuildingDist)) return true;
            return false;
        }

        // How many street spots on two rings (8 m and 16 m) around p are free: higher = more open space.
        static int OpenSpace(Vector3 p, float groundY)
        {
            int n = 0;
            foreach (float radius in new[] { 8f, 16f })
                for (int i = 0; i < 8; i++)
                {
                    float ang = i * Mathf.PI / 4f;
                    if (StreetPoint(p.x + Mathf.Cos(ang) * radius, p.z + Mathf.Sin(ang) * radius, groundY, out _)) n++;
                }
            return n;
        }

        // Outline of the play area, traced on a grid and merged into long invisible box walls.
        static void BuildWalls(List<Rect> areas, float groundY)
        {
            float xMin = areas.Min(r => r.xMin) - WallCell, zMin = areas.Min(r => r.yMin) - WallCell;
            int nx = Mathf.CeilToInt((areas.Max(r => r.xMax) + WallCell - xMin) / WallCell);
            int nz = Mathf.CeilToInt((areas.Max(r => r.yMax) + WallCell - zMin) / WallCell);
            var inside = new bool[nx, nz];
            for (int i = 0; i < nx; i++)
                for (int j = 0; j < nz; j++)
                    inside[i, j] = Inside(areas, xMin + (i + 0.5f) * WallCell, zMin + (j + 0.5f) * WallCell);
            bool In(int i, int j) => i >= 0 && j >= 0 && i < nx && j < nz && inside[i, j];

            var root = new GameObject("Play Area Walls (player only)").transform;
            float y = groundY + WallHeight / 2f;
            // Edges along X (between rows j and j+1), merged into runs.
            for (int j = -1; j < nz; j++)
                for (int i = 0; i < nx; )
                {
                    if (In(i, j) == In(i, j + 1)) { i++; continue; }
                    int start = i; bool side = In(i, j);
                    while (i < nx && In(i, j) != In(i, j + 1) && In(i, j) == side) i++;
                    float z = zMin + (j + 1) * WallCell;
                    Wall(root, new Vector3(xMin + (start + i) * WallCell / 2f, y, z), new Vector3((i - start) * WallCell + 1f, WallHeight, 1f));
                }
            // Edges along Z (between columns i and i+1).
            for (int i = -1; i < nx; i++)
                for (int j = 0; j < nz; )
                {
                    if (In(i, j) == In(i + 1, j)) { j++; continue; }
                    int start = j; bool side = In(i, j);
                    while (j < nz && In(i, j) != In(i + 1, j) && In(i, j) == side) j++;
                    float x = xMin + (i + 1) * WallCell;
                    Wall(root, new Vector3(x, y, zMin + (start + j) * WallCell / 2f), new Vector3(1f, WallHeight, (j - start) * WallCell + 1f));
                }
        }

        static void Wall(Transform parent, Vector3 center, Vector3 size)
        {
            var go = new GameObject("Wall") { layer = IgnoreRaycastLayer };
            go.transform.SetParent(parent);
            go.transform.position = center;
            go.AddComponent<BoxCollider>().size = size;
        }

        // Targets on the streets within TargetMaxDist of `around` (and not right on top of the spawn): some near the
        // spawn, some against building walls, then the rest split between plain view and bank-shot-only.
        static List<Vector3> PickTargets(List<Rect> areas, float groundY, Vector3 around, Vector3 spawn, Vector3 eye)
        {
            var seen = new List<Vector3>();
            var hidden = new List<Vector3>();
            var nearSpawn = new List<Vector3>();
            var nearBuildings = new List<Vector3>();
            for (float x = around.x - TargetMaxDist; x <= around.x + TargetMaxDist; x += 3f)
                for (float z = around.z - TargetMaxDist; z <= around.z + TargetMaxDist; z += 3f)
                {
                    if (new Vector2(x - around.x, z - around.z).magnitude > TargetMaxDist || !Inside(areas, x, z)) continue;
                    float fromSpawn = new Vector2(x - spawn.x, z - spawn.z).magnitude;
                    if (fromSpawn < TargetMinDist) continue;
                    if (!StreetPoint(x, z, groundY, out var p)) continue;
                    p += Vector3.up * TargetHeight;
                    (Physics.Linecast(eye, p) ? hidden : seen).Add(p);
                    if (fromSpawn <= NearSpawnDist) nearSpawn.Add(p);
                    if (NearBuilding(p)) nearBuildings.Add(p);
                }
            var rng = new System.Random(146); // fixed seed: same layout every time the scene is rebuilt
            var picked = new List<Vector3>();
            void Take(List<Vector3> pool, int count)
            {
                foreach (var p in pool.OrderBy(_ => rng.Next()))
                {
                    if (count <= 0) break;
                    if (picked.Any(q => (q - p).sqrMagnitude < TargetSpacing * TargetSpacing)) continue;
                    picked.Add(p); count--;
                }
            }
            Take(nearSpawn, TargetsNearSpawn);
            Take(nearBuildings, TargetsNearBuildings);
            Take(hidden, (TargetCount - picked.Count) / 2);
            Take(seen, TargetCount - picked.Count);
            Take(hidden, TargetCount - picked.Count); // top up if there weren't enough of one kind
            Take(seen, TargetCount - picked.Count);
            if (picked.Count < TargetCount) Debug.LogWarning($"Only found room for {picked.Count} targets.");

            // Most (3 in 4) at the original floor-level height, the rest raised slightly, in shuffled order.
            var lifts = Enumerable.Range(0, picked.Count).Select(i => i % 4 == 3 ? TargetRaisedBy : 0f)
                .OrderBy(_ => rng.Next()).ToList();
            for (int i = 0; i < picked.Count; i++) picked[i] += Vector3.up * lifts[i];
            return picked;
        }

        // Gives the buildings whose walls are nearest the spawn (any direction) a SpecialObject and tints them to
        // match, in the order of SpecialBuildings. Returns how many were marked.
        static int MarkSpecialBuildings(List<GameObject> blocks, Vector3 eye)
        {
            var buildings = new List<(GameObject building, float dist)>();
            foreach (var block in blocks)
                foreach (Transform t in block.transform)
                {
                    var rs = t.GetComponentsInChildren<Renderer>();
                    if (rs.Length == 0) continue;
                    var b = rs[0].bounds;
                    foreach (var r in rs) b.Encapsulate(r.bounds);
                    Vector3 wall = b.ClosestPoint(eye); // nearest point of the building's box, not its pivot
                    buildings.Add((t.gameObject, new Vector2(wall.x - eye.x, wall.z - eye.z).magnitude));
                }

            int i = 0;
            foreach (var (building, _) in buildings.OrderBy(v => v.dist).Take(SpecialBuildings.Length))
            {
                var (color, type) = SpecialBuildings[i++];
                building.AddComponent<SpecialObject>().objectType = type;
                foreach (var r in building.GetComponentsInChildren<Renderer>())
                    r.sharedMaterials = r.sharedMaterials.Select(m => m == null ? null : TintedCopy(m, color)).ToArray();
            }
            if (i < SpecialBuildings.Length) Debug.LogWarning($"Only {i} buildings found to mark as special.");
            return i;
        }

        // A copy of mat tinted with color (the texture is kept, multiplied by the colour), saved once and reused,
        // so other buildings sharing mat stay untouched.
        static Material TintedCopy(Material mat, Color color)
        {
            string path = $"{TintedMaterialsFolder}/{mat.name}_{ColorUtility.ToHtmlStringRGB(color)}.mat";
            var tinted = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (tinted != null) return tinted;
            if (!AssetDatabase.IsValidFolder(TintedMaterialsFolder))
            {
                System.IO.Directory.CreateDirectory(TintedMaterialsFolder);
                AssetDatabase.Refresh();
            }
            tinted = new Material(mat);
            if (tinted.HasProperty("_BaseColor")) tinted.SetColor("_BaseColor", color);
            if (tinted.HasProperty("_Color")) tinted.SetColor("_Color", color);
            AssetDatabase.CreateAsset(tinted, path);
            return tinted;
        }

        static Material TargetMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(TargetMaterialPath);
            if (mat != null) return mat;
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            var pink = new Color(1f, 0.3f, 0.6f); // same as the top-down targets
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", pink);
            mat.color = pink;
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(TargetMaterialPath));
            AssetDatabase.CreateAsset(mat, TargetMaterialPath);
            return mat;
        }

        static GameObject MakePlayer(Vector3 feet, Vector3 lookAt)
        {
            var player = new GameObject("Player");
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.4f;
            player.transform.position = feet + Vector3.up * (cc.height / 2f + 0.05f);
            Vector3 flat = lookAt - feet; flat.y = 0f;
            if (flat.sqrMagnitude > 0.01f) player.transform.rotation = Quaternion.LookRotation(flat);

            var cam = new GameObject("FPS Camera");
            cam.tag = "MainCamera";
            cam.transform.SetParent(player.transform, false);
            var camera = cam.AddComponent<Camera>();
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 3000f; // the city is big
            cam.AddComponent<AudioListener>();

            player.AddComponent<FpsPlayer>();
            var shooter = player.AddComponent<BananaShooter>();
            shooter.bananaPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BananaPath);
            if (shooter.bananaPrefab == null) Debug.LogWarning("Banana prefab not found at " + BananaPath + "; shots will be yellow spheres.");
            return player;
        }
    }
}
#endif
