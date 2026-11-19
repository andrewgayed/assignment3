#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEditor.Rendering.Universal;
using UnityEngine;

namespace Ricochet.EditorTools
{
    /// <summary>Menu: Prototype > Convert Pack Materials to URP. The FastMesh and Urban Skyscrapers packs ship
    /// Built-in "Standard" materials, which render pink in URP. This runs URP's own Standard -> Lit upgrader
    /// on those two folders only.</summary>
    public static class PackMaterialsMenu
    {
        static readonly string[] Folders = { "Assets/FastMesh", "Assets/Urban Skyscrapers" };

        [MenuItem("Prototype/Convert Pack Materials to URP")]
        public static void Convert()
        {
            var todo = new List<Material>();
            foreach (var guid in AssetDatabase.FindAssets("t:Material", Folders))
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                if (mat != null && mat.shader != null && mat.shader.name.StartsWith("Standard")) todo.Add(mat);
            }
            if (todo.Count == 0) { Debug.Log("No Built-in Standard materials left in the packs."); return; }
            if (!EditorUtility.DisplayDialog("Convert pack materials",
                    $"Convert {todo.Count} Standard materials in FastMesh and Urban Skyscrapers to URP Lit? " +
                    "This rewrites those material files.", "Convert", "Cancel")) return;

            var standard = new StandardUpgrader("Standard");
            var specular = new StandardUpgrader("Standard (Specular setup)");
            foreach (var mat in todo)
            {
                Undo.RecordObject(mat, "Convert pack materials to URP");
                var upgrader = mat.shader.name.Contains("Specular") ? specular : standard;
                MaterialUpgrader.Upgrade(mat, upgrader, MaterialUpgrader.UpgradeFlags.None);
                EditorUtility.SetDirty(mat);
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"Converted {todo.Count} pack materials to URP Lit.");
        }
    }
}
#endif
