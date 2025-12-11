using UnityEditor;
using UnityEngine;

namespace Tools
{
    public class GeoAnvilWindow : EditorWindow
    {
        [MenuItem("Tools/Geo Anvil/Editor Window")]
        public static void ShowWindow()
        {
            _context ??= new GeometryContext();
            _context.Clear();
            GetWindow<GeoAnvilWindow>("Geo Anvil");
        }

        private static GeometryContext _context;

        private void OnEnable()
        {
            SceneView.duringSceneGui += OnSceneGUI;
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGUI;
        }

        private void OnSceneGUI(SceneView sceneView)
        {
            _context.UpdateScene();
            sceneView.Repaint();
        }

        private void OnGUI()
        {
            _context.UpdateWindow();
        }
    }
}
