using UnityEngine;

namespace Tales9.Voxel.Runtime
{
    [RequireComponent(typeof(MeshFilter))]
    [RequireComponent(typeof(MeshRenderer))]
    [RequireComponent(typeof(MeshCollider))]
    public class ChunkView : MonoBehaviour
    {
        public WorldData worldData;
        public ChunkData chunk;
        public Material material;

        private MeshFilter _filter;
        private MeshRenderer _renderer;
        private MeshCollider _collider;
        private Mesh _mesh;
        private float[] _lastPositions;
        private int[] _lastTriangles;
        private Vector3[] _vertexBuffer;
        private Vector2[] _uvBuffer;

        private void Awake()
        {
            _filter = GetComponent<MeshFilter>();
            _renderer = GetComponent<MeshRenderer>();
            _collider = GetComponent<MeshCollider>();
            _mesh = new Mesh();
            _mesh.name = "ChunkMesh";
        }

        public void Remesh()
        {
            VoxelMeshData data = HeightfieldMesher.Mesh(worldData, chunk);
            bool hasGeometry = data.Triangles.Length > 0;
            _renderer.sharedMaterial = material;

            if (hasGeometry)
            {
                bool geometryChanged = !SameArray(_lastPositions, data.Positions) || !SameArray(_lastTriangles, data.Triangles);
                _mesh.Clear();
                FillMesh(data);
                _filter.sharedMesh = _mesh;
                if (geometryChanged)
                {
                    _collider.sharedMesh = _mesh;
                }
                _lastPositions = data.Positions;
                _lastTriangles = data.Triangles;
            }
            else
            {
                _filter.sharedMesh = null;
                _collider.sharedMesh = null;
                _lastPositions = null;
                _lastTriangles = null;
            }

            _renderer.enabled = hasGeometry;
            _collider.enabled = hasGeometry;
        }

        private static bool SameArray(float[] a, float[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
            {
                return false;
            }
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }
            return true;
        }

        private static bool SameArray(int[] a, int[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
            {
                return false;
            }
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }
            return true;
        }

        private void FillMesh(VoxelMeshData data)
        {
            int vertexCount = data.VertexCount;
            if (_vertexBuffer == null || _vertexBuffer.Length < vertexCount)
            {
                _vertexBuffer = new Vector3[vertexCount];
            }
            if (_uvBuffer == null || _uvBuffer.Length < vertexCount)
            {
                _uvBuffer = new Vector2[vertexCount];
            }

            for (int i = 0; i < vertexCount; i++)
            {
                _vertexBuffer[i] = new Vector3(
                    data.Positions[i * 3] * ChunkData.VoxelUnit,
                    data.Positions[i * 3 + 1] * ChunkData.VoxelUnit,
                    data.Positions[i * 3 + 2] * ChunkData.VoxelUnit);
            }

            int quadCount = data.QuadCount;
            for (int q = 0; q < quadCount; q++)
            {
                Rect r = VoxelAtlas.GetUVRect(data.QuadMaterials[q], data.QuadShades[q]);
                int v = q * 4;
                _uvBuffer[v] = new Vector2(r.xMin, r.yMin);
                _uvBuffer[v + 1] = new Vector2(r.xMax, r.yMin);
                _uvBuffer[v + 2] = new Vector2(r.xMax, r.yMax);
                _uvBuffer[v + 3] = new Vector2(r.xMin, r.yMax);
            }

            _mesh.vertices = _vertexBuffer;
            _mesh.uv = _uvBuffer;
            _mesh.triangles = data.Triangles;
            _mesh.RecalculateBounds();
        }
    }
}