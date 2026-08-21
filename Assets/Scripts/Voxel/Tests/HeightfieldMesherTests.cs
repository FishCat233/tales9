using NUnit.Framework;
using UnityEngine;

namespace Tales9.Voxel.Tests
{
    public class HeightfieldMesherTests
    {
        private static (int, int) FindColumn(TerrainGenerator gen, System.Func<float, bool> predicate)
        {
            for (int x = -256; x <= 256; x += 2)
            {
                for (int z = -256; z <= 256; z += 2)
                {
                    if (predicate(gen.GetSurfaceHeight(x, z)))
                    {
                        return (x, z);
                    }
                }
            }
            return (int.MinValue, int.MinValue);
        }

        [Test]
        public void Mesh_TopFaces_NormalsPointUp()
        {
            var world = new WorldData(42);
            world.Generator.FillChunk(world, 0, 0);
            VoxelMeshData data = HeightfieldMesher.Mesh(world, world.GetChunk(0, 0));

            var mesh = new UnityEngine.Mesh();
            var verts = new UnityEngine.Vector3[data.VertexCount];
            for (int i = 0; i < data.VertexCount; i++)
            {
                verts[i] = new UnityEngine.Vector3(data.Positions[i * 3], data.Positions[i * 3 + 1], data.Positions[i * 3 + 2]);
            }
            mesh.vertices = verts;
            mesh.triangles = data.Triangles;
            mesh.RecalculateNormals();

            int top = 0;
            for (int q = 0; q < data.QuadCount; q++)
            {
                byte m = data.QuadMaterials[q];
                if (m != VoxelType.Grass && m != VoxelType.Sand && m != VoxelType.Water)
                {
                    continue;
                }
                top++;
                Assert.Greater(mesh.normals[q * 4].y, 0f, $"顶面/水面 quad {q} 法线应朝上");
            }
            Assert.Greater(top, 0, "应存在朝上的顶面");
        }

        [Test]
        public void Mesh_SideFaces_NormalsPointOutward()
        {
            var world = new WorldData(42);
            world.Generator.FillChunk(world, 2, 6);
            VoxelMeshData data = HeightfieldMesher.Mesh(world, world.GetChunk(2, 6));

            var mesh = new UnityEngine.Mesh();
            var verts = new UnityEngine.Vector3[data.VertexCount];
            for (int i = 0; i < data.VertexCount; i++)
            {
                verts[i] = new UnityEngine.Vector3(data.Positions[i * 3], data.Positions[i * 3 + 1], data.Positions[i * 3 + 2]);
            }
            mesh.vertices = verts;
            mesh.triangles = data.Triangles;
            mesh.RecalculateNormals();

            int dirt = 0, xPlus = 0, xMinus = 0, zPlus = 0, zMinus = 0, vertical = 0, inward = 0;
            for (int q = 0; q < data.QuadCount; q++)
            {
                if (data.QuadMaterials[q] != VoxelType.Dirt)
                {
                    continue;
                }
                dirt++;
                var n = mesh.normals[q * 4];
                if (Mathf.Abs(n.y) > 0.5f)
                {
                    vertical++;
                }
                if (n.x > 0.5f) xPlus++;
                else if (n.x < -0.5f) xMinus++;
                else if (n.z > 0.5f) zPlus++;
                else if (n.z < -0.5f) zMinus++;
                else inward++;
            }
            Assert.AreEqual(dirt, xPlus + xMinus + zPlus + zMinus,
                $"侧面法线应全在水平面朝外；垂直={vertical} 未命中={inward}");
        }

        [Test]
        public void Mesh_ProducesGeometry()
        {
            var world = new WorldData(42);
            world.Generator.FillChunk(world, 0, 0);
            VoxelMeshData data = HeightfieldMesher.Mesh(world, world.GetChunk(0, 0));
            Assert.Greater(data.QuadCount, 0, "地形 chunk 应产出网格");
            Assert.AreEqual(data.QuadCount * 6, data.Triangles.Length);
        }

        [Test]
        public void Mesh_TopFaces_AlignWithFilledVoxels()
        {
            var world = new WorldData(42);
            world.Generator.FillChunk(world, 0, 0);
            ChunkData chunk = world.GetChunk(0, 0);
            VoxelMeshData data = HeightfieldMesher.Mesh(world, chunk);

            for (int q = 0; q < data.QuadCount; q++)
            {
                byte m = data.QuadMaterials[q];
                if (m != VoxelType.Grass && m != VoxelType.Sand)
                {
                    continue;
                }
                int v = q * 4;
                float y = data.Positions[v * 3 + 1];
                Assert.AreEqual(y, data.Positions[(v + 1) * 3 + 1], "顶面顶点应等高");
                Assert.AreEqual(y, data.Positions[(v + 2) * 3 + 1]);
                Assert.AreEqual(y, data.Positions[(v + 3) * 3 + 1]);

                int x0 = (int)data.Positions[v * 3];
                int z0 = (int)data.Positions[v * 3 + 2];
                int x1 = (int)data.Positions[(v + 2) * 3];
                int z1 = (int)data.Positions[(v + 2) * 3 + 2];
                int gy = (int)y;
                for (int lx = x0; lx < x1; lx++)
                {
                    for (int lz = z0; lz < z1; lz++)
                    {
                        Assert.IsTrue(VoxelType.IsSolid(chunk.Get(lx, gy - 1, lz)),
                            $"顶面下方 ({lx},{gy - 1},{lz}) 应为实心");
                        byte at = chunk.Get(lx, gy, lz);
                        Assert.IsTrue(at == VoxelType.Air || at == VoxelType.Water,
                            $"顶面处 ({lx},{gy},{lz}) 应为空气或水");
                    }
                }
            }
        }

