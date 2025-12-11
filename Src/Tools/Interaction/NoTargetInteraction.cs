using UnityEngine;

namespace Tools.Interaction
{
    internal class NoTargetInteraction : IGeoInteraction
    {
        private readonly GeometryContext _geometryContext;

        public NoTargetInteraction(GeometryContext geometryContext)
        {
            _geometryContext = geometryContext;
        }

        public void WindowGui()
        {
            if (GUILayout.Button("Create"))
            {
                // TODO: Implement creation logic here
            }
        }
    }
}
