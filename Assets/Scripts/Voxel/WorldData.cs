using System.Collections.Generic;

namespace Tales9.Voxel
{
    public sealed class WorldData
    {
        public readonly int Seed;
        public readonly TerrainGenerator Generator;

        private readonly Dictionary<(int, int), ChunkData> _chunks;

        public WorldData(int seed)
        {
            Seed = seed;
            Generator = new TerrainGenerator(seed);
            _chunks = new Dictionary<(int, int), ChunkData>();
        }

        public bool IsChunkLoaded(int cx, int cz)
        {
            return _chunks.ContainsKey((cx, cz));
        }

        public ChunkData GetChunk(int cx, int cz)
        {
            _chunks.TryGetValue((cx, cz), out ChunkData chunk);
            return chunk;
        }

        public ChunkData CreateChunk(int cx, int cz)
        {
            var chunk = new ChunkData(cx, cz);
            _chunks[(cx, cz)] = chunk;
            return chunk;
        }

        public void RemoveChunk(int cx, int cz)
        {
            _chunks.Remove((cx, cz));
        }

        public byte GetVoxel(int wx, int wy, int wz)
        {
            if (wy < 0 || wy >= ChunkData.Height)
            {
                return VoxelType.Air;
            }
            int cx = FloorDiv(wx, ChunkData.Size);
            int cz = FloorDiv(wz, ChunkData.Size);
            ChunkData chunk = GetChunk(cx, cz);
            if (chunk == null)
            {
                return VoxelType.Air;
            }
            return chunk.Get(wx - cx * ChunkData.Size, wy, wz - cz * ChunkData.Size);
        }

        public bool IsSolid(int wx, int wy, int wz)
        {
            return VoxelType.IsSolid(GetVoxel(wx, wy, wz));
        }

        public static int FloorDiv(int a, int b)
        {
            int q = a / b;
            return a % b != 0 && (a < 0) != (b < 0) ? q - 1 : q;
        }
    }
}