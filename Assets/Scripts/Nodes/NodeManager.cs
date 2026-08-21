using System.Collections.Generic;
using UnityEngine;
using Tales9.Items;
using Tales9.Voxel;

namespace Tales9.Nodes
{
    public class NodeManager : MonoBehaviour
    {
        public int viewRadius = 5;
        public int seed = 20260820;
        public int treesPerChunk = 3;

        private WorldData _world;
        private Transform _player;
        private Material _trunkMat;
        private Material _leafMat;
        private Material _pickupMat;

        private readonly Dictionary<(int, int), List<Tree>> _chunkTrees = new Dictionary<(int, int), List<Tree>>();
        private readonly HashSet<(int, int)> _processed = new HashSet<(int, int)>();
        private Vector2Int _lastCenter;

        public void Init(WorldData world, Transform player)
        {
            _world = world;
            _player = player;
            _trunkMat = MakeMaterial("TreeTrunk", new Color(0.55f, 0.36f, 0.16f));
            _leafMat = MakeMaterial("TreeLeaf", new Color(0.18f, 0.55f, 0.22f));
            _pickupMat = MakeMaterial("WoodPickup", new Color(0.48f, 0.32f, 0.14f));
            _lastCenter = PlayerColumn();
            PopulateArea(_lastCenter);
        }

        private void Update()
        {
            if (_world == null || _player == null) return;
            Vector2Int center = PlayerColumn();
            if (center != _lastCenter)
            {
                _lastCenter = center;
                PopulateArea(center);
                UnloadFar(center);
            }
        }

        private void PopulateArea(Vector2Int center)
        {
            for (int dx = -viewRadius; dx <= viewRadius; dx++)
            {
                for (int dz = -viewRadius; dz <= viewRadius; dz++)
                {
                    int cx = center.x + dx;
                    int cz = center.y + dz;
                    if (!_processed.Contains((cx, cz)))
                    {
                        SpawnTreesInChunk(cx, cz);
                    }
                }
            }
        }

        private void SpawnTreesInChunk(int cx, int cz)
        {
            _processed.Add((cx, cz));
            int count = 1 + (Rng(cx, cz, 7) % treesPerChunk);
            var trees = new List<Tree>();
            for (int i = 0; i < count; i++)
            {
                int lx = Rng(cx, cz, i * 2 + 1) % ChunkData.Size;
                int lz = Rng(cx, cz, i * 2 + 2) % ChunkData.Size;
                float wx = (cx * ChunkData.Size + lx) * ChunkData.VoxelUnit;
                float wz = (cz * ChunkData.Size + lz) * ChunkData.VoxelUnit;
                float h = _world.Generator.GetSurfaceHeight(wx, wz);
                if (h <= TerrainGenerator.SeaLevel + 0.01f) continue;
                int grid = Mathf.FloorToInt(h * ChunkData.VoxelsPerUnit);
                float y = grid * ChunkData.VoxelUnit;

                Tree t = SpawnTree(wx, y, wz);
                if (t != null) trees.Add(t);
            }
            _chunkTrees[(cx, cz)] = trees;
        }

        private Tree SpawnTree(float x, float y, float z)
        {
            var go = new GameObject("Tree");
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(x, y, z);
            Tree tree = go.AddComponent<Tree>();
            tree.Setup(60f, 20f, MaterialType.Wood, 3, _trunkMat, _leafMat, _pickupMat);
            return tree;
        }

        private void UnloadFar(Vector2Int center)
        {
            var toRemove = new List<(int, int)>();
            foreach (var kv in _chunkTrees)
            {
                if (Mathf.Abs(kv.Key.Item1 - center.x) > viewRadius || Mathf.Abs(kv.Key.Item2 - center.y) > viewRadius)
                {
                    toRemove.Add(kv.Key);
                }
            }
            foreach ((int, int) key in toRemove)
            {
                if (_chunkTrees.TryGetValue(key, out List<Tree> list))
                {
                    foreach (Tree t in list)
                    {
                        if (t != null) Destroy(t.gameObject);
                    }
                }
                _chunkTrees.Remove(key);
                _processed.Remove(key);
            }
        }

        private Vector2Int PlayerColumn()
        {
            Vector3 p = _player.position;
            return new Vector2Int(Mathf.FloorToInt(p.x / ChunkData.WorldSize), Mathf.FloorToInt(p.z / ChunkData.WorldSize));
        }

        private int Rng(int a, int b, int c)
        {
            unchecked
            {
                int h = seed;
                h ^= a * 374761393;
                h ^= b * 668265263;
                h ^= c * 1274126177;
                h = (h ^ (h >> 13)) * 1274126177;
                h ^= h >> 16;
                return h & 0x7fffffff;
            }
        }

        private static Material MakeMaterial(string name, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Texture");
            var mat = new Material(shader);
            mat.name = name;
            mat.SetTexture("_BaseMap", Texture2D.whiteTexture);
            mat.SetColor("_BaseColor", color);
            return mat;
        }
    }
}
