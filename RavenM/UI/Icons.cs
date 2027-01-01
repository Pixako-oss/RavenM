using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using RavenM.Strategy;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// A part of a texture.
    /// </summary>
    public class Picture
    {
        public readonly Texture Texture;
        private readonly Rect coordinates;
        private readonly float aspect;

        public Picture(Texture texture) : this(texture, new Rect(0f, 0f, texture.width, texture.height))
        {
        }

        /// <param name="area">In pixels, from the bottom left</param>
        public Picture(Texture texture, Rect area)
        {
            Texture = texture;
            coordinates = new Rect(area.x / texture.width, area.y / texture.height, area.width / texture.width, area.height / texture.height);
            aspect = area.width / area.height;
        }

        /// <summary>
        /// Draw it as large as it fits, without changing its shape.
        /// </summary>
        public void Draw(Rect rect, Color color)
        {
            if (Texture == null)
                return;
            float width = Mathf.Min(rect.width, rect.height * aspect);
            float height = width / aspect;
            var area = new Rect(rect.x + (rect.width - width) / 2f, rect.y + (rect.height - height) / 2f, width, height);
            var previous = GUI.color;
            GUI.color = color;
            GUI.DrawTextureWithTexCoords(MenuGui.ToPixels(area), Texture, coordinates);
            GUI.color = previous;
        }
    }

    /// <summary>
    /// Simple drawings of soldiers, weapons and vehicles. They are shown where the pictures of the game would be too small, and
    /// where it has none.
    /// </summary>
    public static class Icons
    {
        private const int SCALE = 2;
        private const int SAMPLES = 3;
        private const int HEIGHT = 50;

        // Each part is P for a shape with corners, or C for a circle with its radius. A minus cuts it out of the parts before it.
        // All are 50 high and looked at from the left side, with the zero at the top left.
        private static readonly Dictionary<string, string> SHAPES = new Dictionary<string, string>
        {
            { "soldier", "C 25,9,7;P 14,19 36,19 40,35 35,35 33,27 33,49 26,49 25,37 24,49 17,49 17,27 15,35 10,35" },

            // Places on the map.
            { "oil", "P 25,2 38,26 12,26;C 25,32,14.5" },
            { "strait", "C 25,8,7;-C 25,8,3.5;P 22.5,12 27.5,12 27.5,46 22.5,46;P 13,18 37,18 37,23 13,23;P 4,28 12,30 16,38 25,42 34,38 38,30 46,28 42,42 25,50 8,42" },

            // What a soldier does.
            { "rifleman", "P 25,6 45,24 45,34 25,16 5,34 5,24;P 25,22 45,40 45,49 25,32 5,49 5,40" },
            { "gunner", "P 6,46 6,18 10,8 14,18 14,46;P 21,46 21,18 25,8 29,18 29,46;P 36,46 36,18 40,8 44,18 44,46;-P 4,37 46,37 46,39 4,39" },
            { "marksman", "C 25,25,18;-C 25,25,13;P 23,2 27,2 27,20 23,20;P 23,30 27,30 27,48 23,48;P 2,23 20,23 20,27 2,27;P 30,23 48,23 48,27 30,27" },
            { "rocketeer", "P 25,1 31,10 31,34 39,42 39,48 30,43 20,43 11,48 11,42 19,34 19,10;-C 25,15,3" },
            { "medic", "P 18,5 32,5 32,18 45,18 45,32 32,32 32,45 18,45 18,32 5,32 5,18 18,18" },
            { "engineer", "P 20,20 26,14 44,34 44,41 38,44 32,42;C 16,14,12;-P 0,8 12,2 21,13 16,18 5,16;-C 38,38,2.5" },
            { "supplier", "P 4,17 46,17 46,44 4,44;P 16,17 16,8 34,8 34,17 30,17 30,12 20,12 20,17;-P 4,24 46,24 46,26 4,26;-P 22,24 28,24 28,32 22,32" },
            { "scout", "P 2,25 13,15 25,11 37,15 48,25 37,35 25,39 13,35;-C 25,25,10;C 25,25,5" },

            // Weapons.
            { "ASSAULT", "P 2,20 22,17 24,20 24,28 14,28 3,35;P 22,15 62,15 62,26 22,26;P 62,18 97,18 97,21 62,21;P 62,16 80,16 80,24 62,24;P 88,13 91,13 91,19 88,19;P 30,26 37,26 34,38 27,38;P 44,26 54,26 59,41 50,43;P 32,11 54,11 54,13 32,13" },
            { "CLOSE QUARTERS", "P 4,19 20,19 20,22 8,22 8,31 4,31;P 20,14 68,14 68,27 20,27;P 68,18 82,18 82,22 68,22;P 28,27 36,27 34,40 27,40;P 46,27 54,27 54,46 46,46;P 60,27 65,27 65,35 60,35" },
            { "SUPPORT", "P 1,19 20,17 20,29 1,34;P 20,14 60,14 60,27 20,27;P 60,17 98,17 98,21 60,21;P 60,14 78,14 78,24 60,24;P 27,27 34,27 31,38 24,38;P 38,27 57,27 57,42 38,42;P 84,21 87,21 92,43 89,43;P 82,21 85,21 79,43 76,43;P 34,8 50,8 50,11 37,11 37,14 34,14" },
            { "MARKSMAN", "P 1,22 24,19 30,22 24,29 14,29 3,36;P 24,18 66,18 66,26 24,26;P 66,19 98,19 98,22 66,22;P 30,7 36,9 48,9 54,7 54,15 48,13 36,13 30,15;P 37,13 39,13 39,18 37,18;P 46,13 48,13 48,18 46,18;P 44,26 53,26 54,34 45,34;P 72,22 74,22 69,40 67,40" },
            { "STEALTH", "P 2,20 20,18 20,27 3,33;P 20,15 52,15 52,26 20,26;P 52,14 94,14 94,24 52,24;P 27,26 34,26 31,38 24,38;P 40,26 48,26 51,40 43,41;-P 58,16 90,16 90,17 58,17" },
            { "HANDGUNS", "P 22,11 78,11 78,22 54,22 50,31 42,31 39,45 24,45 29,24 22,22;-P 44,23 51,23 48,28 43,28;P 72,8 75,8 75,11 72,11" },
            { "PDW", "P 20,13 74,13 74,26 20,26;P 74,17 86,17 86,21 74,21;P 38,26 50,26 47,47 36,47;P 58,26 64,26 63,36 58,36;P 10,16 20,16 20,19 13,19 13,28 10,28" },
            { "GRENADES", "C 50,31,16;P 44,8 56,8 56,17 44,17;P 56,8 66,12 70,27 67,28 62,15 56,12;C 39,9,6;-C 39,9,3.5;-P 33,30 67,30 67,31.5 33,31.5;-P 49,16 51,16 51,47 49,47" },
            { "ResupplyHealth", "P 22,15 78,15 78,46 22,46;P 38,15 38,6 62,6 62,15 58,15 58,10 42,10 42,15;-P 46,19 54,19 54,26 61,26 61,34 54,34 54,41 46,41 46,34 39,34 39,26 46,26" },
            { "ResupplyAmmo", "P 20,18 80,18 80,46 20,46;P 30,16 30,8 33,3 36,8 36,16;P 42,16 42,8 45,3 48,8 48,16;P 54,16 54,8 57,3 60,8 60,16;P 66,16 66,8 69,3 72,8 72,16;-P 20,24 80,24 80,26 20,26" },
            { "Repair", "P 30,20 36,14 74,39 76,45 70,48 64,46;C 26,13,11;-P 10,8 23,1 32,12 27,18 15,15;-C 70,43,2" },
            { "EQUIPMENT", "P 20,14 80,14 80,45 20,45;P 40,14 40,6 60,6 60,14 56,14 56,10 44,10 44,14;-P 20,26 80,26 80,28 20,28;-P 46,24 54,24 54,33 46,33" },
            { "ANTI ARMOR", "P 4,16 72,16 72,26 4,26;P 1,13 6,13 6,29 1,29;P 72,13 84,13 97,21 84,29 72,29;P 32,26 38,26 36,38 30,38;P 50,26 56,26 54,36 48,36;P 40,8 50,8 50,16 40,16" },

            // Vehicles.
            { "Quad", "C 27,37,10;-C 27,37,4;C 73,37,10;-C 73,37,4;P 14,24 46,20 54,26 62,18 84,24 86,28 64,28 58,38 42,38 36,28 14,28;P 62,19 58,10 50,9 50,7 60,7 66,18" },
            { "Jeep", "P 6,22 36,22 42,22 62,22 92,25 94,38 6,38;P 34,22 34,8 56,8 66,22 62,22 54,11 37,11 37,22;C 24,39,9;C 76,39,9;-C 24,39,4;-C 76,39,4" },
            { "JeepMachineGun", "P 6,24 62,24 92,27 94,38 6,38;P 52,24 58,13 61,13 66,24;C 24,39,9;C 76,39,9;-C 24,39,4;-C 76,39,4;P 30,24 30,13 34,13 34,24;P 22,7 46,7 46,13 22,13;P 46,9 72,9 72,11 46,11" },
            { "Apc", "P 4,20 14,13 72,13 94,25 94,35 6,35;P 34,13 37,6 54,6 57,13;P 54,8 80,8 80,10 54,10;C 18,38,8;C 39,38,8;C 61,38,8;C 82,38,8;-C 18,38,3;-C 39,38,3;-C 61,38,3;-C 82,38,3" },
            { "Tank", "P 4,23 90,23 96,29 90,33 4,33;P 22,22 26,10 56,10 64,16 64,22;P 62,13 99,13 99,17 62,17;P 34,10 34,7 46,7 46,10;P 6,32 94,32 84,46 16,46;-C 20,39,4;-C 35,39,4;-C 50,39,4;-C 65,39,4;-C 80,39,4" },
            { "TransportHelicopter", "P 10,4 96,4 96,6 10,6;P 52,6 55,6 55,12 52,12;P 40,11 76,11 90,22 92,32 84,37 42,37 30,24 6,18 6,15 36,16;P 2,6 8,8 10,20 5,20;-P 76,15 86,23 74,23;-P 46,17 53,17 53,24 46,24;-P 60,17 67,17 67,24 60,24;P 44,42 86,42 86,44 44,44;P 50,37 52,37 52,42 50,42;P 76,37 78,37 78,42 76,42" },
            { "AttackHelicopter", "P 12,5 94,5 94,7 12,7;P 52,7 55,7 55,13 52,13;P 42,12 62,12 72,18 92,27 94,33 80,35 46,33 34,24 6,19 6,16 38,18;P 2,7 7,8 11,21 5,21;-P 68,19 84,27 70,26;P 46,28 66,28 66,31 46,31;P 48,31 72,31 72,37 48,37;P 84,35 87,35 87,38 96,38 96,40 84,40" },
            { "mobile_artillery", "P 4,30 88,30 96,36 90,39 4,39;P 10,18 46,16 50,30 8,30;P 46,19 98,3 99,7 50,25;P 94,2 100,0 100,7 96,8;P 6,38 90,38 82,48 14,48;-C 18,43,3.5;-C 32,43,3.5;-C 46,43,3.5;-C 60,43,3.5;-C 74,43,3.5" },
            { "landing_craft", "P 4,26 74,26 92,12 97,14 88,40 10,40;P 6,26 6,10 24,10 24,26;-P 10,14 20,14 20,19 10,19;P 13,10 13,3 15,3 15,10;P 2,44 92,44 92,46 2,46" },
            { "destroyer", "P 2,30 78,30 99,25 90,42 6,42;P 24,30 24,22 62,22 66,30;P 38,22 40,13 54,13 58,22;-P 43,15 53,15 54,18 42,18;P 46,13 46,2 48,2 48,13;P 40,6 54,6 54,8 40,8;P 28,22 29,15 35,15 36,22;P 70,30 71,24 80,24 81,29;P 80,25 92,21 92,23 80,27;P 10,30 11,25 18,25 19,30;P 0,26 11,26 11,28 0,28;P 2,45 94,45 94,47 2,47" },
            { "cruiser", "P 1,30 80,30 99,24 91,42 5,42;P 12,30 12,24 34,24 34,30;P 40,30 40,24 66,24 68,30;P 50,24 51,18 62,18 64,24;P 52,18 54,11 60,11 62,18;-P 53,19 62,19 63,21 53,21;P 48,18 48,3 50,3 50,18;P 43,24 44,14 49,14 49,24;P 26,24 27,15 32,15 32,24;P 15,24 16,19 23,19 24,24;P 3,20 16,21 16,23 3,22;P 69,30 69,22 76,22 79,30;P 76,23 90,20 90,22 77,26;P 80,30 81,25 87,25 89,29;P 88,26 99,22 99,24 88,28;P 2,45 94,45 94,47 2,47" },
            { "battleship", "P 0,29 80,29 100,23 92,43 5,43;P 26,29 26,23 62,23 62,29;P 32,23 32,18 60,18 60,23;P 50,18 51,11 60,11 60,18;P 52,11 53,5 59,5 59,11;P 49,5 63,5 63,7 49,7;-P 52,13 59,13 59,15 52,15;P 55,5 55,0 57,0 57,5;P 42,18 43,8 48,8 48,18;P 34,18 35,8 40,8 40,18;P 14,29 15,22 24,22 25,29;P 0,21 16,23 16,26 0,24;P 64,29 64,19 74,19 76,26 76,29;P 73,20 90,16 90,19 74,23;P 78,29 79,23 87,23 89,28;P 86,24 100,20 100,23 87,27;P 2,45 94,45 94,47 2,47" },
            { "convoy_ship", "P 2,30 80,30 99,24 91,42 6,42;P 8,30 8,16 30,16 30,30;P 12,16 12,8 28,8 28,16;-P 16,10 26,10 26,13 16,13;P 5,22 5,12 10,12 10,22;P 34,29 34,23 46,23 46,29;P 34,22 34,16 46,16 46,22;P 50,30 50,6 52,6 52,30;P 51,9 64,18 63,20 51,12;P 56,29 56,23 68,23 68,29;P 70,29 70,23 79,23 79,29;P 2,45 94,45 94,47 2,47" },
            { "aircraft_carrier", "P 0,24 99,24 99,28 92,30 86,42 8,42 4,30 0,29;P 54,24 55,14 68,14 70,24;-P 57,16 67,16 67,18 57,18;P 60,14 60,4 62,4 62,14;P 56,7 66,7 66,9 56,9;P 10,23 12,20 18,20 24,23;P 11,20 9,16 12,16 15,20;P 28,23 30,20 36,20 42,23;P 29,20 27,16 30,16 33,20;P 78,23 80,20 86,20 92,23;P 79,20 77,16 80,16 83,20;P 2,45 94,45 94,47 2,47" },
            { "AttackPlane", "P 5,23 22,22 44,18 54,12 66,12 76,19 98,26 76,31 22,32 7,30;P 6,24 10,5 19,5 31,22;P 30,27 62,27 38,40 28,40;-P 56,14 65,14 72,19 56,19;P 46,34 66,34 70,36 66,38 46,38;P 2,24 7,24 7,30 2,30" },
            { "BomberPlane", "P 4,16 24,16 70,13 86,16 96,23 90,29 60,31 20,27 8,22;P 4,18 2,2 12,2 24,17;-P 74,16 83,17 88,21 74,21;P 30,21 62,21 56,26 26,26;P 40,28 58,28 61,31 58,34 40,34;C 38,42,4;P 24,38 38,38 38,46 24,46;P 20,37 25,40 25,44 20,47;C 66,42,4;P 52,38 66,38 66,46 52,46;P 48,37 53,40 53,44 48,47" },
            { "Rhib", "P 6,28 76,28 97,22 88,40 10,40 4,34;P 34,28 36,15 46,15 50,28;P 46,15 54,22 51,23 44,17;P 4,18 11,18 11,38 4,38;P 2,44 92,44 92,46 2,46" },
            { "AttackBoat", "P 3,27 70,27 98,22 86,40 8,40;P 26,27 28,14 50,14 58,27;-P 46,17 50,17 54,23 46,23;P 38,14 38,3 40,3 40,14;P 32,6 46,6 46,8 32,8;P 66,27 66,20 76,20 76,26;P 76,21 90,19 90,21 76,23;P 8,27 8,20 18,20 18,27;P 2,44 92,44 92,46 2,46" },
        };

        // The weapon, the sign and the name, with the most special ones first.
        private static readonly string[,] ROLES =
        {
            { "ANTI ARMOR", "rocketeer", "Rocket soldier" }, { "ResupplyHealth", "medic", "Medic" }, { "Repair", "engineer", "Engineer" },
            { "SUPPORT", "gunner", "Machine gunner" }, { "MARKSMAN", "marksman", "Marksman" }, { "ResupplyAmmo", "supplier", "Supplier" },
            { "STEALTH", "scout", "Scout" },
        };

        private static readonly Dictionary<string, Picture> pictures = new Dictionary<string, Picture>();

        public static Picture Get(string name)
        {
            if (!pictures.TryGetValue(name, out var picture) || picture.Texture == null)
                pictures[name] = picture = new Picture(Create(SHAPES.TryGetValue(name, out string shape) ? shape : SHAPES["EQUIPMENT"]));
            return picture;
        }

        public static void Draw(Rect rect, string name, Color color) => Get(name).Draw(rect, color);

        /// <summary>
        /// The drawing for the weapon that is the most special one of a soldier, and its name.
        /// </summary>
        public static string GetRole(SoldierGroup group, Arsenal arsenal, out string name)
        {
            var kinds = group.Weapons.Select(x => arsenal.FindWeapon(x)?.Kind).ToList();
            for (int i = 0; i < ROLES.GetLength(0); i++)
            {
                if (kinds.Contains(ROLES[i, 0]))
                {
                    name = ROLES[i, 2];
                    return ROLES[i, 1];
                }
            }
            name = "Rifleman";
            return "rifleman";
        }

        private struct Part
        {
            public bool IsCut;

            // A circle if there is only one.
            public Vector2[] Points;
            public float Radius;

            public bool Contains(float x, float y)
            {
                if (Points.Length == 1)
                    return (x - Points[0].x) * (x - Points[0].x) + (y - Points[0].y) * (y - Points[0].y) <= Radius * Radius;
                bool isInside = false;
                for (int i = 0, j = Points.Length - 1; i < Points.Length; j = i++)
                {
                    if (Points[i].y > y != Points[j].y > y
                        && x < (Points[j].x - Points[i].x) * (y - Points[i].y) / (Points[j].y - Points[i].y) + Points[i].x)
                        isInside = !isInside;
                }
                return isInside;
            }
        }

        private static Part Parse(string text)
        {
            var part = new Part { IsCut = text[0] == '-' };
            var words = text.TrimStart('-').Split(' ');
            var numbers = words.Skip(1).Select(x => x.Split(',').Select(y => float.Parse(y, CultureInfo.InvariantCulture)).ToArray()).ToArray();
            part.Points = numbers.Select(x => new Vector2(x[0], x[1])).ToArray();
            part.Radius = words[0] == "C" ? numbers[0][2] : 0f;
            return part;
        }

        private static Texture2D Create(string shape)
        {
            var parts = shape.Split(';').Select(Parse).ToArray();
            // Signs are square, and the others twice as wide.
            int width = (parts.Max(x => x.Points.Max(y => y.x + x.Radius)) > 50f ? 100 : 50) * SCALE;
            const int height = HEIGHT * SCALE;
            var pixels = new Color32[width * height];
            for (int i = 0; i < pixels.Length; i++)
            {
                int hits = 0;
                for (int j = 0; j < SAMPLES * SAMPLES; j++)
                {
                    float x = (i % width + (j % SAMPLES + 0.5f) / SAMPLES) / SCALE;
                    // Textures start at the bottom.
                    float y = HEIGHT - (i / width + (j / SAMPLES + 0.5f) / SAMPLES) / SCALE;
                    bool isInk = false;
                    foreach (var part in parts)
                    {
                        if (isInk == part.IsCut && part.Contains(x, y))
                            isInk = !part.IsCut;
                    }
                    if (isInk)
                        hits++;
                }
                pixels[i] = new Color32(255, 255, 255, (byte)(hits * 255 / (SAMPLES * SAMPLES)));
            }
            // With smaller versions, as most of them are drawn small.
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, true) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }
    }
}
