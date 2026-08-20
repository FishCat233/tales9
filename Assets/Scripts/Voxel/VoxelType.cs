namespace Tales9.Voxel
{
    public static class VoxelType
    {
        public const byte Air = 0;
        public const byte Grass = 1;
        public const byte Dirt = 2;
        public const byte Stone = 3;

        public static bool IsSolid(byte type)
        {
            return type != Air;
        }
    }
}