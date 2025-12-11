namespace Tools.Interaction
{
    internal class VertexInteraction : IGeoInteraction
    {
        private readonly GeometryContext _geometryContext;

        public VertexInteraction(GeometryContext geometryContext)
        {
            _geometryContext = geometryContext;
        }
    }
}
