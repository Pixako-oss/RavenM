using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// The strongest gun ship: three turrets of three guns each, small turrets along its sides, and a high tower over the bridge.
    /// </summary>
    public static class Battleship
    {
        private const int HULL = 0x7F888E, PLATE = 0x788187, HOUSE = 0x8C969C, DARK = 0x5E676C, DECK = 0x565F64, WOOD = 0x8F7B5C, SEAM = 0x7E6C50;

        private const float HALF = 80f, BEAM = 11.2f, MAIN = 5f, FIRST = 8f, SECOND = 10.9f, THIRD = 13.6f, ROOF = 16.3f, GUNS = 1.7f;
        private const int STEPS = 40;

        /// <summary>
        /// The height of the deck. It rises towards the bow.
        /// </summary>
        private static float DeckY(float z) => MAIN + 3.2f * (float)Math.Pow(CityMath.Clamp((z - 26f) / 54f, 0f, 1f), 1.8);

        private static float Edge(float z) => Width((z + HALF) / (2f * HALF), BEAM, 0.54f, 1.9f);

        private static float Width(float s, float beam, float straight, float round)
        {
            float bow = s <= straight ? 1f : 1f - (float)Math.Pow((s - straight) / (1f - straight), round);
            return beam * Math.Max(0f, bow) * CityMath.Lerp(0.62f, 1f, CityMath.Smooth(0f, 0.34f, s));
        }

        private static V3 Spot(int step, int level)
        {
            float s = step / (float)STEPS, deck = DeckY(-HALF + 2f * HALF * s);
            switch (level)
            {
                case 0: return new V3(Width(s, 3.5f, 0.6f, 2f), -5f + 2f * CityMath.Smooth(0.22f, 0f, s), CityMath.Lerp(-74f, 68f, s));
                case 1: return new V3(Width(s, 9.6f, 0.36f, 1.5f), -3.7f + 1.5f * CityMath.Smooth(0.2f, 0f, s), CityMath.Lerp(-76f, 70f, s));
                case 2: return new V3(Width(s, 10.9f, 0.4f, 1.6f), -0.35f, CityMath.Lerp(-78.6f, 72.5f, s));
                case 3: return new V3(Width(s, 11.1f, 0.41f, 1.6f), 0.45f, CityMath.Lerp(-79f, 73.3f, s));
                case 4: return new V3(Width(s, BEAM, 0.48f, 1.8f), deck * 0.62f, CityMath.Lerp(-79.6f, 76.6f, s));
                default: return new V3(Width(s, BEAM, 0.54f, 1.9f), deck, CityMath.Lerp(-HALF, HALF, s));
            }
        }

        public static VehicleModel Build()
        {
            var b = new ModelBuilder("battleship", "Battleship");
            b.Hull(STEPS, 5, Spot, (i, level) => level < 2 ? ModelBuilder.RUST : level == 2 ? ModelBuilder.BLACK : level == 4 && i >= 27 && i <= 28 ? ModelBuilder.TEAM : (i * 7 + level * 3) % 5 < 2 ? PLATE : HULL,
                deck: Mark.NONE, solids: 14);
            Deck(b);
            Turrets(b);
            Houses(b);
            Tower(b);
            Rear(b);
            b.Model.BoardingHeight = MAIN;
            foreach (float z in new[] { -58f, -33f, -5f, 18f, 40f })
                ModelBuilder.Both(s => b.HullLadder(Spot, STEPS, 5, s, z, DeckY(z), ModelBuilder.YELLOW));
            return b.Finish();
        }

        private static void Deck(ModelBuilder b)
        {
            // Planks, with a steel deck for a helicopter at the back
            const float PAD = -66f;
            var marks = new List<Mark>();
            for (float x = -9.6f; x < 10f; x += 1.6f)
                marks.Add(ModelBuilder.Line(x, -55f, x, 24f, 0.1f, SEAM));
            marks.Add(ModelBuilder.Rect(0f, -67.5f, 30f, 25f, DECK));
            marks.AddRange(ModelBuilder.Ring(0f, PAD, 5f, 0.3f, 0xC9CDC9, DECK, 24));
            marks.Add(ModelBuilder.Line(-1.3f, PAD - 1.8f, -1.3f, PAD + 1.8f, 0.45f, 0xC9CDC9));
            marks.Add(ModelBuilder.Line(1.3f, PAD - 1.8f, 1.3f, PAD + 1.8f, 0.45f, 0xC9CDC9));
            marks.Add(ModelBuilder.Line(-1.3f, PAD, 1.3f, PAD, 0.45f, 0xC9CDC9));
            b.ShipDeck(Spot, STEPS, 5, WOOD, 24f, marks);
            ModelBuilder.Both(s =>
            {
                V3 At(float z) => new V3(s * (Edge(z) - 0.12f), DeckY(z), z);
                b.Rail(HOUSE, new[] { -79.7f, -74f, -67f, -60f, -52f, -44f, -35f, -26f, -17f, -8f, 1f, 9f, 17f, 25f, 32f, 39f, 46f, 52f, 58f, 63f, 67.5f, 71.5f, 74.5f, 77f }.Select(At).ToArray());
                foreach (float z in new[] { -73f, -50f, -28f, 26f, 56f, 66f })
                    b.Bollards(s * (Edge(z) - 0.8f), DeckY(z), z);
            });
            b.Rail(HOUSE, new V3(-6.8f, MAIN, -79.75f), new V3(-3.4f, MAIN, -79.75f));
            b.Rail(HOUSE, new V3(-1.4f, MAIN, -79.75f), new V3(6.8f, MAIN, -79.75f));
            // A step at the back to climb on board from a boat or the water
            b.Block(0f, 0.25f, -80f, 8f, 0.14f, 2f, DARK, solid: true);
            b.Stairs(2.4f, 0.39f, -80.8f, 1.1f, MAIN - 0.39f + 0.02f, 4.8f, DARK, HOUSE, -90f, false);
            b.Bar(0f, MAIN, -79.5f, 0f, MAIN + 4f, -80f, 0.1f, HOUSE);
            b.Block(0f, MAIN + 2.7f, -81.1f, 0.02f, 1.25f, 2.1f, ModelBuilder.TEAM);
            b.HullNumber("61", Spot, STEPS, 4, 5, 56f, 5.1f, 2.4f);
        }

        private static void Turrets(ModelBuilder b)
        {
            b.Winch(-1.9f, DeckY(65f), 65f, 1.3f);
            b.Winch(1.9f, DeckY(65f), 65f, 1.3f);
            b.Detail(() => ModelBuilder.Both(s =>
            {
                b.Bar(s * 1.9f, DeckY(65.6f) + 0.12f, 65.6f, s * 1.5f, DeckY(70.5f) + 0.08f, 70.5f, 0.2f, ModelBuilder.BLACK);
                b.Anchor(s, z => b.HullSpot(Spot, STEPS, 4, 5, s, z, 5.8f), 68.5f, 1.6f);
            }));
            b.Bar(0f, DeckY(78f), 78f, 0f, DeckY(78f) + 2.8f, 78.1f, 0.08f, HOUSE);
            ModelBuilder.Both(s => b.Bar(new V3(0f, DeckY(63f) + 0.45f, 62.9f), new V3(s * 5f, DeckY(60f) + 0.45f, 60f), 0.1f, 1f, HULL));

            // The second turret shoots over the first one.
            float first = DeckY(50f), second = DeckY(34.5f);
            b.Round(0f, first - 0.6f, 50f, 18, DARK, (4f, 0f), (4f, 1.1f));
            b.GunHouse("gun_front", 0f, first + 0.5f, 50f, 0f, 3, GUNS, HOUSE, DARK);
            b.Round(0f, second - 0.4f, 34.5f, 18, HOUSE, (4.3f, 0f), (4f, 4.1f), (4f, 4.3f));
            b.Solid(0f, second, 34.5f, 6.8f, 3.7f, 6.8f);
            b.GunHouse("gun_high", 0f, second + 3.9f, 34.5f, 0f, 3, GUNS, HOUSE, DARK);
            b.Round(0f, MAIN - 0.1f, -43f, 18, DARK, (4f, 0f), (4f, 1f));
            b.GunHouse("gun_back", 0f, MAIN + 0.9f, -43f, 180f, 3, GUNS, HOUSE, DARK);
        }

        private static IEnumerable<Mark> PortHoles(float from, float to, float y, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float x = CityMath.Lerp(from, to, i / (count - 1f));
                yield return ModelBuilder.Disc(x, y, 0.26f, DARK, 10);
                yield return ModelBuilder.Disc(x, y, 0.18f, ModelBuilder.GLASS, 10);
            }
        }

        private static void Houses(ModelBuilder b)
        {
            // The first floor, from z = -27 to 24
            b.Block(0f, MAIN - 0.2f, -1.5f, 17f, FIRST - MAIN + 0.2f, 51f, HOUSE, 16.6f, 50f, -0.3f, DECK, true, marks: side =>
                side == BlockSide.Front ? PortHoles(-6f, 6f, 2f, 7) : side == BlockSide.Right || side == BlockSide.Left ? PortHoles(-22f, 22f, 2f, 19) : null);
            ModelBuilder.Both(s => b.Door(s * 5.5f, MAIN, -27f, DARK));
            b.Stairs(-2.5f, MAIN, -31.2f, 1.5f, FIRST - MAIN + 0.02f, 4.3f, DARK, HOUSE);
            b.Rail(HOUSE, new V3(-1.65f, FIRST, -26.6f), new V3(8.15f, FIRST, -26.6f), new V3(8.15f, FIRST, 22.9f), new V3(-8.15f, FIRST, 22.9f), new V3(-8.15f, FIRST, -26.6f), new V3(-3.35f, FIRST, -26.6f));

            // The second one, from z = -20 to 20
            b.Block(0f, FIRST, 0f, 9.6f, SECOND - FIRST, 40f, HOUSE, 9.5f, 39.4f, -0.2f, DECK, true, marks: side =>
                side == BlockSide.Front ? PortHoles(-3.2f, 3.2f, 1.8f, 4) : side == BlockSide.Right || side == BlockSide.Left ? PortHoles(-17f, 17f, 1.8f, 14) : null);
            b.Door(-2.5f, FIRST, -20f, DARK);
            b.Stairs(3.5f, FIRST, -23.9f, 1.3f, SECOND - FIRST + 0.02f, 4f, DARK, HOUSE);
            b.Rail(HOUSE, new V3(4.25f, SECOND, -19.6f), new V3(4.6f, SECOND, -19.6f), new V3(4.6f, SECOND, 7.9f));
            b.Rail(HOUSE, new V3(2.75f, SECOND, -19.6f), new V3(-4.6f, SECOND, -19.6f), new V3(-4.6f, SECOND, 7.9f));

            // The third one, from z = 8 to 19, and the bridge on top of it
            b.Block(0f, SECOND, 13.5f, 8.2f, THIRD - SECOND, 11f, HOUSE, 8.2f, 10.6f, -0.2f, DECK, true, marks: side =>
                side == BlockSide.Front ? PortHoles(-2.7f, 2.7f, 1.6f, 4) : side == BlockSide.Right || side == BlockSide.Left ? PortHoles(-3.5f, 3.5f, 1.6f, 4) : null);
            b.Door(0f, SECOND, 8f, DARK);
            b.Stairs(-3f, SECOND, 4.1f, 1.3f, THIRD - SECOND + 0.02f, 4f, DARK, HOUSE);
            b.Rail(HOUSE, new V3(-2.25f, THIRD, 8.2f), new V3(4f, THIRD, 8.2f), new V3(4f, THIRD, 9.5f));
            b.Rail(HOUSE, new V3(-3.75f, THIRD, 8.2f), new V3(-4f, THIRD, 8.2f), new V3(-4f, THIRD, 9.5f));
            b.Bridge(THIRD, 3.8f, 10f, 18f, ROOF - THIRD, 7f, HOUSE, DARK, DECK);
            b.Seat(ModelSeatKind.Passenger, 6f, THIRD, 11.7f, 60f);
            b.Seat(ModelSeatKind.Passenger, -6f, THIRD, 11.7f, -60f);

            ModelBuilder.Both(s =>
            {
                string side = s > 0f ? "right" : "left";
                // Turrets against smaller ships, and fast guns between them
                foreach (var (name, z) in new[] { ("side_front_", 15f), ("side_back_", -10f) })
                {
                    b.Round(s * 6.6f, FIRST, z, 12, DARK, (1.25f, 0f), (1.25f, 0.3f));
                    b.GunHouse(name + side, s * 6.6f, FIRST + 0.3f, z, s * 90f, 2, 0.58f, HOUSE, DARK);
                }
                b.AutoCannon("cannon_" + side, s * 6.7f, FIRST, 3f, s * 90f, HOUSE);
                b.AutoCannon("cannon_back_" + side, s * 6.7f, FIRST, -22.5f, s * 110f, HOUSE);
                b.MachineGun("gun_" + side, s * 4.2f, SECOND, -6.2f, s * 90f, HULL);
                b.Rafts(s * 7.6f, FIRST, 9f, 3, 0f);
                b.Rafts(s * 7.6f, FIRST, -4f, 3, 0f);
                b.ShipBoat(s * 6.5f, FIRST, -16.6f, 0.85f);
                b.Detail(() =>
                {
                    b.Block(s * 8.6f, MAIN + 0.5f, 6f, 0.3f, 0.9f, 0.7f, 0xA8382E);
                    b.Block(s * 8.6f, MAIN + 0.4f, -14f, 0.3f, 1.1f, 1.5f, DARK);
                });
            });
        }

        private static void Tower(ModelBuilder b)
        {
            const float Y = ROOF + 0.2f, Z = 13.6f;
            b.Block(0f, Y, Z, 5.2f, 4.2f, 5.4f, HOUSE, 4f, 4f, -0.3f, DARK, true, marks: side =>
                side == BlockSide.Top || side == BlockSide.Bottom ? null : ModelBuilder.Row(-1.3f, 1.3f, 3.1f, 3, 0.8f, 0.6f, ModelBuilder.GLASS));
            // A gallery around it
            b.Block(0f, Y + 4.2f, Z - 0.3f, 5.6f, 0.2f, 5.6f, DARK, top: DECK);
            b.Rail(HOUSE, new V3(2.7f, Y + 4.4f, Z - 3f), new V3(2.7f, Y + 4.4f, Z + 2.4f), new V3(-2.7f, Y + 4.4f, Z + 2.4f), new V3(-2.7f, Y + 4.4f, Z - 3f), new V3(2.7f, Y + 4.4f, Z - 3f));
            b.Block(0f, Y + 4.4f, Z - 0.3f, 3.4f, 3f, 3.4f, HOUSE, 2.8f, 2.8f, solid: true, marks: side =>
                side == BlockSide.Top || side == BlockSide.Bottom ? null : new[] { ModelBuilder.Rect(0f, 2f, 2.3f, 0.6f, ModelBuilder.GLASS) });
            b.Rangefinder(0f, Y + 7.4f, Z - 0.3f, 8.4f, HOUSE, DARK);
            ModelBuilder.Both(s =>
            {
                b.Round(s * 3.1f, Y, Z + 3.4f, 8, HOUSE, (0.35f, 0f), (0.3f, 0.5f));
                b.Round(s * 3.1f, Y + 0.5f, Z + 3.4f, 12, ModelBuilder.WHITE, (0.4f, 0f), (0.62f, 0.28f), (0.65f, 0.6f), (0.5f, 1f), (0.22f, 1.2f));
            });
            // Two funnels, and a mast between them
            b.Funnel(0f, SECOND, -0.9f, 4.2f, 9f, 6.2f, HOUSE);
            b.Funnel(0f, SECOND, -12.2f, 4f, 8.4f, 5.8f, HOUSE);
            b.Mast(0f, ROOF + 0.2f, 9.3f, 16f, 0.9f, HOUSE);
            b.Block(0f, ROOF + 8.6f, 8.6f, 1.4f, 0.14f, 2f, DARK);
            b.Radar("radar", 0f, ROOF + 8.7f, 8.2f, 4.2f, 1.5f, HOUSE);
        }

        private static void Rear(ModelBuilder b)
        {
            // The tower behind the funnels
            b.Block(-0.6f, SECOND, -17.6f, 3.2f, 3.4f, 2.9f, HOUSE, 2.6f, 2.4f, solid: true);
            b.Rangefinder(-0.6f, SECOND + 3.4f, -17.6f, 5f, HOUSE, DARK);
            ModelBuilder.Both(s =>
            {
                b.MachineGun(s > 0f ? "gun_back_right" : "gun_back_left", s * 8f, MAIN, -54f, s * 115f, HULL);
                b.Seat(ModelSeatKind.Passenger, s * 4f, MAIN, -57f, 180f);
                for (float z = -50f; z < 0f; z += 24f)
                    b.Vent(s * 9.6f, MAIN, z, HOUSE, s * 90f, 1.2f);
            });
            // A crane for boats and planes
            b.Round(3.4f, MAIN, -76.5f, 10, HOUSE, (0.7f, 0f), (0.5f, 1.2f), (0.42f, 4.6f));
            b.Solid(3.4f, MAIN, -76.5f, 1f, 4.6f, 1f);
            V3 foot = new V3(3.4f, MAIN + 1.6f, -76.5f), end = new V3(3.4f, MAIN + 7.2f, -84.5f), top = new V3(3.4f, MAIN + 4.6f, -76.5f);
            b.Bar(foot + new V3(0.35f, 0f, 0f), end, 0.16f, 0.22f, ModelBuilder.YELLOW);
            b.Bar(foot - new V3(0.35f, 0f, 0f), end, 0.16f, 0.22f, ModelBuilder.YELLOW);
            b.Bar(top, end, 0.06f, 0.06f, ModelBuilder.BLACK);
            b.Bar(end, end - new V3(0f, 3.4f, 0f), 0.05f, 0.05f, ModelBuilder.BLACK);
            b.Block(end.X, end.Y - 3.9f, end.Z, 0.3f, 0.5f, 0.3f, ModelBuilder.STEEL);
        }
    }
}
