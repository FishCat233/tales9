using System.Collections.Generic;
using Tales9.Voxel.Runtime;

namespace Tales9.Voxel
{
    public static class GreedyMesher
    {
        public static VoxelMeshData Mesh(WorldData world, ChunkData chunk)
        {
            var positions = new List<float>(16384);
            var triangles = new List<int>(16384);
            var materials = new List<byte>(4096);
            var shades = new List<byte>(4096);

            for (int axis = 0; axis < 3; axis++)
            {
                int uAxis = (axis + 1) % 3;
                int vAxis = (axis + 2) % 3;
                int axisSize = Size(axis);
                int uSize = Size(uAxis);
                int vSize = Size(vAxis);

                for (int b = 0; b <= axisSize; b++)
                {
                    byte[] mask = new byte[uSize * vSize];
                    bool[] dir = new bool[uSize * vSize];
                    BuildMask(world, chunk, axis, uAxis, vAxis, uSize, vSize, b, mask, dir);
                    EmitPlane(chunk, axis, uAxis, vAxis, b, uSize, vSize, mask, dir, positions, triangles, materials, shades);
                }
            }

            return new VoxelMeshData
            {
                Positions = positions.ToArray(),
                Triangles = triangles.ToArray(),
                QuadMaterials = materials.ToArray(),
                QuadShades = shades.ToArray()
            };
        }

        private static int Size(int axis)
        {
            return axis == 1 ? ChunkData.Height : ChunkData.Size;
        }

        private static void BuildMask(WorldData world, ChunkData chunk, int axis, int uAxis, int vAxis, int uSize, int vSize,
            int b, byte[] mask, bool[] dir)
        {
            for (int u = 0; u < uSize; u++)
            {
                for (int v = 0; v < vSize; v++)
                {
                    byte behind = GetVoxelAt(world, chunk, axis, uAxis, vAxis, b - 1, u, v);
                    byte front = GetVoxelAt(world, chunk, axis, uAxis, vAxis, b, u, v);
                    int idx = u + v * uSize;
                    if (VoxelType.IsSolid(behind) && !VoxelType.IsSolid(front))
                    {
                        mask[idx] = behind;
                        dir[idx] = true;
                    }
                    else if (!VoxelType.IsSolid(behind) && VoxelType.IsSolid(front))
                    {
                        mask[idx] = front;
                        dir[idx] = false;
                    }
                }
            }
        }

        private static byte GetVoxelAt(WorldData world, ChunkData chunk, int axis, int uAxis, int vAxis, int a, int u, int v)
        {
            int x = CoordX(axis, uAxis, vAxis, a, u, v);
            int y = CoordY(axis, uAxis, vAxis, a, u, v);
            int z = CoordZ(axis, uAxis, vAxis, a, u, v);
            if (x >= 0 && x < ChunkData.Size && y >= 0 && y < ChunkData.Height && z >= 0 && z < ChunkData.Size)
            {
                return chunk.Get(x, y, z);
            }
            return world.GetVoxel(chunk.X * ChunkData.Size + x, y, chunk.Z * ChunkData.Size + z);
        }

        private static void EmitPlane(ChunkData chunk, int axis, int uAxis, int vAxis, int b, int uSize, int vSize,
            byte[] mask, bool[] dir, List<float> positions, List<int> triangles, List<byte> materials, List<byte> shades)
        {
            for (int v = 0; v < vSize; v++)
            {
                for (int u = 0; u < uSize; u++)
                {
                    int idx = u + v * uSize;
                    byte m = mask[idx];
                    if (m == 0)
                    {
                        continue;
                    }
                    bool d = dir[idx];

                    int w = 1;
                    while (u + w < uSize && mask[u + w + v * uSize] == m && dir[u + w + v * uSize] == d)
                    {
                        w++;
                    }

                    int h = 1;
                    bool extend = true;
                    while (v + h < vSize && extend)
                    {
                        for (int t = 0; t < w; t++)
                        {
                            if (mask[u + t + (v + h) * uSize] != m || dir[u + t + (v + h) * uSize] != d)
                            {
                                extend = false;
                                break;
                            }
                        }
                        if (extend)
                        {
                            h++;
                        }
                    }

                    for (int t = 0; t < w; t++)
                    {
                        for (int s = 0; s < h; s++)
                        {
                            mask[u + t + (v + s) * uSize] = 0;
                        }
                    }

                    EmitQuad(chunk, axis, uAxis, vAxis, b, u, v, w, h, d, m, positions, triangles, materials, shades);
                }
            }
        }

        private static void EmitQuad(ChunkData chunk, int axis, int uAxis, int vAxis, int b, int u, int v, int w, int h,
            bool plusDir, byte material, List<float> positions, List<int> triangles, List<byte> materials, List<byte> shades)
        {
            int baseVertex = positions.Count / 3;

            float x0, y0, z0;
            float x1, y1, z1;
            float x2, y2, z2;
            float x3, y3, z3;
            ToLocal(axis, uAxis, vAxis, b, u, v, out x0, out y0, out z0);
            ToLocal(axis, uAxis, vAxis, b, u + w, v, out x1, out y1, out z1);
            ToLocal(axis, uAxis, vAxis, b, u + w, v + h, out x2, out y2, out z2);
            ToLocal(axis, uAxis, vAxis, b, u, v + h, out x3, out y3, out z3);

            positions.Add(x0); positions.Add(y0); positions.Add(z0);
            positions.Add(x1); positions.Add(y1); positions.Add(z1);
            positions.Add(x2); positions.Add(y2); positions.Add(z2);
            positions.Add(x3); positions.Add(y3); positions.Add(z3);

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
            shades.Add(VoxelAtlas.FaceShade(axis, plusDir));
        }

        private static void ToLocal(int axis, int uAxis, int vAxis, int a, int u, int v, out float x, out float y, out float z)
        {
            x = CoordX(axis, uAxis, vAxis, a, u, v);
            y = CoordY(axis, uAxis, vAxis, a, u, v);
            z = CoordZ(axis, uAxis, vAxis, a, u, v);
        }

        private static int CoordX(int axis, int uAxis, int vAxis, int a, int u, int v)
        {
            return axis == 0 ? a : (uAxis == 0 ? u : v);
        }

        private static int CoordY(int axis, int uAxis, int vAxis, int a, int u, int v)
        {
            return axis == 1 ? a : (uAxis == 1 ? u : v);
        }

        private static int CoordZ(int axis, int uAxis, int vAxis, int a, int u, int v)
        {
            return axis == 2 ? a : (uAxis == 2 ? u : v);
        }
    }
}