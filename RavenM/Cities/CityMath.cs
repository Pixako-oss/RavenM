using System;

namespace RavenM.Cities
{
    /// <summary>
    /// A position or direction. X is east, Y is up and Z is north.
    /// </summary>
    public struct V3
    {
        public float X, Y, Z;

        public V3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static V3 operator +(V3 a, V3 b) => new V3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static V3 operator -(V3 a, V3 b) => new V3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static V3 operator *(V3 a, float s) => new V3(a.X * s, a.Y * s, a.Z * s);

        public float Length => (float)Math.Sqrt(X * X + Y * Y + Z * Z);

        public V3 Normalized
        {
            get
            {
                float length = Length;
                return length < 1e-6f ? new V3(0f, 1f, 0f) : this * (1f / length);
            }
        }

        public static V3 Cross(V3 a, V3 b)
        {
            return new V3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
        }

        public static float Dot(V3 a, V3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

        public static V3 Lerp(V3 a, V3 b, float t) => a + (b - a) * t;
    }

    /// <summary>
    /// Everyone in a lobby builds the map on their own, so it has to come out the same everywhere. The functions of the
    /// system's math library can differ in the last digit between computers, so the maps only use these.
    /// </summary>
    public static class CityMath
    {
        public const float PI = 3.14159274f;

        /// <summary>
        /// The sine of an angle in degrees.
        /// </summary>
        public static float Sin(float degrees)
        {
            double turn = degrees / 360.0;
            turn -= Math.Floor(turn);
            double sign = 1.0;
            if (turn >= 0.5)
            {
                turn -= 0.5;
                sign = -1.0;
            }
            if (turn > 0.25)
                turn = 0.5 - turn;
            double x = turn * 2.0 * 3.14159265358979;
            double s = x * x;
            return (float)(sign * x * (1.0 - s / 6.0 * (1.0 - s / 20.0 * (1.0 - s / 42.0 * (1.0 - s / 72.0 * (1.0 - s / 110.0))))));
        }

        public static float Cos(float degrees) => Sin(degrees + 90f);

        public static float Clamp(float value, float min, float max) => value < min ? min : value > max ? max : value;

        public static float Lerp(float a, float b, float t) => a + (b - a) * t;

        /// <summary>
        /// 0 at `a`, 1 at `b`, and smooth in between.
        /// </summary>
        public static float Smooth(float a, float b, float value)
        {
            float t = Clamp((value - a) / (b - a), 0f, 1f);
            return t * t * (3f - 2f * t);
        }

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 974711);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        /// <summary>
        /// Smooth noise from 0 to 1.
        /// </summary>
        public static float Noise(float x, float y, int seed)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            float fx = x - ix, fy = y - iy;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            return Lerp(
                Lerp(Hash(ix, iy, seed), Hash(ix + 1, iy, seed), fx),
                Lerp(Hash(ix, iy + 1, seed), Hash(ix + 1, iy + 1, seed), fx), fy);
        }

        /// <summary>
        /// Noise with finer details, from 0 to 1.
        /// </summary>
        public static float Fractal(float x, float y, int seed, int octaves = 4)
        {
            float sum = 0f, weight = 0.5f, total = 0f;
            for (int i = 0; i < octaves; i++)
            {
                sum += weight * Noise(x, y, seed + i * 31);
                total += weight;
                weight *= 0.5f;
                x *= 2.03f;
                y *= 2.03f;
            }
            return sum / total;
        }

        /// <summary>
        /// The distance from a point to a line between two others, and how far along the line that is from 0 to 1.
        /// </summary>
        public static float DistanceToLine(float x, float z, float ax, float az, float bx, float bz, out float along)
        {
            float dx = bx - ax, dz = bz - az;
            float square = dx * dx + dz * dz;
            along = square < 1e-6f ? 0f : Clamp(((x - ax) * dx + (z - az) * dz) / square, 0f, 1f);
            float ox = x - (ax + dx * along), oz = z - (az + dz * along);
            return (float)Math.Sqrt(ox * ox + oz * oz);
        }
    }

    /// <summary>
    /// Random numbers that are the same on every computer.
    /// </summary>
    public class CityRandom
    {
        private uint state;

        public CityRandom(int seed)
        {
            state = (uint)seed * 2654435761u + 1u;
            if (state == 0)
                state = 1;
            for (int i = 0; i < 8; i++)
                Next();
        }

        private uint Next()
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return state;
        }

        /// <summary>
        /// From 0 up to 1.
        /// </summary>
        public float Value => (Next() >> 8) / 16777216f;

        public float Range(float min, float max) => min + (max - min) * Value;

        /// <summary>
        /// Never returns `max`.
        /// </summary>
        public int Range(int min, int max) => max <= min ? min : min + (int)((Next() >> 8) % (uint)(max - min));

        public bool Chance(float chance) => Value < chance;

        public T Pick<T>(params T[] options) => options[Range(0, options.Length)];
    }
}
