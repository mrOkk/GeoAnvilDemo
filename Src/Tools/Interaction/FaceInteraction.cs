namespace Tools.Interaction
{
    internal class FaceInteraction : IGeoInteraction
    {
        private readonly GeometryContext _geometryContext;

        public FaceInteraction(GeometryContext geometryContext)
        {
            _geometryContext = geometryContext;
        }
    }
}
