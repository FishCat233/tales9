using NUnit.Framework;

namespace Tales9.Voxel.Tests
{
    public class NoiseTests
    {
        [Test]
        public void Value2D_IsDeterministic()
        {
            float a = Noise.Value2D(123, 4.5f, -3.25f);
            float b = Noise.Value2D(123, 4.5f, -3.25f);
            Assert.That(a, Is.EqualTo(b).Within(1e-6f));
        }

        [Test]
        public void Value2D_DifferentSeedDiffers()
        {
            float a = Noise.Value2D(123, 4.5f, -3.25f);
            float b = Noise.Value2D(456, 4.5f, -3.25f);
            Assert.That(a, Is.Not.EqualTo(b).Within(1e-6f));
        }

        [Test]
        public void Value2D_StaysInUnitRange()
        {
            for (int i = 0; i < 100; i++)
            {
                float x = i * 0.73f - 5f;
                float y = i * 1.17f - 11f;
                float v = Noise.Value2D(7, x, y);
                Assert.That(v, Is.GreaterThanOrEqualTo(0f).And.LessThanOrEqualTo(1f));
            }
        }

        [Test]
        public void Fbm2D_IsDeterministic()
        {
            float a = Noise.Fbm2D(99, 10f, 20f, 4, 2f, 0.5f);
            float b = Noise.Fbm2D(99, 10f, 20f, 4, 2f, 0.5f);
            Assert.That(a, Is.EqualTo(b).Within(1e-6f));
        }

        [Test]
        public void Fbm2D_StaysInUnitRange()
        {
            for (int i = 0; i < 100; i++)
            {
                float v = Noise.Fbm2D(7, i * 0.37f, i * 0.91f, 4, 2f, 0.5f);
                Assert.That(v, Is.GreaterThanOrEqualTo(0f).And.LessThanOrEqualTo(1f));
            }
        }
    }
}