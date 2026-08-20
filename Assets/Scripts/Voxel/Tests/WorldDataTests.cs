using NUnit.Framework;

namespace Tales9.Voxel.Tests
{
    public class WorldDataTests
    {
        [Test]
        public void GetVoxel_UnloadedChunkReturnsAir()
        {
            var world = new WorldData(1);
            Assert.AreEqual(VoxelType.Air, world.GetVoxel(0, 0, 0));
        }

        [Test]
        public void SetAndGetVoxel_RoundTrips()
        {
            var world = new WorldData(1);
            world.CreateChunk(0, 0);
            world.GetChunk(0, 0).Set(3, 4, 5, VoxelType.Grass);
            Assert.AreEqual(VoxelType.Grass, world.GetVoxel(3, 4, 5));
        }

        [Test]
        public void GetVoxel_OutOfWorldHeightReturnsAir()
        {
            var world = new WorldData(1);
            Assert.AreEqual(VoxelType.Air, world.GetVoxel(0, -1, 0));
            Assert.AreEqual(VoxelType.Air, world.GetVoxel(0, ChunkData.Height, 0));
        }

        [Test]
        public void GetVoxel_CrossesChunkBoundary()
        {
            var world = new WorldData(1);
            world.CreateChunk(0, 0);
            world.CreateChunk(1, 0);

            world.GetChunk(0, 0).Set(15, 0, 0, VoxelType.Stone);
            world.GetChunk(1, 0).Set(0, 0, 0, VoxelType.Dirt);

            Assert.AreEqual(VoxelType.Stone, world.GetVoxel(15, 0, 0));
            Assert.AreEqual(VoxelType.Dirt, world.GetVoxel(16, 0, 0));
        }

        [Test]
        public void FloorDiv_NegativeCoords()
        {
            Assert.AreEqual(-1, WorldData.FloorDiv(-1, ChunkData.Size));
            Assert.AreEqual(-1, WorldData.FloorDiv(-16, ChunkData.Size));
            Assert.AreEqual(0, WorldData.FloorDiv(15, ChunkData.Size));
            Assert.AreEqual(1, WorldData.FloorDiv(16, ChunkData.Size));
        }

        [Test]
        public void RemoveChunk_ThenGetReturnsAir()
        {
            var world = new WorldData(1);
            world.CreateChunk(0, 0);
            world.GetChunk(0, 0).Set(0, 0, 0, VoxelType.Grass);
            world.RemoveChunk(0, 0);
            Assert.IsFalse(world.IsChunkLoaded(0, 0));
            Assert.AreEqual(VoxelType.Air, world.GetVoxel(0, 0, 0));
        }
    }
}