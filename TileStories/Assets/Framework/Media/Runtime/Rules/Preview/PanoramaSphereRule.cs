using UnityEngine;

namespace TileStories.Media
{
    // The inside-out sphere a 360 picture is painted on, pure arrays.
    // Vertices where EquirectRule looks, uvs their picture points; +Z is the picture's middle; MediaPreviewStage copies them into a Mesh.
    public static class PanoramaSphereRule
    {
        public const int DefaultSegments = 64;
        public const int DefaultRings = 32;

        public readonly struct Geometry
        {
            public readonly Vector3[] Vertices;
            public readonly Vector2[] Uvs;
            public readonly int[] Triangles;

            public Geometry(Vector3[] vertices, Vector2[] uvs, int[] triangles)
            {
                Vertices = vertices;
                Uvs = uvs;
                Triangles = triangles;
            }
        }

        public static Geometry Build(float radius, int segments = DefaultSegments, int rings = DefaultRings)
        {
            segments = Mathf.Max(3, segments);
            rings = Mathf.Max(2, rings);
            int columns = segments + 1;
            var vertices = new Vector3[columns * (rings + 1)];
            var uvs = new Vector2[vertices.Length];
            for (int row = 0; row <= rings; row++)
            {
                for (int column = 0; column <= segments; column++)
                {
                    float u = (float)column / segments;
                    float v = (float)row / rings;
                    int index = row * columns + column;
                    vertices[index] = EquirectRule.DirectionOf(u, v) * radius;
                    uvs[index] = new Vector2(u, v);
                }
            }

            var triangles = new int[segments * rings * 6];
            int t = 0;
            for (int row = 0; row < rings; row++)
            {
                for (int column = 0; column < segments; column++)
                {
                    int bottomLeft = row * columns + column;
                    int bottomRight = bottomLeft + 1;
                    int topLeft = bottomLeft + columns;
                    int topRight = topLeft + 1;
                    triangles[t++] = bottomLeft; triangles[t++] = topLeft; triangles[t++] = topRight;
                    triangles[t++] = bottomLeft; triangles[t++] = topRight; triangles[t++] = bottomRight;
                }
            }
            return new Geometry(vertices, uvs, triangles);
        }
    }
}
