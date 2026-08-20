namespace Tales9.Voxel
{
    public sealed class ChunkData
    {
        public const int Size = 16;
        public const int Height = 256;
        public const int Slice = Size * Height;

        public readonly int X;
        public readonly int Z;

        private readonly byte[] _voxels;

        public ChunkData(int x, int z)
        {
            X = x;
            Z = z;
            _voxels = new byte[Size * Height * Size];
        }

        public byte Get(int x, int y, int z)
        {
            return _voxels[x + y * Size + z * Slice];
        }

        public void Set(int x, int y, int z, byte type)
        {
            _voxels[x + y * Size + z * Slice] = type;
        }
    }
}