namespace Tools.Interaction
{
    internal class HasTargetInteraction : IGeoInteraction
    {
        private readonly GeometryContext _geometryContext;

        public HasTargetInteraction(GeometryContext geometryContext)
        {
            _geometryContext = geometryContext;
        }
    }
}
