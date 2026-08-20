using NUnit.Framework;

namespace Tales9.Voxel.Tests
{
    public class TerrainGeneratorTests
    {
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
            for (int x = -128; x <= 128; x += 3)
            {
                for (int z = -128; z <= 128; z += 3)
                {
                    int h = gen.GetSurfaceHeight(x, z);
                    Assert.That(h, Is.GreaterThanOrEqualTo(0).And.LessThan(ChunkData.Height), $"surface at ({x},{z}) = {h}");
                }
            }
        }

        [Test]
        public void FillChunk_CreatesFullHeightAndMatchesSurfaceRule()
        {
            var world = new WorldData(20260820);
            world.Generator.FillChunk(world, 0, 0);

            ChunkData chunk = world.GetChunk(0, 0);
            Assert.IsNotNull(chunk);

            int x = 8;
            int z = 8;
            int surface = world.Generator.GetSurfaceHeight(x, z);
            for (int wy = 0; wy < ChunkData.Height; wy++)
            {
                byte expected = wy > surface ? VoxelType.Air
                    : wy == surface ? VoxelType.Grass
                    : wy > surface - 4 ? VoxelType.Dirt
                    : VoxelType.Stone;
                byte actual = world.GetVoxel(x, wy, z);
                Assert.AreEqual(expected, actual, $"wy={wy}");
            }
        }
    }
}