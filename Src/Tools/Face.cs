using System.Collections.Generic;

namespace Tools
{
    public unsafe struct Face
    {
        public fixed int VertexIndices[3];

        public Face(int v0, int v1, int v2)
        {
            VertexIndices[0] = v0;
            VertexIndices[1] = v1;
            VertexIndices[2] = v2;
        }

        public int GetVertexIndex(int localIndex)
        {
            if (localIndex is < 0 or >= 3)
                throw new System.IndexOutOfRangeException("Face only has 3 vertex indices (0, 1, 2)");

            return VertexIndices[localIndex];
        }

        public void AddToTriangles(List<int> triangles)
        {
            triangles.Add(VertexIndices[0]);
            triangles.Add(VertexIndices[1]);
            triangles.Add(VertexIndices[2]);
        }
    }
}
