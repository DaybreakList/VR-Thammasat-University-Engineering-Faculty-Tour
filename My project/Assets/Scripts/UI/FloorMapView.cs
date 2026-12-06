using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;
using VRTSE.Tour;
using static VRTSE.UI.FloorSelector;

namespace VRTSE.UI
{
    public sealed class FloorMapView : MonoBehaviour
    {
        private static readonly Color Ink = new Color32(25, 51, 59, 255);
        private static readonly Color Paper = new Color32(251, 249, 242, 255);
        private static readonly Color Route = new Color32(22, 112, 120, 255);
        private static readonly Color Accent = new Color32(255, 157, 87, 255);
        private TourManager tour;
        private RectTransform panel, plot, marker;
        private TextMeshProUGUI location;
        private bool drawn;
        private TextAsset pendingLayout;
        private Vector2 mapSize = new Vector2(620, 266);
        private Vector2 planPixels;

        [System.Serializable]
        private sealed class PlanLayout
        {
            public int width, height;
            public Room[] rooms;
        }

        [System.Serializable]
        private sealed class Room
        {
            public string kind, label;
            public int x, y, right, bottom;
        }

        public static void Create(Camera camera, TourManager manager, int floor)
        {
            if (manager == null) return;
            var go = new GameObject("Floor map", typeof(Canvas), typeof(GraphicRaycaster),
                typeof(TrackedDeviceGraphicRaycaster), typeof(FloorMapView));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = camera;
            var root = (RectTransform)go.transform;
            root.SetParent(camera.transform, false);
            const float depth = 1.45f;
            var center = camera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, depth));
            var corner = camera.ViewportToWorldPoint(new Vector3(1, 1, depth));
            var halfView = camera.transform.InverseTransformVector(corner - center);
            var layoutAsset = Resources.Load<TextAsset>($"FloorPlans/Layout{floor}");
            float height = layoutAsset ? 640 : 480;
            float scale = Mathf.Min(halfView.x * (layoutAsset ? 1.84f : 1.48f) / 740,
                halfView.y * (layoutAsset ? 1.84f : 1.32f) / height);
            root.position = center;
            root.localScale = Vector3.one * scale;
            root.sizeDelta = new Vector2(2 * halfView.x, 2 * halfView.y) / scale;
            var view = go.GetComponent<FloorMapView>();
            view.tour = manager;
            var toggle = CreateRect(root, "Map button", new Vector2(124, 64), Vector2.zero);
            toggle.anchorMin = toggle.anchorMax = new Vector2(0.16f, 0.82f);
            view.MakeButton(toggle, "Map", view.Toggle);
            view.panel = CreateRect(root, "Route map", new Vector2(740, height), Vector2.zero);
            Plate(view.panel, Paper, 23).raycastTarget = true;
            var badge = CreateRect(view.panel, "Floor number", new Vector2(58, 52), new Vector2(-316, height / 2 - 39));
            Plate(badge, Ink, 15);
            MakeText(badge, floor.ToString("00"), 27, Paper);
            var title = CreateRect(view.panel, "Title", new Vector2(400, 52), new Vector2(-65, height / 2 - 39));
            MakeText(title, layoutAsset ? "Floor plan" : "Route map", 32, Ink).alignment = TextAlignmentOptions.Left;
            var close = CreateRect(view.panel, "Close button", new Vector2(104, 50), new Vector2(292, height / 2 - 39));
            view.MakeButton(close, "Close", view.Toggle);
            view.plot = CreateRect(view.panel, "Routes", new Vector2(654, 298), new Vector2(0, 0));
            if (layoutAsset)
            {
                view.pendingLayout = layoutAsset;
            }
            else view.plot.gameObject.AddComponent<Image>().color = new Color32(228, 240, 236, 255);
            var footer = CreateRect(view.panel, "Current location", new Vector2(704, 64), new Vector2(0, -height / 2 + 40));
            Plate(footer, Ink, 15);
            var key = Dot(footer, "Location key", new Vector2(-317, 0), 27, Accent);
            Dot(key, "Center", Vector2.zero, 9, Ink);
            var caption = CreateRect(footer, "Location caption", new Vector2(590, 18), new Vector2(8, 15));
            var captionText = MakeText(caption, "YOU ARE HERE", 13, Accent);
            captionText.characterSpacing = 7;
            captionText.alignment = TextAlignmentOptions.Left;
            var name = CreateRect(footer, "Place name", new Vector2(590, 34), new Vector2(8, -9));
            view.location = MakeText(name, "", 25, Paper);
            view.location.alignment = TextAlignmentOptions.Left;
            view.panel.gameObject.SetActive(false);
            manager.NodeChanged += view.OnNodeChanged;
        }

        private void MakeButton(RectTransform rect, string label, UnityEngine.Events.UnityAction action)
        {
            var surface = Plate(rect, Route, 14);
            surface.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = surface;
            MakeText(rect, label, 23, Color.white);
            button.onClick.AddListener(action);
        }

        private void Toggle()
        {
            if (pendingLayout != null)
            {
                var plan = JsonUtility.FromJson<PlanLayout>(pendingLayout.text);
                planPixels = new Vector2(plan.width, plan.height);
                mapSize = planPixels * Mathf.Min(718f / plan.width, 508f / plan.height);
                plot.sizeDelta = mapSize;
                DrawPlan(plan);
                pendingLayout = null;
            }
            panel.gameObject.SetActive(!panel.gameObject.activeSelf);
            if (panel.gameObject.activeSelf) OnNodeChanged(tour.CurrentNode);
        }

        private Vector2 Position(TourNodeData node)
        {
            var p = node.MapPosition;
            // Straighten the schematic's corridor axes while keeping the stops in order.
            switch (node.NodeId)
            {
                case "F3-318": case "F3-elevator-west": case "F3-311_314": p.x = 0.201f; break;
                case "F3-hallway-next-to-lab": case "F3-elevator-east": p.x = 0.777f; break;
                case "F4-hall-northwest": case "F4-elevator-west": case "F4-hallway-southwest": p.x = 0.204f; break;
                case "F7-711": case "F7-elevator-west": case "F7-710": p.x = 0.192f; break;
            }
            return Vector2.Scale(p - Vector2.one * 0.5f, mapSize);
        }

        private void DrawPlan(PlanLayout plan)
        {
            float scale = mapSize.x / plan.width;
            foreach (var room in plan.rooms)
            {
                var center = new Vector2((room.x + room.right - plan.width) * 0.5f,
                    (plan.height - room.y - room.bottom) * 0.5f) * scale;
                var size = new Vector2(room.right - room.x, room.bottom - room.y) * scale;
                if (room.kind == "B") continue;
                var face = CreateRect(plot, string.IsNullOrEmpty(room.label) ? "Courtyard" : room.label,
                    size - Vector2.one * 2.5f, center);
                var fill = room.kind switch
                {
                    "C" => new Color32(206, 226, 208, 255),
                    "G" => new Color32(179, 213, 180, 255),
                    "W" => new Color32(212, 231, 237, 255),
                    "S" => new Color32(219, 229, 231, 255),
                    "L" => new Color32(55, 98, 104, 255),
                    _ => new Color32(232, 226, 213, 255)
                };
                Plate(face, fill, room.kind == "C" || room.kind == "G" ? 14 : 5);
                if (string.IsNullOrEmpty(room.label)) continue;
                var label = MakeText(face, room.label, 17, room.kind == "L" ? Color.white : new Color32(64, 81, 80, 255));
                label.fontStyle = FontStyles.Normal;
                label.enableAutoSizing = true;
                label.fontSizeMin = 8;
                label.fontSizeMax = room.kind == "S" ? 13 : 17;
                label.textWrappingMode = TextWrappingModes.NoWrap;
                label.margin = new Vector4(1, 0, 1, 0);
            }
        }

        // Corridor corners in the source plan, ordered from the first named panorama.
        private static readonly Dictionary<(string, string), Vector2[]> Corners = new()
        {
            [("F3-301","F3-302")] = new[] { new Vector2(735, 437) },
            [("F3-302","F3-303")] = new[] { new Vector2(735, 668) },
            [("F3-321","F3-322")] = new[] { new Vector2(601,193), new Vector2(601,230), new Vector2(716,230), new Vector2(716,188) },
            [("F3-322","F3-lab-next-to-322")] = new[] { new Vector2(757,230) },
            [("F4-north-hallway","F4-424")] = new[] { new Vector2(1086,254) },
            [("F4-407","F4-hallway-next-to-elevator-east")] = new[] { new Vector2(1091,723), new Vector2(1091,649) },
            [("F7-703","F7-elevator-hall")] = new[] { new Vector2(1073,720) },
            [("F7-709_708","F7-710")] = new[] { new Vector2(253,727) }
        };

        private void DrawPath(TourNodeData a, TourNodeData b)
        {
            bool reverse = false;
            if (!Corners.TryGetValue((a.NodeId, b.NodeId), out var turns))
                reverse = Corners.TryGetValue((b.NodeId, a.NodeId), out turns);
            var points = new List<Vector2> { Position(a) };
            if (turns != null && planPixels.y > 0)
                for (int i = 0; i < turns.Length; i++)
                {
                    var p = turns[reverse ? turns.Length - 1 - i : i];
                    var to = Vector2.Scale(new Vector2(p.x / planPixels.x - 0.5f, 0.5f - p.y / planPixels.y), mapSize);
                    points.Add(to);
                }
            points.Add(Position(b));
            var from = points[0];
            for (int i = 1; i < points.Count - 1; i++)
            {
                var corner = points[i];
                var incoming = points[i - 1] - corner;
                var outgoing = points[i + 1] - corner;
                float radius = Mathf.Min(6, Mathf.Min(incoming.magnitude, outgoing.magnitude) * 0.4f);
                var entry = corner + incoming.normalized * radius;
                var exit = corner + outgoing.normalized * radius;
                Segment(from, entry);
                from = entry;
                for (int step = 1; step <= 4; step++)
                {
                    float t = step / 4f;
                    var next = Vector2.Lerp(Vector2.Lerp(entry, corner, t), Vector2.Lerp(corner, exit, t), t);
                    Segment(from, next);
                    from = next;
                }
            }
            Segment(from, points[points.Count - 1]);
        }

        private void Segment(Vector2 from, Vector2 to)
        {
            var delta = to - from;
            var line = CreateRect(plot, "Path", new Vector2(delta.magnitude + 4.5f, 4.5f), (from + to) / 2);
            line.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            Plate(line, Route, 2.25f);
        }

        private void OnNodeChanged(TourNodeData current)
        {
            if (current == null || !panel.gameObject.activeSelf) return;
            if (!drawn) DrawRoutes(current);
            marker.anchoredPosition = Position(current);
            location.text = current.DisplayName;
        }

        private void DrawRoutes(TourNodeData start)
        {
            var nodes = new List<TourNodeData> { start };
            var seen = new HashSet<TourNodeData> { start };
            var edges = new HashSet<(TourNodeData, TourNodeData)>();
            for (int i = 0; i < nodes.Count; i++)
            {
                var node = nodes[i];
                foreach (var link in node.OutgoingLinks)
                {
                    var next = link?.TargetNode;
                    if (next == null) continue;
                    if (seen.Add(next)) nodes.Add(next);
                    if (edges.Contains((next, node)) || !edges.Add((node, next))) continue;
                    DrawPath(node, next);
                }
            }
            foreach (var node in nodes)
            {
                var stop = Dot(plot, node.DisplayName, Position(node), 11, Route);
                Dot(stop, "Stop center", Vector2.zero, 5, Paper);
            }
            marker = Dot(plot, "You are here", Vector2.zero, 29, Paper);
            Dot(marker, "Current position", Vector2.zero, 24, Accent);
            Dot(marker, "Center", Vector2.zero, 8, Ink);
            drawn = true;
        }

        private static MapPlateGraphic Plate(RectTransform rect, Color color, float radius)
        {
            var plate = rect.gameObject.AddComponent<MapPlateGraphic>();
            plate.radius = radius;
            plate.color = color;
            plate.raycastTarget = false;
            return plate;
        }

        private static RectTransform Dot(RectTransform parent, string name, Vector2 position, float size, Color color)
        {
            var dot = CreateRect(parent, name, Vector2.one * size, position);
            var graphic = dot.gameObject.AddComponent<FloorBadgeGraphic>();
            graphic.color = color;
            graphic.raycastTarget = false;
            return dot;
        }

        private void OnDestroy()
        {
            if (tour != null) tour.NodeChanged -= OnNodeChanged;
        }
    }
}
