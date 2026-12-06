using UnityEngine;
using UnityEngine.UI;

namespace VRTSE.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MapPlateGraphic : MaskableGraphic
    {
        public float radius = 8;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = rectTransform.rect;
            float r = Mathf.Min(radius, Mathf.Min(rect.width, rect.height) * 0.5f);
            mesh.AddVert(rect.center, color, Vector2.zero);
            const int steps = 8;
            for (int corner = 0; corner < 4; corner++)
            {
                float x = corner == 0 || corner == 3 ? rect.xMax - r : rect.xMin + r;
                float y = corner < 2 ? rect.yMax - r : rect.yMin + r;
                for (int step = 0; step <= steps; step++)
                {
                    float angle = (corner + step / (float)steps) * Mathf.PI * 0.5f;
                    var point = new Vector2(x + r * Mathf.Cos(angle), y + r * Mathf.Sin(angle));
                    int index = mesh.currentVertCount;
                    mesh.AddVert(point, color, Vector2.zero);
                    if (index > 1) mesh.AddTriangle(0, index, index - 1);
                }
            }
            mesh.AddTriangle(0, 1, mesh.currentVertCount - 1);
        }
    }
}
