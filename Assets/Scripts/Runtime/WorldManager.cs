using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace Tales9.Voxel.Runtime
{
    public class WorldManager : MonoBehaviour
    {
        public int seed = 20260820;
        public int viewDistance = 5;
        public Transform player;
        public Material material;
        public int maxMeshesPerFrame = 2;
        public float meshBudgetMs = 6f;
        public int maxFillsPerFrame = 8;
        public float fillBudgetMs = 6f;

        public WorldData World { get; private set; }

        private readonly Dictionary<(int, int), ChunkView> _chunkViews = new Dictionary<(int, int), ChunkView>();
        private readonly Queue<ChunkView> _meshQueue = new Queue<ChunkView>();
        private readonly HashSet<ChunkView> _meshPending = new HashSet<ChunkView>();
        private readonly Queue<(int, int)> _fillQueue = new Queue<(int, int)>();
        private readonly HashSet<(int, int)> _fillPending = new HashSet<(int, int)>();
        private Vector2Int _lastCenter;
        private Transform _worldRoot;

        private const string PlayerTag = "Player";

        private void Start()
        {
            World = new WorldData(seed);

            Material mat = material;
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                if (shader == null)
                {
                    shader = Shader.Find("Unlit/Texture");
                }
                mat = new Material(shader);
                mat.name = "VoxelMaterial";
                mat.SetTexture("_BaseMap", VoxelAtlas.CreateTexture());
                material = mat;
            }

            _worldRoot = new GameObject("World").transform;
            _worldRoot.SetParent(transform, false);

            if (player == null)
            {
                player = FindPlayer();
            }
            if (player == null)
            {
                player = SpawnPlayer();
            }

            _lastCenter = PlayerColumn();
            FillSeedArea(_lastCenter);
            EnqueueAreaFills(_lastCenter);
            StartCoroutine(FillDrainLoop());
            StartCoroutine(MeshDrainLoop());
        }

        private void Update()
        {
            Vector2Int center = PlayerColumn();
            if (center != _lastCenter)
            {
                _lastCenter = center;
                ResetFillQueue(center);
                UnloadFar(center);
            }
        }

        private List<Vector2Int> BuildColumnList(Vector2Int center)
        {
            var list = new List<Vector2Int>();
            for (int dx = -viewDistance; dx <= viewDistance; dx++)
            {
                for (int dz = -viewDistance; dz <= viewDistance; dz++)
                {
                    list.Add(new Vector2Int(center.x + dx, center.y + dz));
                }
            }
            list.Sort((a, b) => DistSqr(a, center).CompareTo(DistSqr(b, center)));
            return list;
        }

        private void FillSeedArea(Vector2Int center)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dz = -1; dz <= 1; dz++)
                {
                    int cx = center.x + dx;
                    int cz = center.y + dz;
                    if (!World.IsChunkLoaded(cx, cz))
                    {
                        World.Generator.FillChunk(World, cx, cz);
                        CreateChunkView(cx, cz);
                    }
                }
            }
        }

        private void EnqueueAreaFills(Vector2Int center)
        {
            foreach (Vector2Int col in BuildColumnList(center))
            {
                EnqueueFill(col.x, col.y);
            }
        }

        private void EnqueueFill(int cx, int cz)
        {
            if (World.IsChunkLoaded(cx, cz) || _chunkViews.ContainsKey((cx, cz)))
            {
                return;
            }
            if (_fillPending.Add((cx, cz)))
            {
                _fillQueue.Enqueue((cx, cz));
            }
        }

        private void ResetFillQueue(Vector2Int center)
        {
            _fillQueue.Clear();
            _fillPending.Clear();
            EnqueueAreaFills(center);
        }

        private bool IsWithinView(int cx, int cz)
        {
            return Mathf.Abs(cx - _lastCenter.x) <= viewDistance && Mathf.Abs(cz - _lastCenter.y) <= viewDistance;
        }

        private IEnumerator FillDrainLoop()
        {
            var sw = new Stopwatch();
            while (true)
            {
                if (_fillQueue.Count > 0)
                {
                    sw.Restart();
                    int processed = 0;
                    while (_fillQueue.Count > 0 && processed < maxFillsPerFrame && sw.ElapsedMilliseconds < fillBudgetMs)
                    {
                        (int cx, int cz) = _fillQueue.Dequeue();
                        _fillPending.Remove((cx, cz));
                        if (World.IsChunkLoaded(cx, cz) || !IsWithinView(cx, cz))
                        {
                            continue;
                        }
                        World.Generator.FillChunk(World, cx, cz);
                        CreateChunkView(cx, cz);
                        processed++;
                    }
                }
                yield return null;
            }
        }

        private void CreateChunkView(int cx, int cz)
        {
            var go = new GameObject($"Chunk ({cx},{cz})");
            go.transform.SetParent(_worldRoot, false);
            go.transform.localPosition = new Vector3(cx * ChunkData.WorldSize, 0f, cz * ChunkData.WorldSize);

            ChunkView view = go.AddComponent<ChunkView>();
            view.worldData = World;
            view.chunk = World.GetChunk(cx, cz);
            view.material = material;

            _chunkViews[(cx, cz)] = view;
            EnqueueRemesh(view);
            EnqueueNeighborRemesh(cx, cz);
        }

        private void EnqueueNeighborRemesh(int cx, int cz)
        {
            TryEnqueueNeighborRemesh(cx + 1, cz);
            TryEnqueueNeighborRemesh(cx - 1, cz);
            TryEnqueueNeighborRemesh(cx, cz + 1);
            TryEnqueueNeighborRemesh(cx, cz - 1);
        }

        private void TryEnqueueNeighborRemesh(int cx, int cz)
        {
            if (_chunkViews.TryGetValue((cx, cz), out ChunkView view))
            {
                EnqueueRemesh(view);
            }
        }

        private void UnloadFar(Vector2Int center)
        {
            var toRemove = new List<(int, int)>();
            foreach (KeyValuePair<(int, int), ChunkView> pair in _chunkViews)
            {
                int cx = pair.Key.Item1;
                int cz = pair.Key.Item2;
                if (Mathf.Abs(cx - center.x) > viewDistance || Mathf.Abs(cz - center.y) > viewDistance)
                {
                    toRemove.Add(pair.Key);
                }
            }

            foreach ((int, int) key in toRemove)
            {
                if (_chunkViews.Remove(key, out ChunkView view))
                {
                    Destroy(view.gameObject);
                }
                World.RemoveChunk(key.Item1, key.Item2);
            }

            foreach ((int, int) key in toRemove)
            {
                EnqueueNeighborRemesh(key.Item1, key.Item2);
            }
        }

        private void EnqueueRemesh(ChunkView view)
        {
            if (_meshPending.Add(view))
            {
                _meshQueue.Enqueue(view);
            }
        }

        private IEnumerator MeshDrainLoop()
        {
            var sw = new Stopwatch();
            while (true)
            {
                if (_meshQueue.Count > 0)
                {
                    sw.Restart();
                    int processed = 0;
                    while (_meshQueue.Count > 0 && processed < maxMeshesPerFrame && sw.ElapsedMilliseconds < meshBudgetMs)
                    {
                        ChunkView view = _meshQueue.Dequeue();
                        _meshPending.Remove(view);
                        if (view != null)
                        {
                            view.Remesh();
                        }
                        processed++;
                    }
                }
                yield return null;
            }
        }

        private Vector2Int PlayerColumn()
        {
            if (player == null)
            {
                return Vector2Int.zero;
            }
            Vector3 p = player.position;
            return new Vector2Int(Mathf.FloorToInt(p.x / ChunkData.WorldSize), Mathf.FloorToInt(p.z / ChunkData.WorldSize));
        }

        private float FindLandColumn(ref int x, ref int z)
        {
            for (int r = 0; r <= 48; r++)
            {
                for (int dx = -r; dx <= r; dx++)
                {
                    for (int dz = -r; dz <= r; dz++)
                    {
                        if (Mathf.Abs(dx) != r && Mathf.Abs(dz) != r)
                        {
                            continue;
                        }
                        float h = World.Generator.GetSurfaceHeight(x + dx, z + dz);
                        if (h > TerrainGenerator.SeaLevel)
                        {
                            x += dx;
                            z += dz;
                            return h;
                        }
                    }
                }
            }
            return World.Generator.GetSurfaceHeight(x, z);
        }

        private static Transform FindPlayer()
        {
            GameObject go = GameObject.FindGameObjectWithTag(PlayerTag);
            return go != null ? go.transform : null;
        }

        private Transform SpawnPlayer()
        {
            int sx = 8;
            int sz = 8;
            float h = FindLandColumn(ref sx, ref sz);

            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "Player";
            go.tag = PlayerTag;
            go.transform.position = new Vector3(sx, h + 3f, sz);

            Object.Destroy(go.GetComponent<Collider>());
            go.AddComponent<CharacterController>();
            var controller = go.AddComponent<Tales9.Player.TestPlayerController>();
            controller.spawnPoint = new Vector3(sx, h + 3f, sz);

            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                var playerMat = new Material(material);
                playerMat.SetTexture("_BaseMap", Texture2D.whiteTexture);
                playerMat.SetColor("_BaseColor", new Color(0.95f, 0.45f, 0.20f));
                renderer.sharedMaterial = playerMat;
            }

            return go.transform;
        }

        private static int DistSqr(Vector2Int a, Vector2Int b)
        {
            int dx = a.x - b.x;
            int dy = a.y - b.y;
            return dx * dx + dy * dy;
        }
    }
}