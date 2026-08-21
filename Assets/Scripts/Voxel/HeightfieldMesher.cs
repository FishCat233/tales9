using System.Collections.Generic;
using UnityEngine;
using Tales9.Voxel.Runtime;

namespace Tales9.Voxel
{
    public static class HeightfieldMesher
    {
        public static VoxelMeshData Mesh(WorldData world, ChunkData chunk)
        {
            var positions = new List<float>(8192);
            var triangles = new List<int>(8192);
            var materials = new List<byte>(2048);
            var shades = new List<byte>(2048);

            int size = ChunkData.Size;
            int seaGrid = TerrainGenerator.SeaLevel * ChunkData.VoxelsPerUnit;
            int stride = size + 2;
            int[] surf = new int[stride * stride];

            for (int lz = -1; lz <= size; lz++)
            {
                float wz = (chunk.Z * size + lz) * ChunkData.VoxelUnit;
                for (int lx = -1; lx <= size; lx++)
                {
                    float wx = (chunk.X * size + lx) * ChunkData.VoxelUnit;
                    surf[(lx + 1) + (lz + 1) * stride] = Mathf.FloorToInt(world.Generator.GetSurfaceHeight(wx, wz) * ChunkData.VoxelsPerUnit);
                }
            }

            EmitTopFaces(chunk, size, surf, stride, seaGrid, positions, triangles, materials, shades);
            EmitWaterFaces(chunk, size, surf, stride, seaGrid, positions, triangles, materials, shades);
            EmitSideFaces(chunk, size, surf, stride, seaGrid, positions, triangles, materials, shades);

            return new VoxelMeshData
            {
                Positions = positions.ToArray(),
                Triangles = triangles.ToArray(),
                QuadMaterials = materials.ToArray(),
                QuadShades = shades.ToArray()
            };
        }

        private static void EmitTopFaces(ChunkData chunk, int size, int[] surf, int stride, int seaGrid,
            List<float> positions, List<int> triangles, List<byte> materials, List<byte> shades)
        {
            for (int lz = 0; lz < size; lz++)
            {
                int lx = 0;
                while (lx < size)
                {
                    int s = surf[(lx + 1) + (lz + 1) * stride];
                    if (s >= seaGrid)
                    {
                        int w = 1;
                        while (lx + w < size && surf[(lx + w + 1) + (lz + 1) * stride] == s)
                        {
                            w++;
                        }
                        EmitQuadY(positions, triangles, materials, shades, lx, s + 1, lz, lx + w, s + 1, lz + 1,
                            VoxelType.Grass, true);
                        lx += w;
                    }
                    else
                    {
                        int w = 1;
                        while (lx + w < size && surf[(lx + w + 1) + (lz + 1) * stride] == s)
                        {
                            w++;
                        }
                        EmitQuadY(positions, triangles, materials, shades, lx, s + 1, lz, lx + w, s + 1, lz + 1,
                            VoxelType.Sand, true);
                        lx += w;
                    }
                }
            }
        }

        private static void EmitWaterFaces(ChunkData chunk, int size, int[] surf, int stride, int seaGrid,
            List<float> positions, List<int> triangles, List<byte> materials, List<byte> shades)
        {
            for (int lz = 0; lz < size; lz++)
            {
                int lx = 0;
                while (lx < size)
                {
                    int s = surf[(lx + 1) + (lz + 1) * stride];
                    if (s < seaGrid)
                    {
                        int w = 1;
                        while (lx + w < size && surf[(lx + w + 1) + (lz + 1) * stride] == s)
                        {
                            w++;
                        }
                        EmitQuadY(positions, triangles, materials, shades, lx, seaGrid + 1, lz, lx + w, seaGrid + 1, lz + 1,
                            VoxelType.Water, true);
                        lx += w;
                    }
                    else
                    {
                        lx++;
                    }
                }
            }
        }

