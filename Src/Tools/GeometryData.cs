using System.Collections.Generic;
using UnityEngine;

namespace Tools
{
    public class GeometryData
    {
        public Mesh Mesh;
        public List<Vector3> Vertices = new();
        public List<Vector2Int> Edges = new();
        public List<Face> Faces = new();
        private List<int> _triangles = new();

        public GeometryData()
        {
        }

        public void FromMesh(Mesh mesh)
        {
            Mesh = mesh;
            Vertices.AddRange(mesh.vertices);

            var meshTriangles = mesh.triangles;
            for (int i = 0; i < meshTriangles.Length; i += 3)
            {
                Faces.Add(new Face(
                    meshTriangles[i],
                    meshTriangles[i + 1],
                    meshTriangles[i + 2]
                ));
            }

            // Edges can be derived from faces if needed
        }

        public void CreatePlane(float size)
        {
            Mesh = new Mesh();
            Vertices.Clear();
            Edges.Clear();
            Faces.Clear();
            _triangles.Clear();

            Vertices.Add(new Vector3());
            Vertices.Add(new Vector3(size, 0, 0));
            Vertices.Add(new Vector3(0, 0, size));
            Vertices.Add(new Vector3(size, 0, size));
            Edges.Add(new Vector2Int(0, 1));
            Edges.Add(new Vector2Int(0, 2));
            Edges.Add(new Vector2Int(1, 3));
            Edges.Add(new Vector2Int(2, 3));
            Faces.Add(new Face(0, 2, 1));
            Faces.Add(new Face(1, 2, 3));
            FullUpdate();
        }

        public void FullUpdate()
        {
            _triangles.Clear();

            foreach (var face in Faces)
            {
                face.AddToTriangles(_triangles);
            }

            Mesh.SetVertices(Vertices);
            Mesh.SetTriangles(_triangles, 0);
            Mesh.RecalculateNormals();
        }
    }
}
