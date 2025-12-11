namespace Tools.Interaction
{
    internal class EdgeInteraction : IGeoInteraction
    {
        private readonly GeometryContext _geometryContext;

        public EdgeInteraction(GeometryContext geometryContext)
        {
            _geometryContext = geometryContext;
        }
    }
}