        private static void EmitSideFaces(ChunkData chunk, int size, int[] surf, int stride, int seaGrid,
            List<float> positions, List<int> triangles, List<byte> materials, List<byte> shades)
        {
            for (int lz = 0; lz < size; lz++)
            {
                for (int lx = 0; lx < size; lx++)
                {
                    int idx = (lx + 1) + (lz + 1) * stride;
                    int h0 = surf[idx];
                    if (h0 <= seaGrid)
                    {
                        continue;
                    }
                    byte m = VoxelType.Dirt;

                    int hp = surf[(lx + 2) + (lz + 1) * stride];
                    if (h0 > hp)
                    {
                        EmitSideQuadX(positions, triangles, materials, shades, lx + 1, Mathf.Max(hp + 1, seaGrid + 1), h0 + 1, lz, lz + 1, m, true);
                    }

                    int hm = surf[lx + (lz + 1) * stride];
                    if (h0 > hm)
                    {
                        EmitSideQuadX(positions, triangles, materials, shades, lx, Mathf.Max(hm + 1, seaGrid + 1), h0 + 1, lz, lz + 1, m, false);
                    }

                    int hzp = surf[(lx + 1) + (lz + 2) * stride];
                    if (h0 > hzp)
                    {
                        EmitSideQuadZ(positions, triangles, materials, shades, lx, lx + 1, Mathf.Max(hzp + 1, seaGrid + 1), h0 + 1, lz + 1, m, true);
                    }

                    int hzm = surf[(lx + 1) + lz * stride];
                    if (h0 > hzm)
                    {
                        EmitSideQuadZ(positions, triangles, materials, shades, lx, lx + 1, Mathf.Max(hzm + 1, seaGrid + 1), h0 + 1, lz, m, false);
                    }
                }
            }
        }

        private static void EmitQuadY(List<float> positions, List<int> triangles, List<byte> materials, List<byte> shades,
            int x0, int y0, int z0, int x1, int y1, int z1, byte material, bool plusDir)
        {
            int baseVertex = positions.Count / 3;
            positions.Add(x0); positions.Add(y0); positions.Add(z0);
            positions.Add(x1); positions.Add(y1); positions.Add(z0);
            positions.Add(x1); positions.Add(y1); positions.Add(z1);
            positions.Add(x0); positions.Add(y0); positions.Add(z1);

            if (plusDir)
            {
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 2);
                triangles.Add(baseVertex + 1);
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 3);
                triangles.Add(baseVertex + 2);
            }
            else
            {
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 1);
                triangles.Add(baseVertex + 2);
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 2);
                triangles.Add(baseVertex + 3);
            }

            materials.Add(material);
            shades.Add(VoxelAtlas.FaceShade(1, plusDir));
        }

        private static void EmitSideQuadX(List<float> positions, List<int> triangles, List<byte> materials, List<byte> shades,
            int x, int y0, int y1, int z0, int z1, byte material, bool plusDir)
        {
            int baseVertex = positions.Count / 3;
            positions.Add(x); positions.Add(y0); positions.Add(z0);
            positions.Add(x); positions.Add(y1); positions.Add(z0);
            positions.Add(x); positions.Add(y1); positions.Add(z1);
            positions.Add(x); positions.Add(y0); positions.Add(z1);

            if (plusDir)
            {
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 1);
                triangles.Add(baseVertex + 2);
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 2);
                triangles.Add(baseVertex + 3);
            }
            else
            {
                triangles.Add(baseVertex + 1);
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 2);
                triangles.Add(baseVertex + 2);
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 3);
            }

            materials.Add(material);
            shades.Add(VoxelAtlas.FaceShade(0, plusDir));
        }

        private static void EmitSideQuadZ(List<float> positions, List<int> triangles, List<byte> materials, List<byte> shades,
            int x0, int x1, int y0, int y1, int z, byte material, bool plusDir)
        {
            int baseVertex = positions.Count / 3;
            positions.Add(x0); positions.Add(y0); positions.Add(z);
            positions.Add(x1); positions.Add(y0); positions.Add(z);
            positions.Add(x1); positions.Add(y1); positions.Add(z);
            positions.Add(x0); positions.Add(y1); positions.Add(z);

            if (plusDir)
            {
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 1);
                triangles.Add(baseVertex + 2);
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 2);
                triangles.Add(baseVertex + 3);
            }
            else
            {
                triangles.Add(baseVertex + 1);
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 2);
                triangles.Add(baseVertex + 2);
                triangles.Add(baseVertex);
                triangles.Add(baseVertex + 3);
            }

            materials.Add(material);
            shades.Add(VoxelAtlas.FaceShade(2, plusDir));
        }
    }
}