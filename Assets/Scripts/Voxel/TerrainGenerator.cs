using UnityEngine;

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

        public float Continentalness(float worldX, float worldZ)
        {
            float n = Noise.Fbm2D(_continentSeed, worldX * ContinentFrequency, worldZ * ContinentFrequency,
                ContinentOctaves, 2f, 0.5f);
            return n * 2f - 1f;
        }

        public float GetSurfaceHeight(float worldX, float worldZ)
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

            float h = SeaLevel + terrainBase + mountainBoost + undulation;
            if (h < 0f)
            {
                return 0f;
            }
            if (h >= ChunkData.WorldHeight)
            {
                return ChunkData.WorldHeight - 1f;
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
            int seaGrid = SeaLevel * ChunkData.VoxelsPerUnit;
            for (int lx = 0; lx < ChunkData.Size; lx++)
            {
                float wx = (baseX + lx) * ChunkData.VoxelUnit;
                for (int lz = 0; lz < ChunkData.Size; lz++)
                {
                    float wz = (baseZ + lz) * ChunkData.VoxelUnit;
                    FillColumn(chunk, lx, lz, GetSurfaceHeight(wx, wz), seaGrid);
                }
            }
        }

        private static void FillColumn(ChunkData chunk, int lx, int lz, float surface, int seaGrid)
        {
            int surfaceGrid = Mathf.FloorToInt(surface * ChunkData.VoxelsPerUnit);
            bool watery = surfaceGrid < seaGrid;
            byte surfaceType = watery ? VoxelType.Sand : VoxelType.Grass;
            byte subType = watery ? VoxelType.Sand : VoxelType.Dirt;

            int stoneTop = surfaceGrid - 8;
            for (int ly = 0; ly < stoneTop; ly++)
            {
                chunk.Set(lx, ly, lz, VoxelType.Stone);
            }

            int start = stoneTop > 0 ? stoneTop : 0;
            for (int ly = start; ly < surfaceGrid; ly++)
            {
                chunk.Set(lx, ly, lz, subType);
            }

            chunk.Set(lx, surfaceGrid, lz, surfaceType);

            if (watery)
            {
                for (int ly = surfaceGrid + 1; ly <= seaGrid; ly++)
                {
                    chunk.Set(lx, ly, lz, VoxelType.Water);
                }
            }
        }
    }
}