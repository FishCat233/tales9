namespace Tales9.Voxel
{
    public struct VoxelMeshData
    {
        public float[] Positions;
        public int[] Triangles;
        public byte[] QuadMaterials;
        public byte[] QuadShades;

        public int VertexCount
        {
            get { return Positions.Length / 3; }
        }

        public int QuadCount
        {
            get { return Triangles.Length / 6; }
        }
    }
}