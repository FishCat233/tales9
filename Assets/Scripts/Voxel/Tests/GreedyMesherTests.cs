using NUnit.Framework;

namespace Tales9.Voxel.Tests
{
    public class GreedyMesherTests
    {
        [Test]
        public void EmptyChunk_ProducesNoGeometry()
        {
            var world = new WorldData(1);
            world.CreateChunk(0, 0);
            ChunkData chunk = world.GetChunk(0, 0);
            VoxelMeshData data = GreedyMesher.Mesh(world, chunk);
            Assert.AreEqual(0, data.VertexCount);
            Assert.AreEqual(0, data.Triangles.Length);
            Assert.AreEqual(0, data.QuadCount);
            Assert.AreEqual(data.QuadCount * 6, data.Triangles.Length);
        }

        [Test]
        public void SingleVoxel_ProducesSixFaces()
        {
            var world = new WorldData(1);
            world.CreateChunk(0, 0);
            ChunkData chunk = world.GetChunk(0, 0);
            chunk.Set(0, 0, 0, VoxelType.Stone);

            VoxelMeshData data = GreedyMesher.Mesh(world, chunk);
            Assert.AreEqual(6, data.QuadCount, "孤立体素应有 6 个可见面");
            Assert.AreEqual(24, data.VertexCount);
            Assert.AreEqual(36, data.Triangles.Length);
            Assert.AreEqual(VoxelType.Stone, data.QuadMaterials[0]);
        }

        [Test]
        public void AdjacentVoxels_CullSharedFace()
        {
            var world = new WorldData(1);
            world.CreateChunk(0, 0);
            ChunkData chunk = world.GetChunk(0, 0);
            chunk.Set(0, 0, 0, VoxelType.Stone);
            chunk.Set(1, 0, 0, VoxelType.Stone);

            VoxelMeshData data = GreedyMesher.Mesh(world, chunk);
            Assert.AreEqual(6, data.QuadCount, "两个相邻体素的共享面应被剔除并合并为 6 面");
            Assert.AreEqual(24, data.VertexCount);
            Assert.AreEqual(36, data.Triangles.Length);
        }

        [Test]
        public void FullySolidChunk_OnlyOuterFaces()
        {
            var world = new WorldData(1);
            world.CreateChunk(0, 0);
            ChunkData chunk = world.GetChunk(0, 0);
            for (int x = 0; x < ChunkData.Size; x++)
            {
                for (int y = 0; y < ChunkData.Height; y++)
                {
                    for (int z = 0; z < ChunkData.Size; z++)
                    {
                        chunk.Set(x, y, z, VoxelType.Dirt);
                    }
                }
            }

            VoxelMeshData data = GreedyMesher.Mesh(world, chunk);
            Assert.AreEqual(6, data.QuadCount, "实心 chunk 只保留 6 个外表面");
            Assert.AreEqual(24, data.VertexCount);
            Assert.AreEqual(36, data.Triangles.Length);
        }

        [Test]
        public void VerticalWall_MergesIntoSixQuads()
        {
            var world = new WorldData(1);
            world.CreateChunk(0, 0);
            ChunkData chunk = world.GetChunk(0, 0);
            for (int x = 0; x < 8; x++)
            {
                chunk.Set(x, 0, 0, VoxelType.Stone);
            }

            VoxelMeshData data = GreedyMesher.Mesh(world, chunk);
            Assert.AreEqual(6, data.QuadCount, "8 个连成一排的体素应贪心合并为 6 个四边形");
            Assert.AreEqual(24, data.VertexCount);
            Assert.AreEqual(36, data.Triangles.Length);
        }

        [Test]
        public void FullHeightWall_MergesVertically()
        {
            var world = new WorldData(1);
            world.CreateChunk(0, 0);
            ChunkData chunk = world.GetChunk(0, 0);
            for (int y = 0; y < ChunkData.Height; y++)
            {
                chunk.Set(0, y, 0, VoxelType.Stone);
            }

            VoxelMeshData data = GreedyMesher.Mesh(world, chunk);
            Assert.AreEqual(6, data.QuadCount, "全高墙应沿 Y 贪心合并为 6 个四边形");
            Assert.AreEqual(24, data.VertexCount);
            Assert.AreEqual(36, data.Triangles.Length);
        }

        [Test]
        public void CrossChunkBoundary_CullsSharedFaceWhenNeighborLoaded()
        {
            var world = new WorldData(1);
            world.CreateChunk(0, 0);
            world.CreateChunk(1, 0);

            ChunkData left = world.GetChunk(0, 0);
            ChunkData right = world.GetChunk(1, 0);
            left.Set(15, 0, 15, VoxelType.Stone);
            right.Set(0, 0, 15, VoxelType.Stone);

            VoxelMeshData leftData = GreedyMesher.Mesh(world, left);
            VoxelMeshData rightData = GreedyMesher.Mesh(world, right);

            Assert.AreEqual(5, leftData.QuadCount, "左 chunk 朝向邻居的面应被剔除");
            Assert.AreEqual(5, rightData.QuadCount, "右 chunk 朝向邻居的面应被剔除");
        }

        [Test]
        public void CrossChunkBoundary_NeighborUnloadedShowsFace()
        {
            var world = new WorldData(1);
            world.CreateChunk(0, 0);
            ChunkData left = world.GetChunk(0, 0);
            left.Set(15, 0, 15, VoxelType.Stone);

            VoxelMeshData data = GreedyMesher.Mesh(world, left);
            Assert.AreEqual(6, data.QuadCount, "邻居未加载时边界面应保留");
        }

        [Test]
        public void SameSeed_ProducesIdenticalMesh()
        {
            VoxelMeshData a = BuildWorldMesh(12345);
            VoxelMeshData b = BuildWorldMesh(12345);
            Assert.AreEqual(a.Positions.Length, b.Positions.Length);
            Assert.AreEqual(a.Triangles.Length, b.Triangles.Length);
            for (int i = 0; i < a.Positions.Length; i++)
            {
                Assert.That(a.Positions[i], Is.EqualTo(b.Positions[i]).Within(1e-6f));
            }
        }

        private static VoxelMeshData BuildWorldMesh(int seed)
        {
            var world = new WorldData(seed);
            world.Generator.FillChunk(world, 0, 0);
            return GreedyMesher.Mesh(world, world.GetChunk(0, 0));
        }
    }
}