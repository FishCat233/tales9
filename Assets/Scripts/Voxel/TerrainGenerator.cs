namespace Tales9.Voxel
{
    public sealed class TerrainGenerator
    {
        private readonly int _noiseSeed;

        public TerrainGenerator(int seed)
        {
            _noiseSeed = seed * 7919 + 104729;
        }

        public int GetSurfaceHeight(int worldX, int worldZ)
        {
            float n = Noise.Fbm2D(_noiseSeed, worldX * 0.02f, worldZ * 0.02f, 4, 2f, 0.5f);
            float height = 14f + n * 24f;
            return (int)height;
        }

        public void FillChunk(WorldData world, int cx, int cz)
        {
            ChunkData chunk = world.CreateChunk(cx, cz);
            Fill(chunk, cx, cz);
        }

        private void Fill(ChunkData chunk, int cx, int cz)
        {
            int baseX = cx * ChunkData.Size;
            int baseZ = cz * ChunkData.Size;
            for (int lx = 0; lx < ChunkData.Size; lx++)
            {
                int wx = baseX + lx;
                for (int lz = 0; lz < ChunkData.Size; lz++)
                {
                    int wz = baseZ + lz;
                    int surface = GetSurfaceHeight(wx, wz);
                    for (int ly = 0; ly < ChunkData.Height; ly++)
                    {
                        chunk.Set(lx, ly, lz, GetTypeAt(ly, surface));
                    }
                }
            }
        }

        private static byte GetTypeAt(int wy, int surface)
        {
            if (wy > surface)
            {
                return VoxelType.Air;
            }
            if (wy == surface)
            {
                return VoxelType.Grass;
            }
            if (wy > surface - 4)
            {
                return VoxelType.Dirt;
            }
            return VoxelType.Stone;
        }
    }
}