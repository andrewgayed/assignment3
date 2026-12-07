using UnityEngine;

namespace Tunnels
{
    /// <summary>Placeholder 3D shapes (Unity primitives) with a flat color.</summary>
    public static class TunnelShapes
    {
        static Material lineMaterial;

        public static GameObject Make(PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color,
                                      bool keepCollider = true, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent);
            go.transform.position = position;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();

            var baseMaterial = Resources.Load<Material>("RuntimeShapeMaterial");

            if (baseMaterial != null)
            {
                renderer.material = new Material(baseMaterial);
                renderer.material.SetColor("_BaseColor", color);
            }
            if (!keepCollider) Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        public static Material LineMaterial =>
            lineMaterial != null ? lineMaterial : (lineMaterial = new Material(Shader.Find("Sprites/Default")));
    }
}
