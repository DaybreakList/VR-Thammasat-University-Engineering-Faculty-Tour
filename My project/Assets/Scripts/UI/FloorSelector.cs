using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace VRTSE.UI
{
    public sealed class FloorSelector : MonoBehaviour
    {
        [SerializeField] private int floorNumber;
        private readonly HashSet<int> pointers = new();
        private GameObject menu;
        private bool switching;
        private float closeAt;

        private void Start()
        {
            var camera = Camera.main;
            if (camera == null) return;
            FloorMapView.Create(camera, GetComponent<VRTSE.Tour.TourManager>(), floorNumber);
            var panel = new GameObject("Floor selector", typeof(Canvas), typeof(GraphicRaycaster),
                typeof(TrackedDeviceGraphicRaycaster));
            var canvas = panel.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = camera;
            var root = (RectTransform)panel.transform;
            root.SetParent(camera.transform, false);
            root.sizeDelta = new Vector2(124, 124);
            root.localScale = Vector3.one * 0.0024f;
            root.position = camera.ViewportToWorldPoint(new Vector3(0.84f, 0.82f, 1.55f));
            var hitArea = panel.AddComponent<Image>();
            hitArea.color = Color.clear;
            hitArea.canvasRenderer.cullTransparentMesh = false;

            var badge = CreateRect(root, "Current floor", new Vector2(90, 90), Vector2.zero);
            badge.gameObject.AddComponent<FloorBadgeGraphic>().color = new Color32(17, 55, 70, 255);
            MakeText(badge, floorNumber.ToString(), 44, Color.white);

            const int rowHeight = 54;
            const int rowWidth = 208;
            var list = CreateRect(root, "Floors", new Vector2(rowWidth, 7 * rowHeight),
                new Vector2((badge.sizeDelta.x - rowWidth) / 2f, -(badge.sizeDelta.y + 7 * rowHeight) / 2f));
            list.gameObject.AddComponent<Image>().color = new Color32(17, 36, 48, 250);
            menu = list.gameObject;
            for (int n = 1; n <= 7; n++)
            {
                int destination = n;
                bool current = n == floorNumber;
                bool available = Application.CanStreamedLevelBeLoaded($"Floor{n}");
                var row = CreateRect(list, $"Floor {n}", new Vector2(rowWidth, rowHeight),
                    Vector2.up * ((4 - n) * rowHeight));
                var surface = row.gameObject.AddComponent<Image>();
                surface.color = current ? new Color32(35, 75, 87, 255) :
                    available ? new Color32(26, 99, 124, 255) : new Color32(31, 45, 52, 255);
                string suffix = current ? "  •  Here" : available ? "" : "  ·  Soon";
                MakeText(row, $"Floor {n}{suffix}", 24, available ? Color.white : new Color32(171, 183, 189, 255));
                if (!current && available)
                {
                    var button = row.gameObject.AddComponent<Button>();
                    button.targetGraphic = surface;
                    button.onClick.AddListener(() => SwitchTo(destination));
                }
            }
            menu.SetActive(false);
            var hover = panel.AddComponent<EventTrigger>();
            Listen(hover, EventTriggerType.PointerEnter, e =>
            {
                pointers.Add(e.pointerId);
                menu.SetActive(true);
            });
            Listen(hover, EventTriggerType.PointerExit, e =>
            {
                pointers.Remove(e.pointerId);
                closeAt = Time.unscaledTime + 1.0f;
            });
        }

        private void Update()
        {
            if (menu != null && menu.activeSelf && pointers.Count == 0 && Time.unscaledTime >= closeAt)
                menu.SetActive(false);
        }

        private void SwitchTo(int destination)
        {
            if (switching) return;
            switching = true;
            SceneManager.LoadSceneAsync($"Floor{destination}");
        }

        private static void Listen(EventTrigger trigger, EventTriggerType type, System.Action<PointerEventData> handler)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(data => handler((PointerEventData)data));
            trigger.triggers.Add(entry);
        }

        internal static RectTransform CreateRect(RectTransform parent, string name, Vector2 size, Vector2 position)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        internal static TextMeshProUGUI MakeText(RectTransform parent, string value, int size, Color color)
        {
            var rect = CreateRect(parent, "Label", parent.sizeDelta, Vector2.zero);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.text = value;
            label.fontSize = size;
            label.color = color;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            return label;
        }
    }
}
