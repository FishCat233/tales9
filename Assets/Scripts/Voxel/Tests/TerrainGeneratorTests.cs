using NUnit.Framework;

namespace Tales9.Voxel.Tests
{
    public class TerrainGeneratorTests
    {
        private static (int, int) FindColumn(TerrainGenerator gen, System.Func<int, bool> predicate)
        {
            for (int x = -256; x <= 256; x += 2)
            {
                for (int z = -256; z <= 256; z += 2)
                {
                    int h = gen.GetSurfaceHeight(x, z);
                    if (predicate(h))
                    {
                        return (x, z);
                    }
                }
            }
            return (int.MinValue, int.MinValue);
        }

        [Test]
        public void GetSurfaceHeight_IsDeterministicForSameSeed()
        {
            var a = new TerrainGenerator(20260820);
            var b = new TerrainGenerator(20260820);
            for (int x = -50; x <= 50; x += 7)
            {
                for (int z = -50; z <= 50; z += 7)
                {
                    Assert.AreEqual(a.GetSurfaceHeight(x, z), b.GetSurfaceHeight(x, z));
                }
            }
        }

        [Test]
        public void GetSurfaceHeight_DifferentSeedsDiffer()
        {
            var a = new TerrainGenerator(1);
            var b = new TerrainGenerator(2);
            bool anyDifferent = false;
            for (int x = 0; x < 200 && !anyDifferent; x += 5)
            {
                for (int z = 0; z < 200 && !anyDifferent; z += 5)
                {
                    if (a.GetSurfaceHeight(x, z) != b.GetSurfaceHeight(x, z))
                    {
                        anyDifferent = true;
                    }
                }
            }
            Assert.IsTrue(anyDifferent, "不同种子应产生不同地形");
        }

        [Test]
        public void GetSurfaceHeight_StaysWithinWorldBounds()
        {
            var gen = new TerrainGenerator(42);
            for (int x = -256; x <= 256; x += 3)
            {
                for (int z = -256; z <= 256; z += 3)
                {
                    int h = gen.GetSurfaceHeight(x, z);
                    Assert.That(h, Is.GreaterThanOrEqualTo(0).And.LessThan(ChunkData.Height), $"surface at ({x},{z}) = {h}");
                }
            }
        }

        [Test]
        public void Continentalness_IsDeterministicAndBounded()
        {
            var a = new TerrainGenerator(20260820);
            var b = new TerrainGenerator(20260820);
            for (int x = -256; x <= 256; x += 13)
            {
                for (int z = -256; z <= 256; z += 17)
                {
                    float ca = a.Continentalness(x, z);
                    float cb = b.Continentalness(x, z);
                    Assert.AreEqual(ca, cb, 1e-6f);
                    Assert.That(ca, Is.GreaterThanOrEqualTo(-1f).And.LessThanOrEqualTo(1f), $"c at ({x},{z}) = {ca}");
                }
            }
        }

        [Test]
        public void Continentalness_YieldsBothLandAndSea()
        {
            var gen = new TerrainGenerator(42);
            bool hasSea = false;
            bool hasLand = false;
            for (int x = -256; x <= 256 && !(hasSea && hasLand); x += 3)
            {
                for (int z = -256; z <= 256 && !(hasSea && hasLand); z += 3)
                {
                    float c = gen.Continentalness(x, z);
                    hasSea = hasSea || c < 0f;
                    hasLand = hasLand || c > 0f;
                }
            }
            Assert.IsTrue(hasSea, "大陆架值应能产生海洋区域");
            Assert.IsTrue(hasLand, "大陆架值应能产生大陆区域");
        }

        [Test]
        public void OceanColumn_HasWaterAboveSandBed()
        {
            var gen = new TerrainGenerator(42);
            var (x, z) = FindColumn(gen, h => h < TerrainGenerator.SeaLevel);
            Assert.That(x, Is.Not.EqualTo(int.MinValue), "测试范围内应存在海洋柱体");

            var world = new WorldData(42);
            world.Generator.FillChunk(world, WorldData.FloorDiv(x, ChunkData.Size), WorldData.FloorDiv(z, ChunkData.Size));

            int surface = gen.GetSurfaceHeight(x, z);
            Assert.Less(surface, TerrainGenerator.SeaLevel, $"({x},{z}) 应为水下柱体");

            for (int wy = 0; wy < ChunkData.Height; wy++)
            {
                byte actual = world.GetVoxel(x, wy, z);
                byte expected;
                if (wy > surface && wy <= TerrainGenerator.SeaLevel)
                {
                    expected = VoxelType.Water;
                }
                else if (wy == surface || (wy < surface && wy > surface - 4))
                {
                    expected = VoxelType.Sand;
                }
                else if (wy < surface)
                {
                    expected = VoxelType.Stone;
                }
                else
                {
                    expected = VoxelType.Air;
                }
                Assert.AreEqual(expected, actual, $"wy={wy} at ({x},{z})");
            }
        }

        [Test]
        public void LandColumn_HasNoWater()
        {
            var gen = new TerrainGenerator(42);
            var (x, z) = FindColumn(gen, h => h > TerrainGenerator.SeaLevel);
            Assert.That(x, Is.Not.EqualTo(int.MinValue), "测试范围内应存在大陆柱体");

            var world = new WorldData(42);
            world.Generator.FillChunk(world, WorldData.FloorDiv(x, ChunkData.Size), WorldData.FloorDiv(z, ChunkData.Size));

            int surface = gen.GetSurfaceHeight(x, z);
            Assert.Greater(surface, TerrainGenerator.SeaLevel, $"({x},{z}) 应为大陆柱体");

            for (int wy = 0; wy < ChunkData.Height; wy++)
            {
                byte voxel = world.GetVoxel(x, wy, z);
                Assert.AreNotEqual(VoxelType.Water, voxel, $"大陆柱体 ({x},{z}) 不应有水，wy={wy}");
                byte expected = wy > surface ? VoxelType.Air
                    : wy == surface ? VoxelType.Grass
                    : wy > surface - 4 ? VoxelType.Dirt
                    : VoxelType.Stone;
                Assert.AreEqual(expected, voxel, $"wy={wy}");
            }
        }
    }
}