        [Test]
        public void Mesh_WaterSurface_Exists()
        {
            var gen = new TerrainGenerator(42);
            var (x, z) = FindColumn(gen, h => h < TerrainGenerator.SeaLevel);
            Assert.That(x, Is.Not.EqualTo(int.MinValue), "测试范围内应存在海洋柱体");

            int gx = x * ChunkData.VoxelsPerUnit;
            int gz = z * ChunkData.VoxelsPerUnit;
            var world = new WorldData(42);
            world.Generator.FillChunk(world, WorldData.FloorDiv(gx, ChunkData.Size), WorldData.FloorDiv(gz, ChunkData.Size));
            VoxelMeshData data = HeightfieldMesher.Mesh(world,
                world.GetChunk(WorldData.FloorDiv(gx, ChunkData.Size), WorldData.FloorDiv(gz, ChunkData.Size)));

            int seaGrid = TerrainGenerator.SeaLevel * ChunkData.VoxelsPerUnit;
            bool found = false;
            for (int q = 0; q < data.QuadCount && !found; q++)
            {
                if (data.QuadMaterials[q] == VoxelType.Water)
                {
                    int v = q * 4;
                    found = data.Positions[v * 3 + 1] == seaGrid + 1;
                }
            }
            Assert.IsTrue(found, "应存在海平面高度的水面");
        }

        [Test]
        public void Mesh_BoundarySides_MatchNeighborHeights()
        {
            var world = new WorldData(42);
            world.Generator.FillChunk(world, 2, 6);
            world.Generator.FillChunk(world, 3, 6);
            ChunkData left = world.GetChunk(2, 6);
            VoxelMeshData data = HeightfieldMesher.Mesh(world, left);

            int seaGrid = TerrainGenerator.SeaLevel * ChunkData.VoxelsPerUnit;
            int found = 0;
            for (int q = 0; q < data.QuadCount; q++)
            {
                if (data.QuadMaterials[q] != VoxelType.Dirt)
                {
                    continue;
                }
                int v = q * 4;
                if (data.Positions[v * 3] != ChunkData.Size)
                {
                    continue;
                }
                int lz = (int)data.Positions[v * 3 + 2];
                int h0 = Mathf.FloorToInt(world.Generator.GetSurfaceHeight(
                    (left.X * ChunkData.Size + ChunkData.Size - 1) * ChunkData.VoxelUnit,
                    (left.Z * ChunkData.Size + lz) * ChunkData.VoxelUnit) * ChunkData.VoxelsPerUnit);
                int h1 = Mathf.FloorToInt(world.Generator.GetSurfaceHeight(
                    (left.X * ChunkData.Size + ChunkData.Size) * ChunkData.VoxelUnit,
                    (left.Z * ChunkData.Size + lz) * ChunkData.VoxelUnit) * ChunkData.VoxelsPerUnit);

                if (h0 <= h1)
                {
                    continue;
                }
                Assert.AreEqual(Mathf.Max(h1 + 1, seaGrid + 1), (int)data.Positions[v * 3 + 1],
                    $"边界侧面下沿 ({lz}) 应与邻居高度一致");
                Assert.AreEqual(h0 + 1, (int)data.Positions[(v + 1) * 3 + 1],
                    $"边界侧面上沿 ({lz}) 应等于本列表面高度");
                found++;
            }
            Assert.Greater(found, 0, "应存在边界侧面");
        }

        [Test]
        public void Mesh_WorksWithoutLoadedNeighbors()
        {
            var world = new WorldData(42);
            world.Generator.FillChunk(world, 2, 6);
            VoxelMeshData data = HeightfieldMesher.Mesh(world, world.GetChunk(2, 6));
            Assert.Greater(data.QuadCount, 0);

            bool hasBoundarySide = false;
            for (int q = 0; q < data.QuadCount && !hasBoundarySide; q++)
            {
                if (data.QuadMaterials[q] == VoxelType.Dirt && data.Positions[q * 12] == ChunkData.Size)
                {
                    hasBoundarySide = true;
                }
            }
            Assert.IsTrue(hasBoundarySide, "邻居未加载时边界侧面也应生成（高度场纯函数）");
        }
    }
}