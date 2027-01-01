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

            // For divisions.
            { "helmet", "C 25,29,19;-P 0,31 50,31 50,50 0,50;P 3,31 47,31 47,38 3,38" },
            { "shell", "P 25,1 30,7 34,16 34,37 16,37 16,16 20,7;P 14,40 36,40 36,48 14,48" },
            { "jet", "P 25,1 29,11 30,20 48,33 48,39 30,35 29,40 37,46 37,49 25,46 13,49 13,46 21,40 20,35 2,39 2,33 20,20 21,11" },
            { "bomber", "P 25,1 29,7 29,17 49,20 49,27 29,28 28,39 36,43 36,48 14,48 14,43 22,39 21,28 1,27 1,20 21,17 21,7;P 7,14 12,14 12,24 7,24;P 15,13 19,13 19,24 15,24;P 38,14 43,14 43,24 38,24;P 31,13 35,13 35,24 31,24" },
            { "cannon", "P 30,16 95,2 98,10 36,27;P 24,13 44,9 48,27 28,31;-C 38,33,16;C 38,33,14;-C 38,33,9;C 38,33,4;P 2,41 22,30 25,35 4,47" },
            { "wings", "C 50,25,9;P 37,15 2,9 9,18 37,21;P 37,23 12,20 20,28 37,29;P 37,31 23,30 31,37 39,36;P 63,15 98,9 91,18 63,21;P 63,23 88,20 80,28 63,29;P 63,31 77,30 69,37 61,36" },

            // Weapons.
            { "ASSAULT", "P 3,16 24,16 24,28 3,35;P 24,13 66,13 66,26 24,26;P 66,16 97,16 97,21 66,21;P 29,26 39,26 35,40 25,40;P 46,26 58,26 64,44 52,46" },
            { "CLOSE QUARTERS", "P 3,20 26,13 97,13 97,23 26,24 3,36;P 28,23 38,23 33,38 24,38;P 54,25 80,25 80,33 54,33" },
            { "SUPPORT", "P 2,13 20,13 20,27 2,32;P 20,10 64,10 64,25 20,25;P 64,14 98,14 98,19 64,19;P 25,25 34,25 31,38 22,38;P 39,25 58,25 58,42 39,42;P 80,19 87,19 97,45 90,45;P 80,19 87,19 78,45 71,45" },
            { "MARKSMAN", "P 2,25 26,20 26,30 2,39;P 26,20 62,20 62,30 26,30;P 62,22 98,22 98,27 62,27;P 32,6 60,6 60,14 32,14;P 42,14 50,14 50,20 42,20;P 31,30 40,30 36,43 27,43" },
            { "STEALTH", "P 4,15 20,15 20,27 4,33;P 20,13 52,13 52,27 20,27;P 52,18 57,18 57,23 52,23;P 57,12 98,12 98,29 57,29;P 24,27 33,27 30,39 21,39;P 38,27 48,27 50,45 40,45" },
            { "HANDGUNS", "P 22,8 80,8 80,21 56,21 51,32 43,32 38,46 22,46 28,21 22,21;-P 46,21 52,21 49,28 44,28" },
            { "PDW", "P 18,11 76,11 76,25 18,25;P 76,15 90,15 90,21 76,21;P 37,25 52,25 52,47 37,47;P 60,25 67,25 67,35 60,35" },
            { "GRENADES", "C 48,31,17;P 41,5 56,5 56,16 41,16;P 56,5 73,15 73,30 67,30 67,18 56,12" },
            { "ResupplyHealth", "P 24,8 76,8 76,46 24,46;-P 45,13 55,13 55,22 64,22 64,32 55,32 55,41 45,41 45,32 36,32 36,22 45,22" },
            { "ResupplyAmmo", "P 24,47 24,17 31,3 38,17 38,47;P 43,47 43,17 50,3 57,17 57,47;P 62,47 62,17 69,3 76,17 76,47;-P 22,36 78,36 78,39 22,39" },
            { "Repair", "P 30,20 36,14 74,39 76,45 70,48 64,46;C 26,13,11;-P 10,8 23,1 32,12 27,18 15,15;-C 70,43,2" },
            { "EQUIPMENT", "P 20,15 80,15 80,46 20,46;P 37,15 37,4 63,4 63,15 57,15 57,10 43,10 43,15;-P 20,27 44,27 44,30 20,30;-P 56,27 80,27 80,30 56,30" },
            { "ANTI ARMOR", "P 3,17 64,17 64,27 3,27;P 3,12 11,12 11,32 3,32;P 64,10 76,10 98,22 76,34 64,34;P 24,27 33,27 30,42 21,42;P 46,27 55,27 52,42 43,42" },

            // Vehicles.
            { "Quad", "P 12,20 44,17 60,17 86,20 86,27 62,27 58,36 42,36 36,27 12,27;P 60,18 52,5 60,3 69,18;-C 24,36,14;-C 77,36,14;C 24,36,12;C 77,36,12;-C 24,36,5;-C 77,36,5" },
            { "Jeep", "P 4,22 28,22 28,5 62,5 74,21 96,25 96,39 4,39;-P 35,10 58,10 66,21 35,21;-C 23,38,13;-C 77,38,13;C 23,38,10;C 77,38,10;-C 23,38,4;-C 77,38,4" },
            { "JeepMachineGun", "P 4,24 96,26 96,39 4,39;P 60,25 66,14 72,14 76,25;P 26,24 26,14 34,14 34,24;P 12,4 44,4 44,14 12,14;P 44,6 78,6 78,11 44,11;-C 23,38,13;-C 77,38,13;C 23,38,10;C 77,38,10;-C 23,38,4;-C 77,38,4" },
            { "Apc", "P 3,25 15,14 78,14 97,27 92,38 7,38;P 34,14 38,4 58,4 61,14;P 58,5 88,5 88,10 58,10;-C 19,38,11;-C 40,38,11;-C 61,38,11;-C 82,38,11;C 19,38,9;C 40,38,9;C 61,38,9;C 82,38,9" },
            { "Tank", "P 8,20 90,20 98,28 2,28;P 24,19 29,5 58,5 66,19;P 58,8 100,8 100,14 58,14;P 10,31 90,31 98,38 90,47 10,47 2,38;-C 15,39,4.5;-C 32.5,39,4.5;-C 50,39,4.5;-C 67.5,39,4.5;-C 85,39,4.5" },
            { "TransportHelicopter", "P 14,2 98,2 98,7 14,7;P 53,7 60,7 60,13 53,13;P 38,13 78,13 95,27 90,38 42,38 33,26 6,21 6,15;P 1,7 9,7 12,25 4,25;-P 77,18 88,27 77,27;-P 44,18 56,18 56,27 44,27;-P 60,18 72,18 72,27 60,27;P 40,43 94,43 94,48 40,48;P 51,38 56,38 56,43 51,43;P 77,38 82,38 82,43 77,43" },
            { "AttackHelicopter", "P 12,2 94,2 94,7 12,7;P 50,7 57,7 57,13 50,13;P 38,13 62,13 95,26 95,34 46,34 33,25 4,20 4,14;P 0,6 7,6 11,24 3,24;-P 65,18 82,25 65,25;P 44,38 74,38 74,46 44,46;P 55,34 62,34 62,38 55,38;P 84,34 90,34 90,39 100,39 100,44 84,44" },
            { "mobile_artillery", "P 4,23 88,23 96,31 2,31;P 8,23 12,11 42,11 48,23;P 36,12 92,0 95,7 42,21;P 10,34 88,34 96,40 88,48 10,48 2,40;-C 15,41,3.8;-C 32,41,3.8;-C 49,41,3.8;-C 66,41,3.8;-C 83,41,3.8" },
            { "landing_craft", "P 3,24 70,24 92,7 98,10 87,45 10,45;P 5,24 5,6 27,6 27,24;-P 11,11 27,11 27,17 11,17" },
            { "destroyer", "P 1,30 78,30 99,23 89,45 7,45;P 30,30 34,15 56,15 61,30;P 42,15 42,3 48,3 48,15;P 67,30 68,19 79,19 80,29;P 79,20 95,16 95,21 79,25" },
            { "cruiser", "P 1,30 78,30 99,23 89,45 7,45;P 28,30 28,21 62,21 62,30;P 42,21 44,8 58,8 60,21;P 30,21 31,11 39,11 39,21;P 67,30 68,19 79,19 80,29;P 79,20 97,15 97,20 79,25;P 12,30 13,20 23,20 24,30;P 1,16 13,20 13,25 1,21" },
            { "battleship", "P 0,31 78,31 100,23 90,46 7,46;P 26,31 26,20 58,20 58,31;P 40,20 41,4 54,4 56,20;P 28,20 29,10 37,10 37,20;P 61,22 61,13 71,13 71,22;P 71,13 94,6 94,11 71,18;P 60,31 60,24 80,24 80,30;P 80,23 100,15 100,20 80,28;P 10,31 11,20 22,20 23,31;P 0,15 11,20 11,25 0,20" },
            { "convoy_ship", "P 1,31 78,31 99,25 89,46 8,46;P 6,31 6,6 23,6 23,31;-P 11,11 23,11 23,16 11,16;P 27,29 27,19 43,19 43,29;P 45,29 45,19 61,19 61,29;P 63,29 63,19 79,19 79,29;P 27,17 27,7 43,7 43,17;P 45,17 45,7 61,7 61,17" },
            { "aircraft_carrier", "P 0,22 100,22 98,30 86,45 10,45 3,30;P 60,22 62,9 77,9 77,22;P 66,9 66,1 72,1 72,9;P 8,19 6,9 11,9 17,14 32,19;P 34,19 32,9 37,9 43,14 58,19" },
            { "AttackPlane", "P 4,24 22,22 46,16 56,10 68,10 80,18 99,26 78,33 8,33;P 6,26 7,3 17,3 34,22;-P 57,14 67,14 75,20 57,20;-P 34,25 68,25 36,46 20,46;P 40,28 62,28 34,45 25,45" },
            { "BomberPlane", "P 3,17 26,14 74,11 90,17 98,24 88,31 18,29;P 3,18 1,1 13,1 29,16;-P 76,15 84,16 89,21 76,21;-P 32,20 66,20 66,23 32,23;P 22,36 27,39 43,36 50,40.5 43,45 27,42 22,45;P 56,36 61,39 77,36 84,40.5 77,45 61,42 56,45" },
            { "Rhib", "P 3,29 99,22 86,43 10,43;P 30,27 37,11 44,11 56,25;P 2,14 11,14 11,40 4,40" },
            { "AttackBoat", "P 2,29 99,22 86,45 10,45;P 22,27 26,13 50,13 60,25;-P 42,17 49,17 53,22 42,22;P 32,13 32,3 38,3 38,13;P 64,24 65,14 77,14 78,23;P 77,15 94,11 94,16 77,20" },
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
