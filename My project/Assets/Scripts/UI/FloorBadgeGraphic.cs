using UnityEngine;
using UnityEngine.UI;

namespace VRTSE.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class FloorBadgeGraphic : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            const int segments = 48;
            var rect = rectTransform.rect;
            float radius = Mathf.Min(rect.width, rect.height) * 0.5f;
            mesh.AddVert(rect.center, color, Vector2.zero);
            for (int i = 0; i < segments; i++)
            {
                float angle = 2f * Mathf.PI * i / segments;
                var edge = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
                mesh.AddVert(rect.center + edge * radius, color, Vector2.zero);
                mesh.AddTriangle(0, i + 1, 1 + (i + 1) % segments);
            }
        }
    }
}
