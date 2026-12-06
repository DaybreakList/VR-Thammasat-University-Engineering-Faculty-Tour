using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace VRTSE.Tour
{
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(XRSimpleInteractable))]
    public sealed class HotspotView : MonoBehaviour
    {
        [SerializeField] private XRSimpleInteractable interactable;
        [SerializeField] private Renderer visualRenderer;
        [SerializeField] private Material normalMaterial;
        [SerializeField] private Material highlightedMaterial;

        private TourManager tourManager;
        private TourNodeData targetNode;
        private Transform markerRoot;
        private PortalArrowGraphic arrow;
        private TextMeshPro destinationLabel;
        private Camera viewer;

        public TourNodeData TargetNode => targetNode;
        public TourManager TourManager => tourManager;

        private void Awake()
        {
            if (interactable == null)
                interactable = GetComponent<XRSimpleInteractable>();
            if (visualRenderer == null)
                visualRenderer = GetComponentInChildren<Renderer>();
            if (normalMaterial == null && visualRenderer != null)
                normalMaterial = visualRenderer.sharedMaterial;
        }

        private void OnEnable()
        {
            interactable.selectEntered.AddListener(OnSelected);
        }

        private void OnDisable()
        {
            interactable.selectEntered.RemoveListener(OnSelected);
        }

        public void Initialize(TourManager manager, TourNodeData destination, bool showArrow = false)
        {
            tourManager = manager;
            targetNode = destination;
            name = $"Hotspot_To_{destination.NodeId}";
            if (showArrow && markerRoot == null)
                CreateMarker();
            if (markerRoot != null)
            {
                markerRoot.gameObject.SetActive(showArrow);
                destinationLabel.text = destination.DisplayName;
                destinationLabel.gameObject.SetActive(false);
            }
            if (visualRenderer != null)
                visualRenderer.enabled = !showArrow;
            if (showArrow)
                viewer = Camera.main;
            SetHighlighted(false);
        }

        private void CreateMarker()
        {
                        markerRoot = new GameObject("Portal Marker").transform;
            markerRoot.SetParent(transform, false);
            arrow = new GameObject("Ring and Arrow").AddComponent<PortalArrowGraphic>();
            arrow.transform.SetParent(markerRoot, false);
            arrow.transform.localScale = Vector3.one * 0.01f;
            arrow.transform.localRotation = Quaternion.Euler(40f, 0f, 0f);
            destinationLabel = new GameObject("Destination").AddComponent<TextMeshPro>();
            destinationLabel.transform.SetParent(markerRoot, false);
            destinationLabel.transform.localPosition = Vector3.up * 0.76f;
            destinationLabel.rectTransform.sizeDelta = new Vector2(3.6f, 0.42f);
            destinationLabel.fontSize = 2.6f;
destinationLabel.fontStyle = FontStyles.Bold;
            destinationLabel.alignment = TextAlignmentOptions.Center;
            destinationLabel.outlineWidth = 0.25f;
            destinationLabel.outlineColor = Color.black;
            destinationLabel.raycastTarget = false;
        }

        private void LateUpdate()
        {
            if (markerRoot == null || !markerRoot.gameObject.activeSelf || viewer == null)
                return;
            var outward = Vector3.ProjectOnPlane(transform.position - viewer.transform.position, Vector3.up);
            if (outward.sqrMagnitude > 0.001f)
                markerRoot.transform.rotation = Quaternion.LookRotation(outward);
            bool aimed = interactable.isHovered;
#if UNITY_EDITOR
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (!aimed && mouse != null && Cursor.lockState != CursorLockMode.Locked)
            {
                var ray = viewer.ScreenPointToRay(mouse.position.ReadValue());
                aimed = Physics.Raycast(ray, out var hit) && hit.collider.gameObject == gameObject;
            }
#endif
            if (destinationLabel.gameObject.activeSelf != aimed)
                destinationLabel.gameObject.SetActive(aimed);
        }

        public void ConfigureVisuals(Renderer renderer, Material normal, Material highlighted)
        {
            visualRenderer = renderer;
            normalMaterial = normal;
            highlightedMaterial = highlighted;
        }

        public void SetHighlighted(bool highlighted)
        {
            if (arrow != null)
                arrow.SetColor(highlighted ? Color.yellow : new Color(0.1f, 0.75f, 1f));
            if (visualRenderer == null)
                return;

            Material material = highlighted && highlightedMaterial != null
                ? highlightedMaterial
                : normalMaterial;
            if (material != null)
                visualRenderer.sharedMaterial = material;
        }

        private void OnSelected(SelectEnterEventArgs _)
        {
            if (tourManager != null && targetNode != null)
                tourManager.ShowNode(targetNode);
        }
    }
}
