using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using VRTSE.Tour;

namespace VRTSE.Editor
{
    [CustomEditor(typeof(HotspotView))]
    public sealed class HotspotDirectionEditor : UnityEditor.Editor
    {
        private InputAction saveKey;
        private string lastSave;

        private void OnEnable()
        {
            if (!Application.isPlaying)
                return;
            saveKey = new InputAction(binding: "<Keyboard>/f8");
            saveKey.performed += OnSaveKey;
            saveKey.Enable();
        }

        private void OnDisable()
        {
            saveKey?.Dispose();
        }

        private void OnSaveKey(InputAction.CallbackContext context)
        {
            var hotspot = (HotspotView)target;
            if (hotspot != null && Selection.activeGameObject == hotspot.gameObject)
                SaveHeading(hotspot);
        }

        public override void OnInspectorGUI()
        {
            var hotspot = (HotspotView)target;
            var source = hotspot.TourManager?.CurrentNode;
            if (Application.isPlaying && hotspot.isActiveAndEnabled && source != null && hotspot.TargetNode != null)
            {
                EditorGUILayout.LabelField("From", source.DisplayName);
                EditorGUILayout.LabelField("To", hotspot.TargetNode.DisplayName);
                if (GUILayout.Button("Save Camera Direction (F8)"))
                    SaveHeading(hotspot);
                if (!string.IsNullOrEmpty(lastSave))
                    EditorGUILayout.HelpBox(lastSave, MessageType.Info);
                EditorGUILayout.Space();
            }
            DrawDefaultInspector();
        }

        private void SaveHeading(HotspotView hotspot)
        {
            var source = hotspot.TourManager?.CurrentNode;
            var destination = hotspot.TargetNode;
            var camera = Camera.main;
            if (!Application.isPlaying || !hotspot.isActiveAndEnabled || source == null ||
                destination == null || camera == null || !EditorUtility.IsPersistent(source))
                return;

            // TourManager places hotspots in container space at a fixed height and radius.
            var direction = hotspot.transform.parent.InverseTransformDirection(camera.transform.forward);
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f)
            {
                lastSave = "Look toward the walkway before saving.";
                Repaint();
                return;
            }
            direction.Normalize();

            using var asset = new SerializedObject(source);
            var links = asset.FindProperty("outgoingLinks");
            for (int i = 0; i < links.arraySize; i++)
            {
                var link = links.GetArrayElementAtIndex(i);
                if (link.FindPropertyRelative("targetNode").objectReferenceValue != destination)
                    continue;

                link.FindPropertyRelative("localDirection").vector3Value = direction;
                asset.ApplyModifiedProperties();
                AssetDatabase.SaveAssetIfDirty(source);

                var position = hotspot.transform.localPosition;
                float radius = new Vector2(position.x, position.z).magnitude;
                hotspot.transform.localPosition = direction * radius + Vector3.up * position.y;
                lastSave = $"Saved {source.DisplayName} → {destination.DisplayName}";
                Debug.Log(lastSave, source);
                Repaint();
                return;
            }
        }
    }
}
