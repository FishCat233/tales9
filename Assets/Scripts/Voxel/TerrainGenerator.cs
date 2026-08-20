namespace Tales9.Voxel
{
    public sealed class TerrainGenerator
    {
        public const int SeaLevel = 22;

        private const float ContinentFrequency = 0.005f;
        private const int ContinentOctaves = 2;
        private const float ElevationFrequency = 0.018f;
        private const int ElevationOctaves = 3;
        private const float MountainFrequency = 0.028f;
        private const int MountainOctaves = 3;
        private const float DetailFrequency = 0.07f;
        private const int DetailOctaves = 2;

        private const float ContinentAmplitude = 24f;
        private const float MountainAmplitude = 26f;
        private const float ElevationAmplitude = 14f;
        private const float DetailAmplitude = 3f;

        private readonly int _continentSeed;
        private readonly int _elevationSeed;
        private readonly int _mountainSeed;
        private readonly int _detailSeed;

        public TerrainGenerator(int seed)
        {
            _continentSeed = Derive(seed, 1);
            _elevationSeed = Derive(seed, 2);
            _mountainSeed = Derive(seed, 3);
            _detailSeed = Derive(seed, 4);
        }

        private static int Derive(int seed, int slot)
        {
            return seed * 7919 + 104729 + slot * 15485863;
        }

        public float Continentalness(int worldX, int worldZ)
        {
            float n = Noise.Fbm2D(_continentSeed, worldX * ContinentFrequency, worldZ * ContinentFrequency,
                ContinentOctaves, 2f, 0.5f);
            return n * 2f - 1f;
        }

        public int GetSurfaceHeight(int worldX, int worldZ)
        {
            float c = Continentalness(worldX, worldZ);
            float m = Noise.Fbm2D(_mountainSeed, worldX * MountainFrequency, worldZ * MountainFrequency,
                MountainOctaves, 2f, 0.5f);
            float e = Noise.Fbm2D(_elevationSeed, worldX * ElevationFrequency, worldZ * ElevationFrequency,
                ElevationOctaves, 2f, 0.5f);
            float d = Noise.Fbm2D(_detailSeed, worldX * DetailFrequency, worldZ * DetailFrequency,
                DetailOctaves, 2f, 0.5f);

            float terrainBase = c * ContinentAmplitude;
            float mountainBoost = MountainBoost(m) * MountainAmplitude;
            float undulation = (e - 0.5f) * ElevationAmplitude + (d - 0.5f) * DetailAmplitude;

            int h = (int)(SeaLevel + terrainBase + mountainBoost + undulation);
            if (h < 0)
            {
                h = 0;
            }
            else if (h >= ChunkData.Height)
            {
                h = ChunkData.Height - 1;
            }
            return h;
        }

        private static float MountainBoost(float m)
        {
            const float low = 0.55f;
            const float high = 0.82f;
            if (m <= low)
            {
                return 0f;
            }
            if (m >= high)
            {
                return 1f;
            }
            float t = (m - low) / (high - low);
            return t * t * (3f - 2f * t);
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
                    int top = surface > SeaLevel ? surface : SeaLevel;
                    for (int ly = 0; ly <= top; ly++)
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
                return surface < SeaLevel && wy <= SeaLevel ? VoxelType.Water : VoxelType.Air;
            }
            if (wy == surface)
            {
                return surface <= SeaLevel ? VoxelType.Sand : VoxelType.Grass;
            }
            if (wy > surface - 4)
            {
                return surface <= SeaLevel ? VoxelType.Sand : VoxelType.Dirt;
            }
            return VoxelType.Stone;
        }
    }
}