using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Strategy;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// The signs of the divisions on the strategy map, like on a military map.
    /// </summary>
    public class UnitSymbols
    {
        private const int WIDTH = 60;
        private const int HEIGHT = 36;

        private readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();

        public Texture2D Get(DivisionDesign design)
        {
            string kind = design.IsNaval ? "naval"
                : design.IsAir ? "plane"
                : design.Vehicles.Any(x => x.Kind.EndsWith("Helicopter")) ? "air"
                : design.Vehicles.Any(x => x.Kind == "mobile_artillery") ? "artillery"
                : design.Vehicles.Any(x => x.Kind == "Tank" || x.Kind == "Apc") ? "armor"
                : design.Vehicles.Count > 0 ? "motorized" : "infantry";
            if (!textures.TryGetValue(kind, out var texture) || texture == null)
                textures[kind] = texture = Create(kind);
            return texture;
        }

        private static Texture2D Create(string kind)
        {
            var pixels = new Color32[WIDTH * HEIGHT];
            for (int y = 0; y < HEIGHT; y++)
            {
                for (int x = 0; x < WIDTH; x++)
                {
                    // Several samples for each pixel, for smooth edges.
                    int hits = 0;
                    for (int i = 0; i < 9; i++)
                    {
                        if (IsInk(kind, x + (i % 3 + 0.5f) / 3f - WIDTH / 2f, y + (i / 3 + 0.5f) / 3f - HEIGHT / 2f))
                            hits++;
                    }
                    pixels[y * WIDTH + x] = new Color32(255, 255, 255, (byte)(hits * 255 / 9));
                }
            }
            var texture = new Texture2D(WIDTH, HEIGHT, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }

        /// <param name="x">From the center to the right</param>
        /// <param name="y">From the center up</param>
        private static bool IsInk(string kind, float x, float y)
        {
            const float right = WIDTH / 2f - 2f, top = HEIGHT / 2f - 2f, line = 1.5f;
            if (Math.Abs(x) > right || Math.Abs(y) > top)
                return false;
            if (Math.Abs(x) > right - 2.5f || Math.Abs(y) > top - 2.5f)
                return true;

            bool IsCross() => Math.Abs(Math.Abs(x) * top - Math.Abs(y) * right) / Math.Sqrt(top * top + right * right) < line;
            bool IsCircle(float cx, float cy, float rx, float ry, float width)
            {
                double distance = Math.Sqrt((x - cx) * (x - cx) / (rx * rx) + (y - cy) * (y - cy) / (ry * ry));
                return Math.Abs(distance - 1) * Math.Min(rx, ry) < width;
            }
            switch (kind)
            {
                case "infantry":
                    return IsCross();
                case "motorized":
                    return IsCross() || IsCircle(0f, 0f, 1f, 1f, 3f) || Math.Abs(x) < line;
                case "armor":
                    return IsCircle(0f, 0f, 19f, 8.5f, line);
                case "artillery":
                    return IsCircle(0f, 0f, 19f, 8.5f, line) || x * x + y * y < 14f;
                case "air":
                    // Two blades.
                    return Math.Abs(x) < 20f && Math.Abs(y) < 1f + Math.Abs(x) * 0.4f && Math.Abs(y) > Math.Abs(x) * 0.4f - 2f
                        || Math.Abs(Math.Abs(x) - 20f) < line && Math.Abs(y) < 8f;
                case "plane":
                    // From above: the body, the wings and the tail.
                    return Math.Abs(y) < 2.2f && x > -17f && x < 19f - Math.Abs(y)
                        || Math.Abs(y) < 12f && x < 7f - Math.Abs(y) * 0.8f && x > -2f - Math.Abs(y) * 0.45f
                        || Math.Abs(y) < 6f && x < -11f - Math.Abs(y) * 0.6f && x > -16f - Math.Abs(y) * 0.3f;
                default:
                    // An anchor.
                    return Math.Abs(x) < line && y < 7f && y > -11f || Math.Abs(y - 4f) < line && Math.Abs(x) < 6f
                        || IsCircle(0f, 9f, 2.5f, 2.5f, 1.2f) || y < -2f && IsCircle(0f, -2f, 11f, 9f, line);
            }
        }
    }
}
