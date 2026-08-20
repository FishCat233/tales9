using UnityEngine;

namespace Tales9.Voxel.Runtime
{
    public static class VoxelAtlas
    {
        public const int MaterialCount = 5;

        public const int ShadeCount = 4;

        public const byte ShadeTop = 0;
        public const byte ShadeSideBright = 1;
        public const byte ShadeSideDim = 2;
        public const byte ShadeBottom = 3;

        private static readonly float[] ShadeValues = { 1.00f, 0.80f, 0.63f, 0.42f };

        private static readonly Color[] MaterialColors =
        {
            new Color(0.30f, 0.62f, 0.25f),
            new Color(0.50f, 0.35f, 0.20f),
            new Color(0.60f, 0.60f, 0.60f),
            new Color(0.20f, 0.40f, 0.75f),
            new Color(0.92f, 0.86f, 0.60f)
        };

        public static Texture2D CreateTexture()
        {
            var tex = new Texture2D(MaterialCount, ShadeCount, TextureFormat.RGB24, false);
            tex.name = "VoxelAtlas";
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int m = 0; m < MaterialCount; m++)
            {
                Color baseColor = MaterialColors[m];
                for (int s = 0; s < ShadeCount; s++)
                {
                    tex.SetPixel(m, s, baseColor * ShadeValues[s]);
                }
            }
            tex.Apply();
            return tex;
        }

        public static byte FaceShade(int axis, bool plusDir)
        {
            if (axis == 1)
            {
                return plusDir ? ShadeTop : ShadeBottom;
            }
            return axis == 0 ? ShadeSideBright : ShadeSideDim;
        }

        public static Rect GetUVRect(byte material, byte shade)
        {
            int index = material - 1;
            float w = 1f / MaterialCount;
            float h = 1f / ShadeCount;
            float inset = 0.002f;
            return new Rect(index * w + inset, shade * h + inset, w - inset * 2f, h - inset * 2f);
        }
    }
}