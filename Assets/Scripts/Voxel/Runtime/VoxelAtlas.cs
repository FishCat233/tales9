using UnityEngine;

namespace Tales9.Voxel.Runtime
{
    public static class VoxelAtlas
    {
        public const int MaterialCount = 3;

        private static readonly Color[] MaterialColors =
        {
            new Color(0.30f, 0.62f, 0.25f),
            new Color(0.50f, 0.35f, 0.20f),
            new Color(0.60f, 0.60f, 0.60f)
        };

        public static Texture2D CreateTexture()
        {
            var tex = new Texture2D(MaterialCount, 1, TextureFormat.RGB24, false);
            tex.name = "VoxelAtlas";
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int i = 0; i < MaterialCount; i++)
            {
                tex.SetPixel(i, 0, MaterialColors[i]);
            }
            tex.Apply();
            return tex;
        }

        public static Rect GetUVRect(byte material)
        {
            int index = material - 1;
            float w = 1f / MaterialCount;
            float inset = 0.002f;
            return new Rect(index * w + inset, 0f, w - inset * 2f, 1f);
        }
    }
}