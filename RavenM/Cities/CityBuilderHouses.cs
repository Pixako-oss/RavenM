using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    /// <summary>
    /// The houses. From far away they are boxes with pictures. From close up, those that can be entered have real walls
    /// with holes, and all of them have models around their windows, doors and shops.
    /// </summary>
    public partial class CityBuilder
    {
        private const float THICK = 0.35f, SLAB = 0.3f, SHOP_HEIGHT = 3.8f;
        /// <summary>The width of the stairs and how long they are</summary>
        private const float STAIRS = 2.4f, FLIGHT = 5.4f;

        /// <summary>
        /// Where the hole is in each part of a wall, from 0 to 1. It has to fit the picture.
        /// </summary>
        private struct Hole
        {
            public float Left, Right, Bottom, Top, Width;
        }

        private Hole HoleOf(int wall)
        {
            switch (wall >= PALETTE_OFFSET ? CityTexture.Palette : Map.Materials[wall].Texture)
            {
                case CityTexture.Haussmann:
                    return new Hole { Left = 0.3f, Right = 0.7f, Bottom = 0.08f, Top = 0.84f, Width = 2.8f };
                case CityTexture.Glass:
                    return new Hole { Left = 0.05f, Right = 0.97f, Bottom = 0.22f, Top = 0.88f, Width = 2f };
                case CityTexture.Windows:
                    return new Hole { Left = 0.24f, Right = 0.76f, Bottom = 0.26f, Top = 0.8f, Width = 3.5f };
                default:
                    return new Hole { Left = 0.3f, Right = 0.7f, Bottom = 0.28f, Top = 0.78f, Width = 3.5f };
            }
        }

        /// <summary>
        /// The same wall without a picture of windows.
        /// </summary>
        private int PlainOf(int wall)
        {
            if (wall >= PALETTE_OFFSET)
                return wall;
            var material = Map.Materials[wall];
            switch (material.Texture)
            {
                case CityTexture.Glass:
                    return Material(CityTexture.Panels, material.Color, material.Accent, 2f, 3.5f, 0.5f);
                case CityTexture.Haussmann:
                case CityTexture.Windows:
                case CityTexture.Shops:
                    return Plaster(material.Color);
                default:
                    return wall;
            }
        }

        private static int Parts(float length, float width) => Math.Max(1, (int)Math.Floor(length / width + 0.5f));

        #region Parts

        /// <summary>
        /// A box on a wall that has no back. Its back is at `z`, and it comes out by `depth`.
        /// </summary>
        public void Slab(float x, float y, float z, float width, float height, float depth, int surface, bool sides = true, bool ends = true)
        {
            float l = x - width / 2f, r = x + width / 2f, t = y + height, f = z - depth;
            Face(surface, World(l, y, f), World(l, t, f), World(r, t, f), World(r, y, f), false);
            if (sides)
            {
                Face(surface, World(l, y, z), World(l, t, z), World(l, t, f), World(l, y, f), false);
                Face(surface, World(r, y, f), World(r, t, f), World(r, t, z), World(r, y, z), false);
            }
            if (ends)
            {
                Face(surface, World(l, t, f), World(l, t, z), World(r, t, z), World(r, t, f), false);
                Face(surface, World(l, y, z), World(l, y, f), World(r, y, f), World(r, y, z), false);
            }
        }

        /// <summary>
        /// A flat piece in front of a wall.
        /// </summary>
        public void Card(float x, float y, float z, float width, float height, int surface)
        {
            float l = x - width / 2f, r = x + width / 2f;
            Face(surface, World(l, y, z), World(l, y + height, z), World(r, y + height, z), World(r, y, z), false);
        }

        /// <summary>
        /// A round window or a clock on a wall. Its middle is at `y`.
        /// </summary>
        public void Disc(float x, float y, float z, float radius, int surface, int sides = 14)
        {
            for (int i = 0; i < sides; i++)
            {
                float a = 360f * i / sides, b = 360f * (i + 1) / sides;
                Face(surface, World(x, y, z), World(x + CityMath.Sin(a) * radius, y + CityMath.Cos(a) * radius, z),
                    World(x + CityMath.Sin(b) * radius, y + CityMath.Cos(b) * radius, z), World(x, y, z), false);
            }
        }

        /// <summary>
        /// Flat letters on a wall.
        /// </summary>
        private void Letters(string text, float x, float y, float z, float size, int surface)
        {
            float pixel = size / 5f, left = x - (text.Length * 5 - 1) * pixel / 2f;
            for (int i = 0; i < text.Length; i++)
            {
                string letter = LETTERS[text[i]];
                for (int row = 0; row < 5; row++)
                {
                    for (int column = 0; column < 4; column++)
                    {
                        int end = column;
                        while (end < 4 && letter[row * 4 + end] == 'X')
                            end++;
                        if (end == column)
                            continue;
                        Card(left + (i * 5 + (column + end) / 2f) * pixel, y + (4 - row) * pixel, z, (end - column) * pixel, pixel, surface);
                        column = end;
                    }
                }
            }
        }

        /// <summary>
        /// A piece of a wall with a picture that goes on in the next piece. Either of its sides can be -1 to leave it out.
        /// </summary>
        private void WallPiece(float left, float right, float bottom, float top, int outside, int inside, bool isPost)
        {
            if (right - left < 0.02f || top - bottom < 0.02f)
                return;
            float f = -THICK / 2f, b = THICK / 2f;
            if (outside != -1)
            {
                Planar(outside, World(left, bottom, f), World(left, top, f), World(right, top, f), World(right, bottom, f), left, bottom, right, top);
                AddBox(new CityBox { Center = World((left + right) / 2f, (bottom + top) / 2f, 0f), Size = new V3(right - left, top - bottom, THICK), Yaw = turn });
            }
            if (inside == -1)
                return;
            Planar(inside, World(right, bottom, b), World(right, top, b), World(left, top, b), World(left, bottom, b), left, bottom, right, top);
            if (isPost)
            {
                Face(inside, World(left, bottom, b), World(left, top, b), World(left, top, f), World(left, bottom, f), false);
                Face(inside, World(right, bottom, f), World(right, top, f), World(right, top, b), World(right, bottom, b), false);
            }
            else
            {
                Face(inside, World(left, top, f), World(left, top, b), World(right, top, b), World(right, top, f), false);
                Face(inside, World(left, bottom, b), World(left, bottom, f), World(right, bottom, f), World(right, bottom, b), false);
            }
        }

        private void Planar(int surface, V3 a, V3 b, V3 c, V3 d, float left, float bottom, float right, float top)
        {
            if (stage == Stage.Plan)
                return;
            var mesh = MeshFor(surface, a);
            int first = mesh.Vertices.Count;
            Face(surface, a, b, c, d, false);
            if (surface >= PALETTE_OFFSET || mesh.Vertices.Count != first + 4)
                return;
            var material = Map.Materials[surface];
            float[] uv = { left, bottom, left, top, right, top, right, bottom };
            for (int i = 0; i < 8; i++)
                mesh.UV[first * 2 + i] = uv[i] / (i % 2 == 0 ? material.Width : material.Height);
        }

        /// <summary>
        /// The models around one window.
        /// </summary>
        private void Window(CityStyle style, float x, float y, float width, float height, bool isStreet, int accent, bool hasRail = true)
        {
            int trim = style.Trim;
            float l = x - width / 2f, r = x + width / 2f;
            if (!isStreet)
            {
                // Nobody looks at these for long.
                Slab(x, y - 0.12f, 0f, width + 0.3f, 0.12f, 0.16f, trim, false);
                if (Random.Chance(style.Coolers))
                    Cooler(x, y - 0.95f);
                return;
            }

            switch (style.Window)
            {
                case CityWindow.French:
                {
                    Slab(l - 0.09f, y, 0f, 0.18f, height, 0.1f, trim, true, false);
                    Slab(r + 0.09f, y, 0f, 0.18f, height, 0.1f, trim, true, false);
                    Slab(x, y + height, 0f, width + 0.5f, 0.2f, 0.22f, trim);
                    // Its small stone on top, and the iron in front
                    Slab(x, y + height + 0.2f, 0f, 0.34f, 0.3f, 0.2f, trim, true, false);
                    if (!hasRail)
                        break;
                    Rail(x, y, width + 0.44f, -0.2f, true);
                    break;
                }
                case CityWindow.Shutters:
                {
                    float shutter = Math.Min(width * 0.48f, 0.8f);
                    foreach (float side in new[] { l - shutter / 2f - 0.05f, r + shutter / 2f + 0.05f })
                    {
                        Slab(side, y, 0f, shutter, height, 0.07f, accent);
                        for (float lath = 0.15f; lath < height - 0.1f; lath += 0.3f)
                            Card(side, y + lath, -0.1f, shutter - 0.14f, 0.1f, style.Trim);
                    }
                    Slab(x, y - 0.14f, 0f, width + 0.3f, 0.14f, 0.24f, trim);
                    if (Random.Chance(0.3f))
                        FlowerBox(x, y, width);
                    break;
                }
                case CityWindow.Balconies:
                {
                    Slab(x, y + height, 0f, width + 0.2f, 0.12f, 0.12f, trim, true);
                    if (Random.Chance(0.45f))
                    {
                        float floor = y - 0.95f;
                        Slab(x, floor, 0f, width + 1f, 0.16f, 1.1f, trim);
                        Slab(x, floor + 0.16f, -1.02f, width + 1f, 0.85f, 0.08f, accent);
                        foreach (float side in new[] { l - 0.46f, r + 0.46f })
                            Slab(side, floor + 0.16f, 0f, 0.08f, 0.85f, 1.1f, accent);
                        if (Random.Chance(0.3f))
                            Laundry(x, floor + 1.7f, width);
                    }
                    else
                    {
                        Slab(x, y - 0.12f, 0f, width + 0.2f, 0.12f, 0.16f, trim);
                        if (Random.Chance(style.Coolers))
                            Cooler(x, y - 0.95f);
                    }
                    break;
                }
                case CityWindow.Lines:
                    Slab(l, y - 0.8f, 0f, 0.1f, height + 1.2f, 0.18f, trim, true, false);
                    break;
                default:
                    Slab(x, y - 0.16f, 0f, width + 0.4f, 0.16f, 0.22f, trim);
                    Slab(x, y + height, 0f, width + 0.4f, 0.24f, 0.14f, trim);
                    Slab(l - 0.06f, y, 0f, 0.12f, height, 0.07f, trim, true, false);
                    Slab(r + 0.06f, y, 0f, 0.12f, height, 0.07f, trim, true, false);
                    if (Random.Chance(style.Coolers))
                        Cooler(x, y - 0.05f);
                    break;
            }
        }

        /// <summary>
        /// A railing of iron bars with some ornaments, as part of a balcony.
        /// </summary>
        private void Rail(float x, float y, float length, float z, bool hasEnds)
        {
            int iron = Paint(0x25272B);
            Slab(x, y + 0.9f, z + 0.03f, length, 0.07f, 0.07f, iron, false);
            Card(x, y + 0.08f, z, length, 0.05f, iron);
            Card(x, y + 0.7f, z, length, 0.04f, iron);
            if (hasEnds)
            {
                foreach (float side in new[] { -length / 2f, length / 2f })
                    Slab(x + side, y + 0.9f, 0f, 0.05f, 0.07f, -z, iron);
            }
            Only(CityDetail.Close, () =>
            {
                int bars = Math.Max(2, (int)(length / 0.24f));
                for (int i = 0; i <= bars; i++)
                    Card(x - length / 2f + length * i / bars, y, z - 0.005f, i % 4 == 0 ? 0.07f : 0.035f, 0.92f, iron);
            });
        }

        private void Cooler(float x, float y)
        {
            Slab(x, y, 0f, 0.9f, 0.62f, 0.4f, Paint(0xCFD0CB));
            Card(x - 0.12f, y + 0.1f, -0.45f, 0.46f, 0.42f, Paint(0x6B6E6E));
        }

        private void FlowerBox(float x, float y, float width)
        {
            Slab(x, y, -0.02f, width, 0.24f, 0.24f, Paint(0x7A4B32));
            Slab(x, y + 0.24f, -0.02f, width - 0.1f, 0.22f, 0.24f, Paint(Random.Pick(0xC4434B, 0xD9789A, 0x6E9A45, 0xE0B23F)));
        }

        private void Laundry(float x, float y, float width)
        {
            for (float along = -width / 2f; along < width / 2f; along += 0.6f)
                Slab(x + along, y - 0.7f, -0.95f, 0.45f, 0.7f, 0.03f, Paint(Random.Pick(0xD9D4C4, 0xB34A3F, 0x4A72A3, 0xD9B24C, 0x6E9A78)));
        }

        /// <summary>
        /// The front of a shop with its door on the right.
        /// </summary>
        private void ShopFront(CityStyle style, int shop, float left, float cell, bool isStreet)
        {
            var look = Map.Materials[shop];
            int wood = Paint(look.Color), cloth = Paint(look.Accent), white = Paint(0xEFEBE0), metal = Paint(0x3A3D40);
            float At(float u) => left + u * cell;
            float glassLeft = At(0.05f), glassRight = At(0.54f), doorLeft = At(0.6f), doorRight = At(0.97f), glass = (glassLeft + glassRight) / 2f;

            Slab(At(0f), 0f, 0f, 0.42f, 3.45f, 0.18f, wood, true, false);
            Slab(glass, 0f, 0f, glassRight - glassLeft + 0.1f, 0.6f, 0.16f, wood);
            Slab(glass, 0.6f, 0f, glassRight - glassLeft + 0.2f, 0.09f, 0.28f, wood);
            if (!isStreet)
                return;

            // The frame of the window, the door and a small step
            for (int i = 0; i <= 3; i++)
                Slab(CityMath.Lerp(glassLeft, glassRight, i / 3f), 0.6f, 0.05f, 0.08f, 1.92f, 0.1f, wood, true, false);
            Slab(glass, 2.05f, 0.05f, glassRight - glassLeft, 0.07f, 0.1f, wood, false);
            Slab(doorLeft - 0.05f, 0f, 0f, 0.16f, 2.55f, 0.14f, wood, true, false);
            Slab(doorRight + 0.05f, 0f, 0f, 0.16f, 2.55f, 0.14f, wood, true, false);
            // The open door stands against the wall.
            Slab(doorLeft + 0.06f, 0.05f, 0.95f, 0.07f, 2.4f, 1f, cloth);

            // The board with the name
            Slab(At(0.5f), 2.95f, 0f, cell - 0.5f, 0.68f, 0.2f, wood);
            Slab(At(0.5f), 3.63f, 0f, cell - 0.3f, 0.1f, 0.34f, wood);
            string name = Random.Pick(style.Signs);
            float size = Math.Min(0.44f, (cell - 1f) / name.Length);
            int letters = Random.Chance(0.5f) ? white : Paint(0xE6B73A);
            Only(CityDetail.Close, () => Letters(name, At(0.5f), 3.29f - size / 2f, -0.23f, size, letters));

            if (Random.Chance(0.75f))
            {
                // Striped cloth above the window
                const int STRIPES = 8;
                float from = At(0.02f), to = At(0.98f), reach = -1.45f;
                for (int i = 0; i < STRIPES; i++)
                {
                    float a = CityMath.Lerp(from, to, i / (float)STRIPES), b = CityMath.Lerp(from, to, (i + 1f) / STRIPES);
                    int color = i % 2 == 0 ? cloth : white;
                    Face(color, World(a, 2.45f, reach), World(a, 2.95f, 0f), World(b, 2.95f, 0f), World(b, 2.45f, reach), false);
                    Face(color, World(a, 2.93f, 0f), World(a, 2.43f, reach), World(b, 2.43f, reach), World(b, 2.93f, 0f), false);
                    Slab((a + b) / 2f, 2.2f, reach + 0.02f, b - a, 0.25f, 0.03f, color, false, false);
                }
                Slab(from, 2.4f, 0f, 0.04f, 0.04f, 1.45f, metal);
                Slab(to, 2.4f, 0f, 0.04f, 0.04f, 1.45f, metal);
            }
            else
            {
                // A sign that hangs above the sidewalk, and lamps
                Slab(At(0.03f), 2.7f, 0f, 0.06f, 0.06f, 1.05f, metal);
                Slab(At(0.03f), 1.98f, -0.2f, 0.08f, 0.7f, 0.8f, cloth);
                foreach (float u in new[] { 0.25f, 0.75f })
                    Slab(At(u), 2.75f, -0.2f, 0.3f, 0.16f, 0.22f, Paint(0xF4DFA0));
            }

            // Goods behind the glass
            Only(CityDetail.Close, () =>
            {
                for (float u = 0.09f; u < 0.5f; u += 0.1f)
                    Slab(At(u), 0.62f, 0.85f, 0.34f, Random.Range(0.25f, 0.85f), 0.34f, Paint(Random.Pick(0xB8763B, 0xA33B32, 0xD9C48A, 0x4F7A56, 0x46688F, 0xE0DACB)));
            });
        }

        private void CafeTable(float x, float z)
        {
            int metal = Paint(0x3A3D40), wood = Planks(0x8E6A42), top = Paint(0xE6E0D0);
            Round(x, 0f, z, 6, metal, false, 0.28f, 0f, 0.05f, 0.08f, 0.05f, 0.74f);
            Round(x, 0.74f, z, 8, top, false, 0.42f, 0f, 0.42f, 0.05f);
            Solid(x, 0f, z, 0.7f, 0.79f, 0.7f);
            foreach (float side in new[] { -0.8f, 0.8f })
            {
                Box(x + side, 0f, z, 0.42f, 0.45f, 0.42f, wood);
                Box(x + side * 1.22f, 0.45f, z, 0.06f, 0.45f, 0.42f, wood);
            }
        }

        #endregion

        /// <summary>
        /// Where houses can't be, although trees and other things can.
        /// </summary>
        public Func<float, float, bool> NoHouses;

        private readonly List<Lawn> houses = new List<Lawn>();

        private float StreetAt(float x, float z, float depth, float yaw)
        {
            float away = depth / 2f + 1.5f;
            return Height(x - CityMath.Sin(yaw) * away, z - CityMath.Cos(yaw) * away);
        }

        /// <summary>How much of the ground gets the height of a house, which ends in a gentle slope if it's much higher or lower</summary>
        private static float LevelPart(float px, float pz, float x, float z, float width, float depth, float yaw, float difference)
        {
            return 1f - CityMath.Smooth(1.6f, 1.6f + CityMath.Clamp(Math.Abs(difference) * 2.6f, 2.9f, 8f), OutsideOf(px, pz, x, z, width, depth, yaw));
        }

        /// <summary>
        /// 0 on a street and next to it, and 1 far enough away for the ground to follow a house. The corners of streets are round,
        /// so this isn't the same as what is marked as a road.
        /// </summary>
        private float AwayFromStreet(float x, float z)
        {
            if (edges == null)
                return 1f;
            int row = (int)CityMath.Clamp((z + CityMap.SIZE / 2f) / CELL + 0.5f, 0f, CityMap.HEIGHT_POINTS - 1), column = (int)CityMath.Clamp((x + CityMap.SIZE / 2f) / CELL + 0.5f, 0f, CityMap.HEIGHT_POINTS - 1);
            return CityMath.Smooth(0.2f, 3.2f, edges[row, column]);
        }

        /// <summary>
        /// Would the ground next to a street have to be much higher or lower for this house? That happens at the corners of steep
        /// streets, and leaves pits and bumps in the sidewalk.
        /// </summary>
        private bool BendsStreet(float x, float z, float width, float depth, float yaw)
        {
            float street = StreetAt(x, z, depth, yaw), cos = CityMath.Cos(yaw), sin = CityMath.Sin(yaw);
            for (float a = -width / 2f - 3f; a <= width / 2f + 3f; a += 1.5f)
            {
                for (float b = -depth / 2f - 3f; b <= depth / 2f + 3f; b += 1.5f)
                {
                    float px = x + a * cos + b * sin, pz = z - a * sin + b * cos;
                    float away = AwayFromStreet(px, pz);
                    if (away >= 1f)
                        continue;
                    float difference = Math.Abs(Height(px, pz) - street), outside = OutsideOf(px, pz, x, z, width, depth, yaw);
                    if (difference > 1f || outside < 1f && difference * (1f - away) > 0.4f)
                        return true;
                }
            }
            return false;
        }

        private bool TryHouse(CityStyle style, float x, float z, float width, float depth, float yaw)
        {
            if (style.Others != null && Random.Chance(style.Mix))
                style = Random.Pick(style.Others);
            if (NoHouses != null && NoHouses(x, z) || !IsFree(x, z, width, depth, yaw))
                return false;
            GroundUnder(x, z, width, depth, yaw, out float lowest, out float highest);
            if (highest - lowest > 7f || lowest < 1f || BendsStreet(x, z, width, depth, yaw))
                return false;

            House(style, x, z, width, depth, yaw, Random.Range(style.MinFloors, style.MaxFloors + 1));
            return true;
        }

        /// <summary>
        /// A house with its front towards negative Z when `yaw` is 0.
        /// </summary>
        public void House(CityStyle style, float x, float z, float width, float depth, float yaw, int floors)
        {
            GroundUnder(x, z, width, depth, yaw, out float lowest, out float highest);
            {
                // The door has to be at the height of the street.
                float street = StreetAt(x, z, depth, yaw);
                var others = houses.FindAll(o => Flat(new V3(o.X, 0f, o.Z), new V3(x, 0f, z)) < (o.Width + o.Depth + width + depth) / 2f + 10f);
                Move(x, z, (width + depth) / 2f + 10f, (px, pz, h) =>
                {
                    float part = (UsedAt(px, pz) & ROAD) != 0 ? 0f : LevelPart(px, pz, x, z, width, depth, yaw, street - h) * AwayFromStreet(px, pz);
                    // Must not fill the lowest floor of the houses next to it.
                    if (street > h)
                    {
                        foreach (var other in others)
                            part *= CityMath.Smooth(1.6f, 3f, OutsideOf(px, pz, other.X, other.Z, other.Width, other.Depth, other.Yaw));
                    }
                    return new V3(street, part, 0f);
                });
                GroundUnder(x, z, width, depth, yaw, out lowest, out highest);
                houses.Add(new Lawn { X = x, Z = z, Width = width, Depth = depth, Yaw = yaw });
            }
            Mark(x, z, width, depth, yaw, BUILT);

            int wall = Random.Pick(style.Walls), roof = Random.Pick(style.Roofs);
            int shop = style.Shops == null ? -1 : Random.Pick(style.Shops);
            int accent = style.Accents == null ? style.Trim : Random.Pick(style.Accents);
            float bottom = shop == -1 ? style.FloorHeight : SHOP_HEIGHT, height = bottom + (floors - 1) * style.FloorHeight;
            bool toRoof = style.Roof == CityRoof.Flat;
            // The lowest floor is a bit above the ground.
            // Goes deep, because the ground next to it may get lower for the next house.
            float under = highest - lowest + 4f;

            At(x, highest + 0.1f, z, yaw, () =>
            {
                Box(0f, -under, 0f, width + 0.2f, under - 0.02f, depth + 0.2f, style.Trim);

                float FloorHeight(int floor) => floor == 0 ? 0f : bottom + (floor - 1) * style.FloorHeight;

                Storeys(width, depth, wall, shop, roof, style.Trim, style.Inside, floors, bottom, style.FloorHeight, toRoof);

                if (x * x + z * z < 310f * 310f)
                {
                    Only(CityDetail.Near, () =>
                    {
                        // The other sides can hardly be seen at the edge of the map.
                        for (int side = 0; side < (x * x + z * z < 230f * 230f ? 4 : 1); side++)
                        {
                            float length = side % 2 == 0 ? width : depth, away = side % 2 == 0 ? depth : width;
                            At(0f, 0f, 0f, side * 90f, () => At(0f, 0f, -away / 2f, 0f, () => Dress(style, wall, shop, length, floors, height, side == 0, accent, FloorHeight)));
                        }
                    });
                }
                Top(style, roof, wall, width, depth, height, toRoof);
            });

            if (shop != -1 && Random.Chance(style.Tables))
            {
                At(x, highest, z, yaw, () => Only(CityDetail.Close, () =>
                {
                    for (float along = -width / 2f + 1.4f; along < width / 2f - 1f; along += 6f)
                        CafeTable(along, -depth / 2f - 2.4f);
                }));
            }
        }

        /// <summary>
        /// The models on one side of a house, with the wall at Z = 0.
        /// </summary>
        private void Dress(CityStyle style, int wall, int shop, float length, int floors, float height, bool isStreet, int accent, Func<int, float> floorHeight)
        {
            var hole = HoleOf(wall);
            int parts = Parts(length, hole.Width);
            float cell = length / parts, width = (hole.Right - hole.Left) * cell;

            // Corners, and lines between the floors
            Slab(-length / 2f + 0.25f, 0f, 0f, 0.5f, height, 0.12f, style.Trim, true, false);
            Slab(length / 2f - 0.25f, 0f, 0f, 0.5f, height, 0.12f, style.Trim, true, false);
            Slab(0f, height - 0.35f, 0f, length + 0.3f, 0.35f, 0.3f, style.Trim, true);
            bool isFrench = style.Window == CityWindow.French && isStreet;
            if (floors > 2 && style.Window != CityWindow.Lines && !isFrench)
                Slab(0f, floorHeight(floors - 1) - 0.1f, 0f, length, 0.16f, 0.14f, style.Trim, false);
            if (style.Window != CityWindow.Lines && isStreet)
            {
                // Small blocks below the edge of the roof
                for (float along = -length / 2f + 0.4f; along < length / 2f - 0.2f; along += 0.8f)
                    Slab(along, height - 0.65f, 0f, 0.24f, 0.32f, 0.24f, style.Trim, true, false);
            }
            if (isFrench)
            {
                // Long balconies on the second floor and below the roof, and lines between the others
                for (int floor = 1; floor < floors && floor < 10; floor++)
                {
                    float y = floorHeight(floor);
                    if (!IsLong(floor))
                    {
                        Slab(0f, y - 0.06f, 0f, length, 0.14f, 0.1f, style.Trim, false);
                        continue;
                    }
                    Slab(0f, y + 0.02f, 0f, length - 0.5f, 0.2f, 0.85f, style.Trim);
                    Rail(0f, y + 0.22f, length - 0.6f, -0.8f, true);
                    for (int i = 0; i <= parts; i++)
                    {
                        float at = CityMath.Clamp(-length / 2f + i * cell, -length / 2f + 0.6f, length / 2f - 0.6f);
                        Slab(at, y - 0.42f, 0f, 0.2f, 0.44f, 0.5f, style.Trim, true, false);
                    }
                }
            }
            if (isStreet && floors > 2 && style.Banners > 0f)
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    if (!Random.Chance(style.Banners))
                        continue;
                    string word = Random.Pick(style.Signs);
                    int board = Paint(Random.Pick(0xC8352B, 0x1F6FA8, 0xE6B429, 0x2E8B57, 0xD84F8A, 0xF0EEE6, 0x2B2D33)), text = board == Paint(0xF0EEE6) || board == Paint(0xE6B429) ? Paint(0x2B2D33) : Paint(0xF6F4EC);
                    float space = height - floorHeight(1) - 1f, size = Math.Min(1.5f, space / (word.Length + 0.6f)), at = side * (length / 2f - size * 0.75f - 0.2f), tall = size * (word.Length + 0.5f);
                    // Both on the wall, and across the sidewalk
                    Slab(at, floorHeight(1), 0f, size * 1.4f, tall, 0.45f, board);
                    for (int i = 0; i < word.Length; i++)
                        Letters(word[i].ToString(), at, floorHeight(1) + (word.Length - i - 0.75f) * size, -0.5f, size * 0.8f, text);
                    if (Random.Chance(0.5f))
                    {
                        float low = floorHeight(1) + Random.Range(0f, Math.Max(0f, space - tall)), x = at - side * size * 1.6f;
                        Slab(x, low, 0f, 0.25f, tall, 1.5f, text);
                        foreach (float edge in new[] { -1f, 1f })
                            At(x + edge * 0.13f, low, -0.8f, edge * -90f, () =>
                            {
                                for (int i = 0; i < word.Length; i++)
                                    Letters(word[i].ToString(), 0f, (word.Length - i - 0.75f) * size, -0.03f, size * 0.7f, board);
                            });
                    }
                }
            }
            if (isStreet && floors > 2 && style.FireEscapes > 0f && Random.Chance(style.FireEscapes))
            {
                int iron = Paint(Random.Pick(0x2C2E30, 0x4A2F28, 0x3A4038));
                float at = -length / 2f + (parts / 2 + 0.5f) * cell, wide = Math.Min(length - 1f, cell * 1.7f);
                for (int floor = 1; floor < Math.Min(floors, 9); floor++)
                {
                    float y = floorHeight(floor);
                    Slab(at, y, 0f, wide, 0.08f, 1.15f, iron);
                    At(at, 0f, 0f, 0f, () => Rail(0f, y + 0.08f, wide, -1.12f, true));
                    if (floor + 1 < Math.Min(floors, 9))
                    {
                        float side = floor % 2 == 0 ? 1f : -1f;
                        Beam(new V3(at - side * wide * 0.36f, y, -0.75f), new V3(at + side * wide * 0.2f, floorHeight(floor + 1), -0.75f), 0.6f, 0.12f, iron, false);
                    }
                }
            }
            bool IsLong(int floor) => floor == 1 || floors > 3 && floor == floors - 1;

            for (int floor = shop == -1 ? 0 : 1; floor < floors; floor++)
            {
                if (floor > (isStreet ? 9 : 5))
                    break;
                for (int i = 0; i < parts; i++)
                {
                    float x = -length / 2f + (i + (hole.Left + hole.Right) / 2f) * cell, y = floorHeight(floor);
                    if (floor == 0 && isStreet && IsDoor(i, parts))
                        Door(style, x, width, hole.Top * style.FloorHeight, accent);
                    else if (floor == 0 && style.Window != CityWindow.Shutters)
                        Slab(x, y + hole.Bottom * style.FloorHeight - 0.14f, 0f, width + 0.3f, 0.14f, 0.18f, style.Trim);
                    else
                        Window(style, x, y + hole.Bottom * style.FloorHeight, width, (hole.Top - hole.Bottom) * style.FloorHeight, isStreet, accent, !isFrench || !IsLong(floor));
                }
            }

            if (shop != -1)
            {
                int shops = Parts(length, 6f);
                for (int i = 0; i < shops; i++)
                    ShopFront(style, shop, -length / 2f + i * length / shops, length / shops, isStreet);
                Slab(0f, SHOP_HEIGHT - 0.06f, 0f, length + 0.4f, 0.22f, 0.4f, style.Trim);
            }
        }

        private static bool IsDoor(int part, int parts) => part == parts / 2;

        private void Door(CityStyle style, float x, float width, float height, int accent)
        {
            float w = Math.Max(width, 2.1f);
            foreach (float side in new[] { -1f, 1f })
                Slab(x + side * (w / 2f + 0.14f), 0f, 0f, 0.28f, height, 0.22f, style.Trim, true, false);
            Slab(x, height, 0f, w + 0.9f, 0.3f, 0.55f, style.Trim);
            Slab(x - w / 2f + 0.05f, 0.02f, 1.1f, 0.08f, height - 0.1f, 1.05f, accent);
            Slab(x + w / 2f + 0.5f, height - 0.55f, 0f, 0.18f, 0.32f, 0.2f, Paint(0xF4DFA0));
        }

        #region Inside

        /// <summary>
        /// A box with rooms on all floors, which has its front towards negative Z and stands on its spot.
        /// From far away it's only a picture.
        /// </summary>
        /// <param name="shop">What the ground floor looks like, or -1 for the same as the others</param>
        /// <param name="toRoof">Do stairs lead to the roof?</param>
        public void Storeys(float width, float depth, int wall, int shop, int roof, int trim, int paper, int floors, float bottom, float floorHeight, bool toRoof)
        {
            var size = new Storey { Width = width, Depth = depth, Wall = wall, Shop = shop, Trim = trim, Paper = paper, Floors = floors, Bottom = bottom, FloorHeight = floorHeight, ToRoof = toRoof };
            Only(CityDetail.Far, () =>
            {
                float from = shop != -1 || bottom > floorHeight + 0.5f ? bottom : 0f;
                if (from > 0f)
                    Box(0f, 0f, 0f, width, bottom, depth, shop != -1 ? shop : PlainOf(wall), -1, 0f, false);
                if (size.Height - from > 0.1f)
                    Box(0f, from, 0f, width, size.Height - from, depth, WithWindows(wall, floorHeight), roof, 0f, false);
            });
            Only(CityDetail.Near, () => Walls(size));
            Only(CityDetail.Hollow, () => Hollow(size));
            Only(CityDetail.Close, () => Inside(() => Rooms(size)));
        }

        private class Storey
        {
            public float Width, Depth, Bottom, FloorHeight;
            public int Wall, Shop, Trim, Paper, Floors;
            public bool ToRoof;

            /// <summary>The height of a floor above the ground</summary>
            public float At(int floor) => floor == 0 ? 0f : Bottom + (floor - 1) * FloorHeight;

            public float Height => At(Floors);
        }

        /// <summary>
        /// Builds something on each side of a house, with the middle of its wall at Z = 0. The side walls end at the others.
        /// </summary>
        private void EachWall(float width, float depth, Action<bool, float, float> build)
        {
            for (int side = 0; side < 4; side++)
            {
                bool isFront = side % 2 == 0;
                float length = isFront ? width : depth, away = (isFront ? depth : width) / 2f;
                At(0f, 0f, 0f, side * 90f, () => At(0f, 0f, -away + THICK / 2f, 0f, () => build(isFront, length, isFront ? length : length - THICK * 2f)));
            }
        }

        /// <summary>
        /// The walls from outside, and all that they stop.
        /// </summary>
        private void Walls(Storey size)
        {
            int wall = size.Wall, shop = size.Shop, floors = size.Floors;
            float height = size.Height;
            int outside = PlainOf(wall), frame = Paint(0xE4DFD2);
            var hole = HoleOf(wall);
            float low = hole.Bottom * size.FloorHeight, top = hole.Top * size.FloorHeight;
            EachWall(size.Width, size.Depth, (isFront, length, real) =>
            {
                int parts = Parts(length, hole.Width);
                float cell = length / parts, start = -real / 2f;
                float first = floors == 1 ? height : size.At(1);
                if (shop != -1)
                    ShopWall(real, length, first, Paint(Map.Materials[shop].Color), -1, isFront);
                else
                    Holes(real, length, cell, hole, low, top, first, outside, -1, isFront ? i => IsDoor(i, parts) : (Func<int, bool>)null);

                // Above that, each wall between two windows is one piece over all floors, and so is each one between two floors.
                if (floors > 1)
                {
                    float from = start;
                    for (int i = 0; i <= parts; i++)
                    {
                        float to = i == parts ? -start : Math.Max(start, -length / 2f + (i + hole.Left) * cell);
                        WallPiece(from, to, first, height, outside, -1, true);
                        if (i < parts)
                            from = Math.Min(-start, -length / 2f + (i + hole.Right) * cell);
                    }
                    for (int floor = 1; floor <= floors; floor++)
                    {
                        float bottom = floor == 1 ? first : size.At(floor - 1) + top, up = floor == floors ? height : size.At(floor) + low;
                        if (up - bottom < 0.02f)
                            continue;
                        for (int i = 0; i < parts; i++)
                        {
                            float a = Math.Max(start, -length / 2f + (i + hole.Left) * cell), b = Math.Min(-start, -length / 2f + (i + hole.Right) * cell), f = -THICK / 2f;
                            Planar(outside, World(a, bottom, f), World(a, up, f), World(b, up, f), World(b, bottom, f), a, bottom, b, up);
                        }
                        AddBox(new CityBox { Center = World(0f, (bottom + up) / 2f, 0f), Size = new V3(real, up - bottom, THICK), Yaw = turn });
                    }
                }

                for (int floor = shop == -1 ? 0 : 1; floor < floors; floor++)
                {
                    for (int i = 0; i < parts; i++)
                    {
                        if (floor == 0 && isFront && IsDoor(i, parts))
                            continue;
                        float a = Math.Max(start, -length / 2f + (i + hole.Left) * cell), b = Math.Min(-start, -length / 2f + (i + hole.Right) * cell), y = size.At(floor) + low;
                        Card((a + b) / 2f, y, -0.04f, 0.1f, top - low, frame);
                        Card((a + b) / 2f, y + 0.62f * (top - low), -0.04f, b - a, 0.08f, frame);
                        if (floor > 2)
                        {
                            Glazing((a + b) / 2f, y, 0f, b - a, top - low);
                            continue;
                        }
                        foreach (float side in new[] { -1f, 1f })
                            Glazing((a + b) / 2f + side * (b - a) / 4f, y, 0f, (b - a) / 2f, top - low);
                    }
                }
            });
        }

        /// <summary>
        /// Stands in for the rooms while nobody is close: the back of the walls, and the floors.
        /// </summary>
        private void Hollow(Storey size)
        {
            float w = size.Width / 2f - 0.02f, d = size.Depth / 2f - 0.02f, height = size.Height;
            int floors = size.Floors;
            int planks = Paint(0x6E5A44), paper = Paint(0x8C8474), under = Paint(0xA39C8E);
            Face(paper, World(-w, 0f, d), World(-w, height, d), World(w, height, d), World(w, 0f, d), false);
            Face(paper, World(w, 0f, -d), World(w, height, -d), World(-w, height, -d), World(-w, 0f, -d), false);
            Face(paper, World(w, 0f, d), World(w, height, d), World(w, height, -d), World(w, 0f, -d), false);
            Face(paper, World(-w, 0f, -d), World(-w, height, -d), World(-w, height, d), World(-w, 0f, d), false);
            for (int floor = 0; floor <= floors; floor++)
            {
                float y = floor == floors ? height : size.At(floor);
                int top = floor == floors ? size.Trim : planks;
                if (floor < floors || size.ToRoof)
                    Face(top, World(-w, y, -d), World(-w, y, d), World(w, y, d), World(w, y, -d), false);
                if (floor > 0)
                    Face(under, World(-w, y - SLAB, d), World(-w, y - SLAB, -d), World(w, y - SLAB, -d), World(w, y - SLAB, d), false);
            }
        }

        /// <summary>
        /// Everything inside of a house.
        /// </summary>
        private void Rooms(Storey size)
        {
            int wall = size.Wall, shop = size.Shop, floors = size.Floors;
            float width = size.Width, depth = size.Depth;
            bool toRoof = size.ToRoof;
            float innerW = width / 2f - THICK, innerD = depth / 2f - THICK;
            int planks = Planks(0x9A7B58);
            int[] papers = { size.Paper, Plaster(0xC9BFA6), Plaster(0xA9B5A4), Plaster(0xB9A08A), Plaster(0xA3AEB8) };
            int firstPaper = Random.Range(0, papers.Length);

            Box(0f, -0.1f, 0f, width - 0.02f, 0.12f, depth - 0.02f, planks);
            for (int floor = 0; floor < floors; floor++)
            {
                float y = size.At(floor), next = size.At(floor + 1), high = next - y;
                int paper = papers[(floor + firstPaper) % papers.Length];
                bool isShop = floor == 0 && shop != -1;
                var hole = isShop ? new Hole() : HoleOf(wall);

                At(0f, y, 0f, 0f, () => EachWall(width, depth, (isFront, length, real) =>
                {
                    if (isShop)
                    {
                        ShopWall(real, length, high, -1, paper, isFront);
                        return;
                    }
                    int parts = Parts(length, hole.Width);
                    float cell = length / parts, low = hole.Bottom * size.FloorHeight, tall = (hole.Top - hole.Bottom) * size.FloorHeight;
                    Holes(real, length, cell, hole, low, low + tall, high, -1, paper, floor == 0 && isFront ? i => IsDoor(i, parts) : (Func<int, bool>)null);
                    for (int i = 0; i < parts; i++)
                    {
                        if (floor == 0 && isFront && IsDoor(i, parts))
                            continue;
                        float a = Math.Max(-length / 2f + (i + hole.Left) * cell, -real / 2f), c = Math.Min(-length / 2f + (i + hole.Right) * cell, real / 2f);
                        Casement((a + c) / 2f, low, c - a, tall);
                    }
                }));

                // The ceiling, with a hole for the stairs. Those of the next floor are beside these.
                float lane = innerW - STAIRS * (floor % 2 == 0 ? 0.5f : 1.5f), sign = floor % 2 == 0 ? 1f : -1f;
                float start = -Math.Min(FLIGHT / 2f, innerD - 1.9f), end = -start;
                int under = floor + 1 == floors ? size.Trim : planks;
                if (floor + 1 < floors || toRoof)
                {
                    float laneLeft = lane - STAIRS / 2f, laneRight = lane + STAIRS / 2f;
                    Flat(-innerW, laneLeft, -innerD, innerD);
                    Flat(laneRight, innerW, -innerD, innerD);
                    Flat(laneLeft, laneRight, -innerD, start);
                    Flat(laneLeft, laneRight, end, innerD);
                    At(0f, y, 0f, 0f, () => Stairs(lane, start, end, high, sign > 0f, size.Trim, planks));

                    // Rails, but not where the stairs arrive
                    Box(laneLeft - 0.06f, next, 0f, 0.1f, 0.95f, end - start, Paint(0x4A3B2E));
                    if (innerW - laneRight > 0.5f)
                        Box(laneRight + 0.06f, next, 0f, 0.1f, 0.95f, end - start, Paint(0x4A3B2E));
                    Box(lane, next, sign > 0f ? start - 0.06f : end + 0.06f, STAIRS, 0.95f, 0.1f, Paint(0x4A3B2E));
                }
                else
                {
                    Flat(-innerW, innerW, -innerD, innerD);
                }

                void Flat(float left, float right, float front, float back)
                {
                    if (right - left > 0.02f && back - front > 0.02f)
                        Box((left + right) / 2f, next - SLAB, (front + back) / 2f, right - left, SLAB, back - front, size.Trim, under);
                }

                Furniture(y, -innerW, innerW - STAIRS * 2f - 0.6f, innerD, isShop, paper);
                if (stage != Stage.Draw)
                    Map.Rooms.Add(World(-innerW * 0.35f, y + 0.1f, 0f));
            }
        }

        /// <summary>
        /// The frame of a window.
        /// </summary>
        private void Casement(float x, float y, float width, float height)
        {
            int frame = Paint(0xE4DFD2);
            const float BAR = 0.08f;
            foreach (float turnedBy in new[] { 0f, 180f })
            {
                At(x, y, 0f, turnedBy, () =>
                {
                    Card(0f, 0f, -0.04f, BAR * 1.3f, height, frame);
                    foreach (float side in new[] { -1f, 1f })
                        Card(side * (width - BAR) / 2f, 0f, -0.04f, BAR, height, frame);
                    foreach (float up in new[] { 0f, 0.62f * height, height - BAR })
                        Card(0f, up, -0.035f, width, BAR, frame);
                });
            }
        }

        /// <summary>
        /// One floor of a wall with holes for the windows.
        /// </summary>
        /// <param name="real">How long it is without the parts that belong to the other walls</param>
        /// <param name="doors">Which of the holes reach the floor</param>
        private void Holes(float real, float length, float cell, Hole hole, float bottom, float top, float height, int outside, int inside, Func<int, bool> doors)
        {
            int parts = Parts(length, cell);
            float left = -length / 2f, start = -real / 2f, from = start, lowFrom = start;
            WallPiece(start, -start, top, height, outside, inside, false);
            for (int i = 0; i < parts; i++)
            {
                float a = left + (i + hole.Left) * cell, b = left + (i + hole.Right) * cell;
                bool isDoor = doors != null && doors(i);
                if (isDoor && b - a < 2.1f)
                {
                    float middle = (a + b) / 2f;
                    a = middle - 1.05f;
                    b = middle + 1.05f;
                }
                a = Math.Max(a, start);
                b = Math.Min(b, -start);
                WallPiece(from, a, bottom, top, outside, inside, true);
                from = b;
                if (isDoor)
                {
                    WallPiece(lowFrom, a, 0f, bottom, outside, inside, true);
                    lowFrom = b;
                }
            }
            WallPiece(from, -start, bottom, top, outside, inside, true);
            WallPiece(lowFrom, -start, 0f, bottom, outside, inside, true);
        }

        /// <summary>
        /// The wall of a shop. Its doors are only at the front and the back.
        /// </summary>
        private void ShopWall(float real, float length, float height, int outside, int inside, bool hasDoors)
        {
            const float LOW = 0.6f, TOP = 2.52f;
            int shops = Parts(length, 6f);
            float left = -length / 2f, start = -real / 2f, cell = length / shops, from = start, lowFrom = start;
            WallPiece(start, -start, TOP, height, outside, inside, false);
            for (int i = 0; i < shops; i++)
            {
                float a = left + (i + 0.05f) * cell, b = left + (i + 0.54f) * cell, c = left + (i + 0.6f) * cell, e = left + (i + 0.97f) * cell;
                WallPiece(from, a, LOW, TOP, outside, inside, true);
                WallPiece(b, c, LOW, TOP, outside, inside, true);
                for (int part = 0; outside != -1 && part < 3; part++)
                {
                    float third = (Math.Min(b, -start) - Math.Max(a, start)) / 3f;
                    Glazing(Math.Max(a, start) + (part + 0.5f) * third, LOW, 0f, third, TOP - LOW);
                }
                from = Math.Min(e, -start);
                if (hasDoors)
                {
                    WallPiece(lowFrom, c, 0f, LOW, outside, inside, true);
                    lowFrom = from;
                }
            }
            WallPiece(from, -start, LOW, TOP, outside, inside, true);
            WallPiece(lowFrom, -start, 0f, LOW, outside, inside, true);
        }

        /// <summary>
        /// A slope for the feet with steps for the eyes.
        /// </summary>
        private void Stairs(float x, float front, float back, float height, bool toBack, int side, int step)
        {
            const int STEPS = 14;
            float length = back - front;
            At(x, 0f, (front + back) / 2f, toBack ? 0f : 180f, () =>
            {
                float w = STAIRS / 2f - 0.05f, h = length / 2f;
                for (int i = 0; i < STEPS; i++)
                {
                    float z = -h + length * i / STEPS, y = height * (i + 1) / STEPS, deep = length / STEPS;
                    Face(side, World(-w, y - height / STEPS, z), World(-w, y, z), World(w, y, z), World(w, y - height / STEPS, z), false);
                    Face(step, World(-w, y, z), World(-w, y, z + deep), World(w, y, z + deep), World(w, y, z), false);
                    foreach (float s in new[] { -1f, 1f })
                    {
                        V3 low = World(s * w, Math.Max(0f, y - 0.75f), z), up = World(s * w, y, z), upBack = World(s * w, y, z + deep), lowBack = World(s * w, Math.Max(0f, y - 0.55f), z + deep);
                        if (s > 0f)
                            Face(side, low, up, upBack, lowBack, false);
                        else
                            Face(side, lowBack, upBack, up, low, false);
                    }
                }
                Face(side, World(w, 0f, -h + 1f), World(w, height - 0.6f, h), World(-w, height - 0.6f, h), World(-w, 0f, -h + 1f), false);
            });
            // The slope that feet and paths use
            float rise = height + 0.02f;
            V3 a = new V3(x, 0f, toBack ? front : back), b = new V3(x, rise, toBack ? back : front);
            V3 from = World(a), to = World(b), forward = (to - from).Normalized;
            float flat = (float)Math.Sqrt(forward.X * forward.X + forward.Z * forward.Z);
            var up2 = new V3(-forward.X * forward.Y / flat, flat, -forward.Z * forward.Y / flat);
            AddBox(new CityBox
            {
                Center = (from + to) * 0.5f - up2 * 0.15f,
                Size = new V3(STAIRS - 0.1f, 0.3f, (to - from).Length),
                Yaw = turn + (toBack ? 0f : 180f),
                Pitch = -Angle(forward.Y, flat),
            });
        }

        private void Furniture(float y, float left, float right, float d, bool isShop, int paper)
        {
            int wood = Planks(0x7A5C3E), dark = Paint(0x4F3B2A), cloth = Paint(Random.Pick(0x7A3B3B, 0x3F5A73, 0x56704A, 0x8A7A5A));
            float room = right - left, middle = (left + right) / 2f;
            if (isShop)
            {
                // A counter, and shelves along the wall
                Box(left + room * 0.62f, y, 0f, 0.8f, 1.05f, Math.Min(4.5f, d), wood, Paint(0xD9D0BC));
                Shelf(left + 0.25f, 0f, Math.Min(5f, d * 1.1f), 90f);
                return;
            }
            // A wall between two rooms, with enough space to get around it
            if (room > 6f && Random.Chance(0.6f))
                Box(left + (room - 2.6f) / 2f, y, 0f, room - 2.6f, 2.9f, 0.16f, paper);
            float back = d * 0.55f;
            switch (Random.Range(0, 3))
            {
                case 0:
                    // A bed
                    Box(left + 1.2f, y, back, 2f, 0.4f, 1.6f, wood);
                    Box(left + 1.3f, y + 0.4f, back, 1.8f, 0.18f, 1.5f, cloth);
                    Box(left + 0.45f, y + 0.58f, back, 0.4f, 0.14f, 1.2f, Paint(0xE6E1D3), -1, 0f, false);
                    break;
                case 1:
                    // A table with chairs
                    Box(left + room * 0.4f, y + 0.7f, back, 1.8f, 0.08f, 1f, wood);
                    Box(left + room * 0.4f, y, back, 1.5f, 0.7f, 0.7f, dark);
                    foreach (float side in new[] { -0.9f, 0.9f })
                        Box(left + room * 0.4f + side * 1.5f, y, back, 0.45f, 0.5f, 0.45f, dark);
                    break;
                default:
                    // A sofa
                    Box(left + 0.6f, y, back, 0.9f, 0.45f, 2.2f, cloth);
                    Box(left + 0.25f, y + 0.45f, back, 0.25f, 0.5f, 2.2f, cloth);
                    break;
            }
            if (Random.Chance(0.7f))
                Shelf(left + 0.25f, -back, 1.8f, 90f);
            Box(middle, y + 0.01f, -back * 0.8f, 2.2f, 0.02f, 1.6f, cloth, -1, 0f, false);

            void Shelf(float x, float z, float length, float yaw)
            {
                At(x, y, z, yaw, () =>
                {
                    Box(0f, 0f, 0f, length, 2f, 0.4f, dark);
                    for (int row = 0; row < 3; row++)
                    {
                        for (float along = -length / 2f + 0.3f; along < length / 2f - 0.1f; along += 0.5f)
                        {
                            int color = Paint(Random.Pick(0xB8763B, 0xA33B32, 0xD9C48A, 0x4F7A56, 0x46688F, 0xE0DACB));
                            Slab(along, 0.25f + row * 0.6f, -0.2f, 0.36f, Random.Range(0.2f, 0.42f), 0.05f, color);
                        }
                    }
                });
            }
        }

        #endregion

        #region Roofs

        private void Top(CityStyle style, int roof, int wall, float width, float depth, float y, bool canStand)
        {
            switch (style.Roof)
            {
                case CityRoof.Gable:
                    Box(0f, y, 0f, width + 0.8f, 0.25f, depth + 0.8f, style.Trim, -1, 0f, false);
                    Gable(0f, y + 0.25f, 0f, width + 0.8f, depth + 0.8f, depth * 0.34f, roof, PlainOf(wall));
                    Only(CityDetail.Near, () =>
                    {
                        Chimney(-width * 0.32f, y + depth * 0.2f, depth * 0.12f);
                        if (Random.Chance(0.5f))
                            Chimney(width * 0.34f, y + depth * 0.2f, -depth * 0.1f);
                        Box(0f, y + 0.25f + depth * 0.34f, 0f, width + 0.8f, 0.2f, 0.35f, style.Trim, -1, 0f, false);
                    });
                    break;
                case CityRoof.Hip:
                    Box(0f, y, 0f, width + 1f, 0.25f, depth + 1f, style.Trim, -1, 0f, false);
                    Taper(0f, y + 0.25f, 0f, width + 1f, depth + 1f, depth * 0.3f, Math.Max(0f, width - depth), 0f, roof);
                    Only(CityDetail.Near, () => Chimney(width * 0.18f, y + depth * 0.14f, depth * 0.15f));
                    break;
                case CityRoof.Mansard:
                    Box(0f, y, 0f, width + 0.6f, 0.35f, depth + 0.6f, style.Trim, -1, 0f, false);
                    Taper(0f, y + 0.35f, 0f, width, depth, 3.4f, width - 1f, depth - 2.4f, roof);
                    Taper(0f, y + 3.75f, 0f, width - 1f, depth - 2.4f, 0.75f, width - 1.4f, 0.6f, Paint(0x8A949C));
                    Box(0f, y + 3.65f, 0f, width - 0.8f, 0.14f, depth - 2.2f, style.Trim, -1, 0f, false);
                    for (int side = 0; side < 2; side++)
                    {
                        At(0f, y, 0f, side * 180f, () =>
                        {
                            for (float x = -width / 2f + 2.6f; x < width / 2f - 2f; x += 3.6f)
                            {
                                Box(x, 0.5f, -depth / 2f + 1f, 1.3f, 1.9f, 1.6f, style.Trim, roof, 0f, false);
                                Box(x, 0.8f, -depth / 2f + 0.1f, 0.9f, 1.3f, 0.06f, Paint(0x33424A), -1, 0f, false);
                                Only(CityDetail.Near, () =>
                                {
                                    Gable(x, 2.4f, -depth / 2f + 1f, 1.9f, 1.6f, 0.6f, roof, style.Trim, 90f, false);
                                    Slab(x, 0.8f, -depth / 2f + 0.07f, 0.06f, 1.3f, 0.05f, style.Trim, false, false);
                                    Slab(x, 1.5f, -depth / 2f + 0.07f, 0.9f, 0.06f, 0.05f, style.Trim, false, false);
                                });
                            }
                        });
                    }
                    {
                        // Walls of chimneys at the ends, with a row of clay pots
                        bool isBrick = Random.Chance(0.5f);
                        foreach (float end in new[] { -1f, 1f })
                        {
                            if (end > 0f && Random.Chance(0.35f))
                                continue;
                            float at = end * (width / 2f - 0.5f), deep = depth * Random.Range(0.3f, 0.5f), high = Random.Range(1.4f, 2.4f), z = depth * Random.Range(-0.12f, 0.12f);
                            Box(at, y, z, 0.8f, 3.6f + high, deep, isBrick ? Brick(0xB08A6C) : PlainOf(wall));
                            Box(at, y + 3.6f + high, z, 1f, 0.14f, deep + 0.2f, style.Trim, -1, 0f, false);
                            Only(CityDetail.Near, () =>
                            {
                                for (float along = -deep / 2f + 0.35f; along < deep / 2f - 0.2f; along += 0.52f)
                                    Round(at, y + 3.7f + high, z + along, 5, Paint(0xB5603C), false, 0.16f, 0f, 0.12f, 0.6f);
                            });
                        }
                        // The lines between the sheets of zinc
                        Only(CityDetail.Near, () =>
                        {
                            foreach (float side in new[] { 0f, 180f })
                            {
                                At(0f, y, 0f, side, () =>
                                {
                                    for (float x = -width / 2f + 2f; x < width / 2f - 1.4f; x += 1.2f)
                                        Beam(new V3(x, 3.82f, -depth / 2f + 1.3f), new V3(x, 4.5f, -0.35f), 0.06f, 0.06f, style.Trim, false);
                                });
                            }
                        });
                    }
                    break;
                default:
                {
                    // A low wall around the roof, and some machines
                    int side = PlainOf(wall);
                    foreach (int s in new[] { -1, 1 })
                    {
                        Box(0f, y, s * (depth / 2f - 0.15f), width, 0.95f, 0.3f, side, style.Trim, 0f, canStand);
                        Box(s * (width / 2f - 0.15f), y, 0f, 0.3f, 0.95f, depth - 0.6f, side, style.Trim, 0f, canStand);
                    }
                    if (Random.Chance(0.6f))
                        Box(-width * 0.25f, y, depth * 0.24f, 2.6f, 1.3f, 1.6f, Paint(0xB9BCBB), -1, 0f, canStand);
                    if (Random.Chance(style.Tanks))
                        WaterTank(-width * 0.22f, y, -depth * 0.18f);
                    if (!canStand && Random.Chance(0.6f))
                        Box(width * 0.2f, y, depth * 0.1f, 3.4f, 2.6f, 3.6f, side, style.Trim, 0f, false);
                    Only(CityDetail.Near, () =>
                    {
                        if (Random.Chance(0.6f))
                            Antenna(-width * 0.4f, y, depth * 0.38f);
                        if (Random.Chance(0.5f))
                            Dish(-width * 0.38f, y + 0.9f, -depth / 2f + 0.3f);
                    });
                    break;
                }
            }
        }

        private void Chimney(float x, float y, float z)
        {
            Box(x, y, z, 0.8f, 3f, 1.2f, Brick(0xA0654C));
            Box(x, y + 3f, z, 1f, 0.15f, 1.4f, Paint(0xB9B2A4), -1, 0f, false);
            foreach (float side in new[] { -0.3f, 0.3f })
                Round(x, y + 3.1f, z + side, 6, Paint(0xB5603C), false, 0.16f, 0f, 0.12f, 0.6f);
        }

        /// <summary>
        /// A barrel on legs.
        /// </summary>
        private void WaterTank(float x, float y, float z)
        {
            int wood = Planks(0x7A5A3E), steel = Paint(0x4A4643);
            foreach (float sx in new[] { -1.1f, 1.1f })
            {
                foreach (float sz in new[] { -1.1f, 1.1f })
                    Box(x + sx, y, z + sz, 0.2f, 2.6f, 0.2f, steel);
            }
            Box(x, y + 2.5f, z, 3f, 0.2f, 3f, steel, -1, 0f, false);
            Solid(x, y + 2.7f, z, 2.8f, 3.2f, 2.8f);
            Round(x, y + 2.7f, z, 10, wood, false, 1.6f, 0f, 1.6f, 3f, 1.7f, 3f, 0f, 4.3f);
        }

        private void Antenna(float x, float y, float z)
        {
            int metal = Paint(0x6B6E70);
            Box(x, y, z, 0.07f, 3.4f, 0.07f, metal);
            for (int i = 0; i < 4; i++)
                Box(x, y + 2.3f + i * 0.3f, z, 1.3f - i * 0.22f, 0.04f, 0.04f, metal, -1, 0f, false);
        }

        private void Dish(float x, float y, float z)
        {
            Solid(x, y, z, 0.6f, 1.1f, 0.4f);
            Round(x, y, z, 6, Paint(0x8D8F90), false, 0.05f, 0f, 0.05f, 0.5f);
            Beam(new V3(x, y + 0.7f, z), new V3(x, y + 0.75f, z - 0.12f), 0.8f, 0.8f, Paint(0xDADAD5), false);
        }

        #endregion
    }
}
