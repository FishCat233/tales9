using UnityEngine;

namespace Tales9.Voxel.Runtime
{
    [RequireComponent(typeof(MeshFilter))]
    [RequireComponent(typeof(MeshRenderer))]
    [RequireComponent(typeof(MeshCollider))]
    public class ChunkView : MonoBehaviour
    {
        public WorldManager world;
        public ChunkData chunk;

        private MeshFilter _filter;
        private MeshRenderer _renderer;
        private MeshCollider _collider;
        private Mesh _mesh;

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
            VoxelMeshData data = GreedyMesher.Mesh(world.World, chunk);
            bool hasGeometry = data.Triangles.Length > 0;
            _renderer.sharedMaterial = world.material;

            if (hasGeometry)
            {
                _mesh.Clear();
                FillMesh(data);
                _filter.sharedMesh = _mesh;
                _collider.sharedMesh = _mesh;
            }
            else
            {
                _filter.sharedMesh = null;
                _collider.sharedMesh = null;
            }

            _renderer.enabled = hasGeometry;
            _collider.enabled = hasGeometry;
        }

        private void FillMesh(VoxelMeshData data)
        {
            int vertexCount = data.VertexCount;
            var vertices = new Vector3[vertexCount];
            for (int i = 0; i < vertexCount; i++)
            {
                vertices[i] = new Vector3(data.Positions[i * 3], data.Positions[i * 3 + 1], data.Positions[i * 3 + 2]);
            }

            var uvs = new Vector2[vertexCount];
            int quadCount = data.QuadCount;
            for (int q = 0; q < quadCount; q++)
            {
                Rect r = VoxelAtlas.GetUVRect(data.QuadMaterials[q], data.QuadShades[q]);
                int v = q * 4;
                uvs[v] = new Vector2(r.xMin, r.yMin);
                uvs[v + 1] = new Vector2(r.xMax, r.yMin);
                uvs[v + 2] = new Vector2(r.xMax, r.yMax);
                uvs[v + 3] = new Vector2(r.xMin, r.yMax);
            }

            _mesh.vertices = vertices;
            _mesh.uv = uvs;
            _mesh.triangles = data.Triangles;
            _mesh.RecalculateBounds();
        }
    }
}