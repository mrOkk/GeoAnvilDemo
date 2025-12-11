using Tools.Interaction;
using UnityEditor;
using UnityEngine;

namespace Tools
{
    internal class GeometryContext
    {
        public GeometryData Data;
        public Mesh Mesh;
        public MeshFilter MeshFilter;
        public bool IsEditing;

        private readonly IGeoInteraction _currentInteraction;
        private readonly IGeoInteraction[] _interactions;

        public GeometryContext()
        {
            Data = new GeometryData();
            _interactions = new IGeoInteraction[]
            {
                new NoTargetInteraction(this),
                new HasTargetInteraction(this),
                new VertexInteraction(this),
                new EdgeInteraction(this),
                new FaceInteraction(this)
            };
            _currentInteraction = _interactions[0];
        }

        public void UpdateWindow()
        {
            if (!IsEditing)
            {
                var selectedObject = Selection.activeGameObject;
                if (selectedObject != null)
                {
                    MeshFilter = selectedObject.GetComponent<MeshFilter>();
                    if (MeshFilter != null && MeshFilter.sharedMesh != null)
                    {
                        Mesh = MeshFilter.sharedMesh;
                    }
                }
            }

            GUI.enabled = false;
            MeshFilter = (MeshFilter)EditorGUILayout.ObjectField("Target", MeshFilter, typeof(MeshFilter), true);
            GUI.enabled = true;
            _currentInteraction.WindowGui();
        }

        public void UpdateScene()
        {
            _currentInteraction.SceneGui();
        }

        public void Clear()
        {
            Data = new GeometryData();
            Mesh = null;
            MeshFilter = null;
            IsEditing = false;
        }
    }
}
