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
        public int maxMeshesPerFrame = 6;
        public float meshBudgetMs = 6f;

        public WorldData World { get; private set; }

        private readonly Dictionary<(int, int), ChunkView> _chunkViews = new Dictionary<(int, int), ChunkView>();
        private readonly Queue<ChunkView> _meshQueue = new Queue<ChunkView>();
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
            FillAreaData(_lastCenter);
            EnqueueAreaMeshes(_lastCenter);
            StartCoroutine(MeshDrainLoop());
        }

        private void Update()
        {
            Vector2Int center = PlayerColumn();
            if (center != _lastCenter)
            {
                _lastCenter = center;
                FillAreaData(center);
                EnqueueAreaMeshes(center);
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

        private void FillAreaData(Vector2Int center)
        {
            foreach (Vector2Int col in BuildColumnList(center))
            {
                if (!World.IsChunkLoaded(col.x, col.y))
                {
                    World.Generator.FillChunk(World, col.x, col.y);
                }
            }
        }

        private void EnqueueAreaMeshes(Vector2Int center)
        {
            var added = new HashSet<(int, int)>();
            foreach (Vector2Int col in BuildColumnList(center))
            {
                if (!_chunkViews.ContainsKey((col.x, col.y)))
                {
                    CreateChunkView(col.x, col.y);
                    added.Add((col.x, col.y));
                }
            }

            foreach ((int, int) key in added)
            {
                EnqueueNeighborRemesh(key.Item1, key.Item2, added);
            }
        }

        private void CreateChunkView(int cx, int cz)
        {
            var go = new GameObject($"Chunk ({cx},{cz})");
            go.transform.SetParent(_worldRoot, false);
            go.transform.localPosition = new Vector3(cx * ChunkData.Size, 0f, cz * ChunkData.Size);

            ChunkView view = go.AddComponent<ChunkView>();
            view.world = this;
            view.chunk = World.GetChunk(cx, cz);

            _chunkViews[(cx, cz)] = view;
            EnqueueRemesh(view);
        }

        private void EnqueueNeighborRemesh(int cx, int cz, HashSet<(int, int)> added)
        {
            TryEnqueueNeighborRemesh(cx + 1, cz, added);
            TryEnqueueNeighborRemesh(cx - 1, cz, added);
            TryEnqueueNeighborRemesh(cx, cz + 1, added);
            TryEnqueueNeighborRemesh(cx, cz - 1, added);
        }

        private void TryEnqueueNeighborRemesh(int cx, int cz, HashSet<(int, int)> added)
        {
            if (added != null && added.Contains((cx, cz)))
            {
                return;
            }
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
                EnqueueNeighborRemesh(key.Item1, key.Item2, null);
            }
        }

        private void EnqueueRemesh(ChunkView view)
        {
            _meshQueue.Enqueue(view);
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
            return new Vector2Int(Mathf.FloorToInt(p.x / ChunkData.Size), Mathf.FloorToInt(p.z / ChunkData.Size));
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
            int h = World.Generator.GetSurfaceHeight(sx, sz);

            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "Player";
            go.tag = PlayerTag;
            go.transform.position = new Vector3(sx, h + 3f, sz);

            Object.Destroy(go.GetComponent<Collider>());
            go.AddComponent<CharacterController>();
            go.AddComponent<Tales9.Player.TestPlayerController>();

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