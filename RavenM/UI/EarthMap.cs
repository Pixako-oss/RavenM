using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using RavenM.Conquest;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// The picture of the Earth board. The land of a city is painted in the color of the team that holds it.
    /// </summary>
    public class EarthMap
    {
        private const int TINT = 165; // of 256
        public static readonly Color32[] TEAMS = { new Color32(42, 88, 200, 255), new Color32(196, 48, 40, 255) };

        /// <summary>
        /// One row of pixels that belong to the same city.
        /// </summary>
        private struct Run
        {
            public int Start;
            public int Length;
        }

        private readonly Texture2D texture;
        private readonly Color32[] original;
        private readonly Color32[] pixels;
        private readonly List<Run>[] lands = new List<Run>[EarthBoard.Cities.Length];
        private readonly int[] shownOwners = new int[EarthBoard.Cities.Length];

        public EarthMap()
        {
            texture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.LoadImage(ReadResource("earth.jpg"));
            original = texture.GetPixels32();
            pixels = (Color32[])original.Clone();
            // A JPG is loaded without transparency, but the pixels have to be written in a format that allows it.
            texture.Resize(EarthBoard.COLUMNS, EarthBoard.ROWS, TextureFormat.RGBA32, false);

            ReadLands(ReadResource("earth.regions"));
            for (int i = 0; i < shownOwners.Length; i++)
                shownOwners[i] = -1;
            Upload();
        }

        public static byte[] ReadResource(string name)
        {
            using var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("RavenM.assets." + name);
            using var memory = new MemoryStream();
            resource.CopyTo(memory);
            return memory.ToArray();
        }

        private void ReadLands(byte[] data)
        {
            for (int i = 0; i < lands.Length; i++)
                lands[i] = new List<Run>();
            if (original.Length != EarthBoard.COLUMNS * EarthBoard.ROWS)
                throw new InvalidDataException("The files of the Earth map don't fit together.");
            ReadRegions(data, (city, start, length) => lands[city].Add(new Run { Start = start, Length = length }));
        }

        /// <param name="add">Gets the city, the first pixel, and the number of pixels for each piece of a row</param>
        public static void ReadRegions(byte[] data, Action<int, int, int> add)
        {
            int columns = data[0] | data[1] << 8, rows = data[2] | data[3] << 8;
            if (columns != EarthBoard.COLUMNS || rows != EarthBoard.ROWS)
                throw new InvalidDataException("The files of the Earth map don't fit together.");

            int index = 4, position = 0;
            while (index < data.Length)
            {
                byte city = data[index++];
                int length = 0, shift = 0;
                byte part;
                do
                {
                    part = data[index++];
                    length |= (part & 127) << shift;
                    shift += 7;
                }
                while (part > 127);

                int end = position + length;
                while (position < end)
                {
                    int row = position / columns, column = position % columns;
                    int count = Math.Min(columns - column, end - position);
                    // Unity starts at the bottom.
                    if (city != ConquestLandscape.SEA)
                        add(city, (rows - 1 - row) * columns + column, count);
                    position += count;
                }
            }
        }

        /// <summary>
        /// Only the land that has changed its owner is painted again.
        /// </summary>
        public Texture2D GetTexture(IList<ConquestPoint> points) => GetTexture(points, x => x.City, x => x.Owner);

        /// <param name="getCity">The id of the city</param>
        /// <param name="getOwner">The team that holds it, or -1</param>
        public Texture2D GetTexture<T>(IList<T> points, Func<T, string> getCity, Func<T, int> getOwner)
        {
            bool hasChanged = false;
            foreach (var point in points)
            {
                string id = getCity(point);
                int owner = getOwner(point);
                int city = Array.FindIndex(EarthBoard.Cities, x => x.Id == id);
                if (city == -1 || shownOwners[city] == owner)
                    continue;
                shownOwners[city] = owner;
                Paint(lands[city], owner);
                hasChanged = true;
            }
            if (hasChanged)
                Upload();
            return texture;
        }

        private void Paint(List<Run> land, int owner)
        {
            foreach (var run in land)
            {
                if (owner == -1)
                {
                    Array.Copy(original, run.Start, pixels, run.Start, run.Length);
                    continue;
                }

                var team = TEAMS[owner];
                for (int i = run.Start; i < run.Start + run.Length; i++)
                {
                    var color = original[i];
                    // Rivers and borders stay visible in the color of the team.
                    int light = (color.r * 2 + color.g * 5 + color.b) >> 3;
                    int strength = 90 + light;
                    pixels[i] = new Color32(
                        Mix((color.r + light * 2) / 3, team.r * strength >> 8),
                        Mix((color.g + light * 2) / 3, team.g * strength >> 8),
                        Mix((color.b + light * 2) / 3, team.b * strength >> 8), 255);
                }
            }
        }

        public static byte Mix(int from, int to)
        {
            return (byte)Math.Min(255, (from * (256 - TINT) + to * TINT) >> 8);
        }

        private void Upload()
        {
            texture.SetPixels32(pixels);
            texture.Apply(false);
        }
    }
}
