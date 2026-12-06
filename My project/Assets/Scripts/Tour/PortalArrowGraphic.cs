using UnityEngine;
using UnityEngine.UI;

namespace VRTSE.Tour
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class PortalArrowGraphic : MonoBehaviour
    {
        private static readonly Color32 Ink = new Color32(17, 37, 52, 255);

        private Mesh shape;
        private Color tint;
        public void SetColor(Color value)
        {
            if (shape != null && tint == value) return;
            tint = value;
            if (shape == null)
            {
                shape = new Mesh { name = "Portal Arrow" };
                GetComponent<MeshFilter>().sharedMesh = shape;
                GetComponent<MeshRenderer>().sharedMaterial = Canvas.GetDefaultCanvasMaterial();
            }
            using var mesh = new VertexHelper();
            Populate(mesh);
            mesh.FillMesh(shape);
        }

        private void OnDestroy()
        {
            if (shape != null) Destroy(shape);
        }

        private void Populate(VertexHelper mesh)
        {
            mesh.Clear();
            Ring(mesh, 50f, 39f, Ink);
            Ring(mesh, 48f, 41f, tint);
            Arrow(mesh, 1.22f, Ink);
            Arrow(mesh, 1f, Color.white);
        }

        private static void Ring(VertexHelper mesh, float outer, float inner, Color32 tint)
        {
            const int segments = 64;
            int start = mesh.currentVertCount;
            for (int i = 0; i <= segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                Vector3 radial = new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0);
                mesh.AddVert(radial * outer, tint, Vector2.zero);
                mesh.AddVert(radial * inner, tint, Vector2.zero);
                if (i == 0) continue;
                int n = start + 2 * i;
                mesh.AddTriangle(n - 2, n, n - 1);
                mesh.AddTriangle(n - 1, n, n + 1);
            }
        }

        private static void Arrow(VertexHelper mesh, float scale, Color32 tint)
        {
            int start = mesh.currentVertCount;
            void Vertex(float x, float y) =>
                mesh.AddVert(new Vector3(x, y, 0) * scale, tint, Vector2.zero);
            Vertex(0, 29);
            Vertex(25, 0);
            Vertex(-25, 0);
            Vertex(-8, 0);
            Vertex(8, 0);
            Vertex(8, -25);
            Vertex(-8, -25);
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start + 3, start + 4, start + 5);
            mesh.AddTriangle(start + 3, start + 5, start + 6);
        }
    }
}
