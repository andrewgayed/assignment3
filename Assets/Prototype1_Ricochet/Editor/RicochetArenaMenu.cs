#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Ricochet.EditorTools
{
    /// <summary>Menu: Prototype > Create Ricochet Arena Scene. Makes, saves and adds the scene to the build.</summary>
    public static class RicochetArenaMenu
    {
        const string ScenePath = "Assets/Prototype1_Ricochet/Scenes/Ricochet_Arena.unity";

        [MenuItem("Prototype/Create Ricochet Arena Scene")]
        public static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.transform.position = new Vector3(0f, 20f, -16f);
            cam.transform.LookAt(new Vector3(0f, 0f, -1f));

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(55f, -30f, 0f);

            new GameObject("Arena").AddComponent<ArenaBootstrap>();

            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ScenePath)); // SaveScene needs the folder
            EditorSceneManager.SaveScene(scene, ScenePath);
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!list.Exists(s => s.path == ScenePath))
            {
                list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = list.ToArray();
            }
            Debug.Log("Ricochet arena scene created at " + ScenePath + ". Press Play.");
        }
    }
}
#endif
