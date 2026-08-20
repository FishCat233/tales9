namespace Tales9.Voxel
{
    public static class Noise
    {
        private static int Hash(int seed, int x, int y)
        {
            uint h = (uint)seed * 0x9E3779B9u;
            h ^= (uint)x * 0x85EBCA6Bu;
            h ^= (uint)y * 0xC2B2AE35u;
            h ^= h >> 16;
            h *= 0x85EBCA6Bu;
            h ^= h >> 13;
            h *= 0xC2B2AE35u;
            h ^= h >> 16;
            return (int)(h & 0x7FFFFFFF);
        }

        public static float Value2D(int seed, float x, float y)
        {
            int x0 = Floor(x);
            int y0 = Floor(y);
            float tx = x - x0;
            float ty = y - y0;
            float u = Smooth(tx);
            float v = Smooth(ty);

            int a = Hash(seed, x0, y0);
            int b = Hash(seed, x0 + 1, y0);
            int c = Hash(seed, x0, y0 + 1);
            int d = Hash(seed, x0 + 1, y0 + 1);

            float fa = a * (1f / 0x7FFFFFFF);
            float fb = b * (1f / 0x7FFFFFFF);
            float fc = c * (1f / 0x7FFFFFFF);
            float fd = d * (1f / 0x7FFFFFFF);

            return Lerp(Lerp(fa, fb, u), Lerp(fc, fd, u), v);
        }

        public static float Fbm2D(int seed, float x, float y, int octaves, float lacunarity, float gain)
        {
            float amp = 1f;
            float freq = 1f;
            float sum = 0f;
            float norm = 0f;
            int s = seed;
            for (int i = 0; i < octaves; i++)
            {
                sum += amp * Value2D(s, x * freq, y * freq);
                norm += amp;
                amp *= gain;
                freq *= lacunarity;
                s = Hash(s, 1, 0);
            }
            return sum / norm;
        }

        private static int Floor(float f)
        {
            int i = (int)f;
            return f < i ? i - 1 : i;
        }

        private static float Smooth(float t)
        {
            return t * t * (3f - 2f * t);
        }

        private static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * t;
        }
    }
}