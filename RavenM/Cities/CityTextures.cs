using System;

namespace RavenM.Cities
{
    /// <summary>
    /// Draws the surfaces of a map, so that no pictures have to be shipped or downloaded.
    /// </summary>
    public static class CityTextures
    {
        public const int PALETTE_CELLS = 16;

        private struct Pixel
        {
            public float R, G, B;

            public Pixel(int color)
            {
                R = (color >> 16) & 255;
                G = (color >> 8) & 255;
                B = color & 255;
            }

            public static Pixel operator *(Pixel p, float s)
            {
                p.R *= s;
                p.G *= s;
                p.B *= s;
                return p;
            }

            public static Pixel Mix(Pixel a, Pixel b, float t)
            {
                a.R += (b.R - a.R) * t;
                a.G += (b.G - a.G) * t;
                a.B += (b.B - a.B) * t;
                return a;
            }
        }

        private static byte ToByte(float value) => (byte)CityMath.Clamp(value + 0.5f, 0f, 255f);

        public static int SizeOf(CityMaterial material) => material.Texture == CityTexture.Palette ? 64 : material.Texture == CityTexture.Asphalt || material.HasWindows ? 512 : 256;

        /// <summary>
        /// Four bytes for each pixel, starting at the bottom left corner.
        /// </summary>
        public static byte[] Draw(CityMap map, CityMaterial material)
        {
            int size = SizeOf(material);
            var data = new byte[size * size * 4];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Pixel pixel;
                    if (material.Texture == CityTexture.Palette)
                    {
                        int cell = y * PALETTE_CELLS / size * PALETTE_CELLS + x * PALETTE_CELLS / size;
                        pixel = new Pixel(cell < map.Palette.Count ? map.Palette[cell] : 0xFF00FF);
                    }
                    else
                    {
                        pixel = Shade(material, (x + 0.5f) / size, (y + 0.5f) / size);
                    }

                    int index = (y * size + x) * 4;
                    data[index] = ToByte(pixel.R);
                    data[index + 1] = ToByte(pixel.G);
                    data[index + 2] = ToByte(pixel.B);
                    // The game's ground is as shiny as this value.
                    data[index + 3] = 0;
                }
            }
            return data;
        }

        /// <summary>
        /// Noise that repeats without a seam, from 0 to 1.
        /// </summary>
        private static float Tiled(float u, float v, int cells, int seed)
        {
            float x = u * cells, y = v * cells;
            float a = CityMath.Noise(x, y, seed), b = CityMath.Noise(x - cells, y, seed);
            float c = CityMath.Noise(x, y - cells, seed), d = CityMath.Noise(x - cells, y - cells, seed);
            return CityMath.Lerp(CityMath.Lerp(a, b, u), CityMath.Lerp(c, d, u), v);
        }

        private static bool In(float value, float from, float to) => value >= from && value < to;

        private static Pixel Shade(CityMaterial material, float u, float v)
        {
            if (!material.HasWindows)
                return Surface(material, u, v);

            float x = u * 2f % 1f, y = v * 2f % 1f;
            if (In(x, 0.3f, 0.7f) && In(y, 0.28f, 0.78f))
            {
                if (!In(x, 0.325f, 0.675f) || !In(y, 0.3f, 0.76f) || In(x, 0.49f, 0.51f) || In(y, 0.58f, 0.6f))
                    return new Pixel(0xE4DFD2);
                int cell = (int)(u * 2f) + (int)(v * 2f) * 2;
                return new Pixel(0x3A4850) * (0.75f + 0.45f * CityMath.Smooth(0.2f, 0.9f, y - 0.35f * x + 0.12f * cell));
            }
            // The stones keep their size.
            return Surface(material, u * 3f % 1f, v * 3f % 1f);
        }

        private static Pixel Surface(CityMaterial material, float u, float v)
        {
            var main = new Pixel(material.Color);
            var accent = new Pixel(material.Accent);
            float fine = Tiled(u, v, 64, 3), rough = Tiled(u, v, 7, 5), spots = Tiled(u, v, 24, 9);
            float grain = 0.93f + 0.09f * fine + 0.05f * rough;

            switch (material.Texture)
            {
                case CityTexture.Windows:
                {
                    // Two windows on each of two floors.
                    float x = u * 2f % 1f, y = v * 2f % 1f;
                    int cell = (int)(u * 2f) + (int)(v * 2f) * 2;
                    if (In(x, 0.24f, 0.76f) && In(y, 0.26f, 0.8f))
                    {
                        if (!In(x, 0.28f, 0.72f) || !In(y, 0.3f, 0.77f) || In(x, 0.485f, 0.515f))
                            return Pixel.Mix(main, new Pixel(0xFFFFFF), 0.35f) * grain;
                        float shine = 0.75f + 0.45f * CityMath.Smooth(0.2f, 0.9f, y - 0.35f * x + 0.12f * cell);
                        return accent * shine;
                    }
                    if (In(y, 0.2f, 0.26f) && In(x, 0.21f, 0.79f))
                        return main * (0.8f * grain);
                    if (y < 0.035f)
                        return main * (0.84f * grain);
                    return main * grain;
                }
                case CityTexture.Haussmann:
                {
                    // Tall windows with iron balconies between pale stones.
                    float x = u * 2f % 1f, y = v * 2f % 1f;
                    if (In(x, 0.3f, 0.7f) && In(y, 0.08f, 0.84f))
                    {
                        if (In(y, 0.08f, 0.32f) && ((int)(x * 40f) % 2 == 0 || y > 0.3f))
                            return new Pixel(0x26282B);
                        if (!In(x, 0.34f, 0.66f) || y > 0.81f)
                            return Pixel.Mix(main, new Pixel(0xFFFFFF), 0.45f);
                        if (In(x, 0.49f, 0.51f) || In(y, 0.56f, 0.58f))
                            return new Pixel(0xE8E4DA);
                        return accent * (0.8f + 0.4f * y);
                    }
                    if (y < 0.05f)
                        return Pixel.Mix(main, new Pixel(0xFFFFFF), 0.3f) * grain;
                    if (y < 0.08f || In(y, 0.84f, 0.87f) && In(x, 0.26f, 0.74f))
                        return main * (0.76f * grain);
                    return main * ((y * 8f % 1f < 0.07f ? 0.92f : 1f) * grain);
                }
                case CityTexture.Glass:
                {
                    // Four panes on each of four floors.
                    float x = u * 4f % 1f, y = v * 4f % 1f;
                    int cell = (int)(u * 4f) * 7 + (int)(v * 4f) * 13;
                    if (x < 0.05f || y < 0.04f)
                        return accent * grain;
                    if (y < 0.22f)
                        return main * 0.7f;
                    return main * (0.86f + 0.09f * (cell % 4) + 0.12f * (y - 0.35f * x));
                }
                case CityTexture.Panels:
                    return u < 0.025f || v < 0.02f ? accent * grain : main * (0.8f + 0.16f * CityMath.Smooth(0.1f, 0.9f, v - 0.4f * u + 0.2f));
                case CityTexture.Shops:
                {
                    // One shop with a striped awning.
                    if (v > 0.86f)
                        return main * (0.8f * grain);
                    if (v > 0.66f)
                        return ((int)(u * 16f) % 2 == 0 ? accent : new Pixel(0xEFEBE0)) * (0.75f + (v - 0.66f) * 1.4f);
                    if (In(u, 0.05f, 0.54f) && v > 0.16f)
                        return new Pixel(0x31424C) * (0.8f + 0.5f * CityMath.Smooth(0f, 0.8f, v - u * 0.4f));
                    if (In(u, 0.6f, 0.97f))
                        return In(u, 0.64f, 0.93f) && In(v, 0.2f, 0.6f) ? new Pixel(0x2A3840) : accent * 0.6f;
                    return main * (0.9f * grain);
                }
                case CityTexture.Brick:
                {
                    // 8 rows of 4 bricks.
                    float y = v * 16f, x = u * 8f + ((int)y % 2) * 0.5f;
                    if (x % 1f < 0.05f || y % 1f < 0.1f)
                        return accent * grain;
                    float tone = CityMath.Noise((int)x % 8 * 3.7f, (int)y * 5.3f, 4);
                    return main * ((0.8f + 0.35f * tone) * grain);
                }
                case CityTexture.Stone:
                {
                    float y = v * 6f, x = u * 4f + ((int)y % 2) * 0.5f;
                    if (x % 1f < 0.025f || y % 1f < 0.04f)
                        return main * 0.72f;
                    float tone = CityMath.Noise((int)x % 4 * 3.7f, (int)y * 5.3f, 8);
                    return main * ((0.88f + 0.18f * tone) * grain);
                }
                case CityTexture.Corrugated:
                    return main * (0.84f + 0.16f * CityMath.Sin(u * 360f * 12f)) * (0.92f + 0.1f * rough);
                case CityTexture.RoofTiles:
                {
                    float y = v * 8f, x = u * 8f;
                    float curve = CityMath.Sin(x % 1f * 180f);
                    return main * ((0.66f + 0.3f * curve) * (y % 1f < 0.12f ? 0.75f : 1f) * (0.9f + 0.2f * CityMath.Noise((int)x % 8 * 2.3f, (int)y * 4.1f, 2)));
                }
                case CityTexture.Concrete:
                    if (u < 0.008f || v < 0.008f)
                        return main * 0.8f;
                    return main * (grain - 0.06f * CityMath.Smooth(0.55f, 0.8f, spots));
                case CityTexture.Asphalt:
                {
                    // Small stones, worn patches and some cracks
                    float grit = Tiled(u, v, 170, 12), crack = Math.Abs(Tiled(u, v, 9, 21) + 0.25f * Tiled(u, v, 40, 22) - 0.62f), where = Tiled(u, v, 4, 23);
                    float shade = 0.82f + 0.2f * grit + 0.12f * fine + 0.12f * (rough - 0.5f) + 0.08f * (spots - 0.5f);
                    if (crack < 0.006f && where > 0.56f)
                        shade *= 0.68f;
                    return main * shade;
                }
                case CityTexture.Cobbles:
                {
                    float y = v * 16f, x = u * 12f + (int)y % 2 * 0.5f, dx = x % 1f, dy = y % 1f;
                    float tone = CityMath.Noise((int)x % 12 * 3.7f, (int)y * 5.3f, 14);
                    float round = Math.Min(Math.Min(dx, 1f - dx) * 1.3f, Math.Min(dy, 1f - dy));
                    return main * ((0.55f + 0.45f * CityMath.Smooth(0.02f, 0.2f, round)) * (0.82f + 0.34f * tone) * grain);
                }
                case CityTexture.Paving:
                {
                    // Slabs in rows, with stains
                    float y = v * 8f, x = u * 6f + (int)y % 2 * 0.5f;
                    float tone = CityMath.Noise((int)x % 6 * 2.7f, (int)y * 3.9f, 6);
                    float stain = 1f - 0.1f * CityMath.Smooth(0.5f, 0.8f, rough);
                    return main * ((x % 1f < 0.025f || y % 1f < 0.035f ? 0.78f : 0.9f + 0.15f * tone) * grain * stain);
                }
                case CityTexture.Planks:
                {
                    float y = v * 8f;
                    float tone = CityMath.Noise((int)y * 5.1f, 0.5f, 6);
                    return main * ((y % 1f < 0.07f ? 0.6f : 0.85f + 0.25f * tone) * (0.94f + 0.1f * Tiled(u, v, 16, 2)));
                }
                case CityTexture.Grass:
                case CityTexture.Dirt:
                case CityTexture.Rock:
                case CityTexture.Sand:
                case CityTexture.Snow:
                {
                    float patches = CityMath.Smooth(0.35f, 0.75f, 0.6f * spots + 0.4f * rough);
                    float contrast = material.Texture == CityTexture.Snow || material.Texture == CityTexture.Sand ? 0.08f : 0.24f;
                    return Pixel.Mix(main, accent, patches * 0.6f) * (1f - contrast / 2f + contrast * fine);
                }
                case CityTexture.Leaves:
                    return Foliage(main, accent, u, v, 11, 0.075f, 0.042f);
                case CityTexture.Needles:
                    return Foliage(main, accent, u, v, 16, 0.085f, 0.014f);
                case CityTexture.Bark:
                {
                    // Cracks that go up
                    float crack = Tiled(u, v * 0.999f, 22, 4) * 0.55f + Streaks(u, v) * 0.45f;
                    return Pixel.Mix(accent, main, CityMath.Smooth(0.3f, 0.55f, crack)) * (0.9f + 0.16f * fine);
                }
                case CityTexture.Birch:
                {
                    int row = (int)(v * 14f);
                    float from = CityMath.Noise(row * 3.7f, 0.5f, 8), length = 0.1f + 0.35f * CityMath.Noise(row * 5.3f, 2.5f, 8), along = (u - from + 1f) % 1f;
                    bool marked = along < length && Math.Abs(v * 14f % 1f - 0.5f) < 0.24f * CityMath.Sin(along / length * 180f);
                    return marked ? accent : main * (0.92f + 0.1f * fine);
                }
                default:
                    return main * grain;
            }
        }

        private static float Streaks(float u, float v)
        {
            float a = CityMath.Noise(u * 30f, v * 4f, 12), b = CityMath.Noise(u * 30f - 30f, v * 4f, 12), c = CityMath.Noise(u * 30f, v * 4f - 4f, 12), d = CityMath.Noise(u * 30f - 30f, v * 4f - 4f, 12);
            return CityMath.Lerp(CityMath.Lerp(a, b, u), CityMath.Lerp(c, d, u), v);
        }

        /// <summary>
        /// Small leaves on top of each other. The lower ones are darker.
        /// </summary>
        private static Pixel Foliage(Pixel main, Pixel accent, float u, float v, int cells, float length, float width)
        {
            float best = -1f, light = 0f, tone = 0f;
            int column = (int)(u * cells), row = (int)(v * cells);
            for (int y = row - 1; y <= row + 1; y++)
            {
                for (int x = column - 1; x <= column + 1; x++)
                {
                    // The same leaves on the other side, so that it repeats
                    int cellX = (x + cells) % cells, cellY = (y + cells) % cells;
                    for (int leaf = 0; leaf < 2; leaf++)
                    {
                        float Any(int what) => Hash(cellX + leaf * 57, cellY, what);
                        float depth = Any(1);
                        if (depth <= best)
                            continue;
                        float turn = Any(2) * 360f, dx = u - (x + Any(3)) / cells, dy = v - (y + Any(4)) / cells;
                        float along = (dx * CityMath.Cos(turn) + dy * CityMath.Sin(turn)) / length, across = (dy * CityMath.Cos(turn) - dx * CityMath.Sin(turn)) / width;
                        if (Math.Abs(along) >= 1f || Math.Abs(across) >= (1f - along * along) * (1f - 0.3f * along))
                            continue;
                        best = depth;
                        tone = Any(5);
                        light = (Math.Abs(across) < 0.09f ? 1.14f : 1f) * (across > 0f ? 1.06f : 0.95f);
                    }
                }
            }
            if (best < 0f)
                return main * 0.5f;
            return Pixel.Mix(main, accent, tone * 0.55f) * (light * (0.66f + 0.38f * best));
        }

        /// <summary>
        /// A number from 0 to 1 without any pattern.
        /// </summary>
        private static float Hash(int x, int y, int seed)
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1274126177);
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xFFFF) / 65536f;
        }
    }
}
