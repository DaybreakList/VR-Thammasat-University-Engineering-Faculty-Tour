using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using VRTSE.Tour;

namespace VRTSE.Editor
{
    [CustomEditor(typeof(TourManager))]
    public sealed class TourManagerEditor : UnityEditor.Editor
    {
        private InputAction saveKey;
        private string feedback;
        private TourManager Manager => (TourManager)target;

        private void OnEnable()
        {
            Manager.NodeChanged += OnNodeChanged;
            saveKey = new InputAction(binding: "<Keyboard>/f9");
            saveKey.performed += OnSaveKey;
            saveKey.Enable();
        }

        private void OnDisable()
        {
            if (target != null)
                Manager.NodeChanged -= OnNodeChanged;
            saveKey?.Dispose();
        }

        private void OnNodeChanged(TourNodeData node)
        {
            feedback = null;
            Repaint();
        }

        private void OnSaveKey(InputAction.CallbackContext context)
        {
            if (Selection.activeGameObject == Manager.gameObject)
                SaveArrival();
        }

        public override void OnInspectorGUI()
        {
            if (Application.isPlaying)
            {
                EditorGUILayout.LabelField("Arrival View", EditorStyles.boldLabel);
                if (Manager.ArrivalLink == null)
                    EditorGUILayout.HelpBox("Travel through a hotspot to set its arrival view.", MessageType.Info);
                else
                {
                    EditorGUILayout.LabelField("Route", $"{Manager.ArrivalSource.DisplayName} → {Manager.CurrentNode.DisplayName}");
                    if (GUILayout.Button("Save Arrival View (F9)"))
                        SaveArrival();
                    if (feedback != null)
                        EditorGUILayout.HelpBox(feedback, MessageType.Info);
                }
                EditorGUILayout.Space();
            }
            DrawDefaultInspector();
        }

        private void SaveArrival()
        {
            var source = Manager.ArrivalSource;
            var link = Manager.ArrivalLink;
            if (!Application.isPlaying || link == null || !EditorUtility.IsPersistent(source))
                return;

            if (Manager.TryGetViewHeading(out var heading))
            {
                Undo.RecordObject(source, "Save Arrival View");
                link.SetArrivalHeading(heading);
                EditorUtility.SetDirty(source);
                AssetDatabase.SaveAssetIfDirty(source);
                feedback = $"Saved {source.DisplayName} → {Manager.CurrentNode.DisplayName}";
                Debug.Log(feedback, source);
            }
            else
                feedback = "Look toward the walkway before saving.";
            Repaint();
        }
    }
}
