using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    /// <summary>
    /// The small things that stand on sidewalks and squares.
    /// </summary>
    public partial class CityBuilder
    {
        /// <summary>
        /// A clump of leaves that isn't quite round.
        /// </summary>
        private void Leaves(float x, float y, float z, float radius, int color)
        {
            const int SIDES = 7;
            float start = Random.Range(0f, 50f);
            var rings = new V3[4, SIDES];
            float[] heights = { -0.62f, -0.1f, 0.45f, 0.82f }, widths = { 0.62f, 1f, 0.86f, 0.4f };
            for (int ring = 0; ring < 4; ring++)
            {
                for (int i = 0; i < SIDES; i++)
                {
                    float angle = start + 360f * (i + ring * 0.5f) / SIDES, r = radius * widths[ring] * Random.Range(0.86f, 1.12f);
                    rings[ring, i] = World(x + CityMath.Cos(angle) * r, y + radius * (heights[ring] + Random.Range(-0.08f, 0.08f)), z + CityMath.Sin(angle) * r);
                }
            }
            V3 top = World(x, y + radius * 0.98f, z), bottom = World(x, y - radius * 0.72f, z);
            for (int i = 0; i < SIDES; i++)
            {
                int next = (i + 1) % SIDES;
                for (int ring = 0; ring < 3; ring++)
                {
                    Face(color, rings[ring, i], rings[ring + 1, i], rings[ring + 1, i], rings[ring, next], false);
                    Face(color, rings[ring, next], rings[ring + 1, i], rings[ring + 1, i], rings[ring + 1, next], false);
                }
                Face(color, rings[3, i], top, top, rings[3, next], false);
                Face(color, bottom, rings[0, i], rings[0, i], rings[0, next], false);
            }
        }

        public void Lamp(float x, float z)
        {
            int kind = LampKind;
            Small(x, z, () => OnGround(x, z, Random.Range(0, 4) * 90f, () =>
            {
                int metal = Paint(kind == 0 ? 0x26302C : 0x55595B), light = Paint(0xF6EBC4);
                if (kind == 0)
                {
                    // An old one with two lanterns
                    Round(0f, 0f, 0f, 8, metal, false, 0.3f, 0f, 0.26f, 0.35f, 0.16f, 0.5f, 0.13f, 1.1f, 0.07f, 1.25f, 0.06f, 3.9f);
                    Solid(0f, 0f, 0f, 0.35f, 4f, 0.35f);
                    Box(0f, 3.6f, 0f, 1.5f, 0.07f, 0.07f, metal, -1, 0f, false);
                    foreach (float side in new[] { -0.75f, 0f, 0.75f })
                    {
                        float y = side == 0f ? 3.9f : 3.65f;
                        Round(side, y, 0f, 6, light, false, 0.12f, 0f, 0.2f, 0.42f);
                        Round(side, y + 0.42f, 0f, 6, metal, false, 0.25f, 0f, 0.05f, 0.2f, 0.03f, 0.3f);
                    }
                    return;
                }
                Round(0f, 0f, 0f, 6, metal, false, 0.16f, 0f, 0.08f, 6f);
                Solid(0f, 0f, 0f, 0.3f, 6f, 0.3f);
                Beam(new V3(0f, 5.9f, 0f), new V3(0f, 6.35f, -1.5f), 0.1f, 0.1f, metal, false);
                Box(0f, 6.25f, -1.75f, 0.32f, 0.12f, 0.75f, metal, -1, 0f, false);
                Box(0f, 6.2f, -1.75f, 0.24f, 0.06f, 0.6f, light, -1, 0f, false);
            }));
            Mark(x, z, 1f, 1f, 0f, PROP);
        }

        /// <summary>
        /// 0 for old lanterns, 1 for modern lamps
        /// </summary>
        public int LampKind = 1;

        public void Bench(float x, float z, float yaw)
        {
            OnGround(x, z, yaw, () =>
            {
                int wood = Planks(0x6E7F4E), iron = Paint(0x26302C);
                Solid(0f, 0f, 0f, 2f, 0.5f, 0.55f);
                for (int i = 0; i < 3; i++)
                    Box(0f, 0.44f, -0.2f + i * 0.18f, 2f, 0.05f, 0.15f, wood, -1, 0f, false);
                for (int i = 0; i < 2; i++)
                    Box(0f, 0.62f + i * 0.2f, 0.27f + i * 0.04f, 2f, 0.15f, 0.05f, wood, -1, 0f, false);
                foreach (float side in new[] { -0.8f, 0.8f })
                {
                    Box(side, 0f, 0f, 0.08f, 0.44f, 0.5f, iron, -1, 0f, false);
                    Box(side, 0.44f, 0.3f, 0.08f, 0.5f, 0.05f, iron, -1, 0f, false);
                }
            });
            Mark(x, z, 2.6f, 1f, yaw, PROP);
        }

        public void Bin(float x, float z, float yaw)
        {
            OnGround(x, z, yaw, () =>
            {
                int green = Paint(0x3F5C45);
                Round(0f, 0f, 0f, 8, green, false, 0.24f, 0f, 0.3f, 0.85f, 0.33f, 0.86f, 0.33f, 0.95f, 0.2f, 1.02f);
                Solid(0f, 0f, 0f, 0.5f, 1f, 0.5f);
            });
            Mark(x, z, 1f, 1f, yaw, PROP);
        }

        public void TrafficLight(float x, float z, float yaw)
        {
            OnGround(x, z, yaw, () =>
            {
                int dark = Paint(0x2A2D2F);
                Round(0f, 0f, 0f, 6, dark, false, 0.11f, 0f, 0.07f, 3.4f);
                Solid(0f, 0f, 0f, 0.25f, 3.4f, 0.25f);
                Box(0f, 2.5f, -0.18f, 0.36f, 1f, 0.24f, dark, -1, 0f, false);
                int[] lights = { 0x4C9A56, 0xD9A93A, 0xC23B30 };
                for (int i = 0; i < 3; i++)
                    Box(0f, 2.58f + i * 0.3f, -0.32f, 0.2f, 0.2f, 0.05f, Paint(lights[i]), -1, 0f, false);
            });
            Mark(x, z, 0.8f, 0.8f, yaw, PROP);
        }

        public void Bicycles(float x, float z, float yaw)
        {
            OnGround(x, z, yaw, () =>
            {
                int metal = Paint(0x55595B), tire = Paint(0x232425);
                Solid(0f, 0f, 0f, 3f, 0.9f, 1.4f);
                for (int bike = 0; bike < 4; bike++)
                {
                    float at = (bike - 1.5f) * 0.75f;
                    int frame = Paint(Random.Pick(0xA33B32, 0x3E5F96, 0x4F7A56, 0xD9A93A, 0xDAD9D3));
                    foreach (float end in new[] { -0.52f, 0.52f })
                        Wheel(at, 0.33f, end, 0.33f, 1f, tire, metal);
                    Beam(new V3(at, 0.33f, 0.52f), new V3(at, 0.8f, 0.2f), 0.05f, 0.05f, frame, false);
                    Beam(new V3(at, 0.33f, -0.52f), new V3(at, 0.95f, -0.38f), 0.05f, 0.05f, frame, false);
                    Beam(new V3(at, 0.78f, 0.2f), new V3(at, 0.8f, -0.4f), 0.05f, 0.05f, frame, false);
                    Beam(new V3(at, 0.33f, 0.05f), new V3(at, 0.8f, -0.4f), 0.05f, 0.05f, frame, false);
                    Box(at, 0.86f, 0.22f, 0.14f, 0.06f, 0.26f, tire, -1, 0f, false);
                    Box(at, 0.94f, -0.4f, 0.5f, 0.04f, 0.05f, tire, -1, 0f, false);
                    Beam(new V3(at + 0.2f, 0f, 0f), new V3(at + 0.2f, 0.75f, 0f), 0.05f, 0.05f, metal, false);
                }
            });
            Mark(x, z, 3.4f, 2f, yaw, PROP);
        }

        public void Planter(float x, float z, float yaw)
        {
            OnGround(x, z, yaw, () =>
            {
                int stone = Concrete(0xBDB6A6);
                Taper(0f, -0.1f, 0f, 1.5f, 1.5f, 0.85f, 1.8f, 1.8f, stone, Paint(0x5A4636), 0f, false);
                Solid(0f, 0f, 0f, 1.7f, 0.8f, 1.7f);
                Leaves(0f, 1.15f, 0f, 0.75f, Paint(0x55763F));
                for (int i = 0; i < 6; i++)
                {
                    float angle = i * 60f;
                    Box(CityMath.Sin(angle) * 0.6f, 0.72f, CityMath.Cos(angle) * 0.6f, 0.24f, 0.24f, 0.24f, Paint(Random.Pick(0xC4434B, 0xD9789A, 0xE0B23F)), -1, angle, false);
                }
            });
            Mark(x, z, 2.2f, 2.2f, yaw, PROP);
        }

        /// <summary>
        /// A round column with posters.
        /// </summary>
        public void PosterColumn(float x, float z)
        {
            OnGround(x, z, Random.Range(0f, 90f), () =>
            {
                int green = Paint(0x2F4A3C);
                Round(0f, 0f, 0f, 12, green, false, 0.85f, 0f, 0.85f, 0.45f, 0.72f, 0.5f, 0.72f, 2.9f, 0.95f, 3f, 0.95f, 3.25f, 0.6f, 3.6f, 0.15f, 4f, 0f, 4.4f);
                Solid(0f, 0f, 0f, 1.4f, 3.6f, 1.4f);
                for (int i = 0; i < 6; i++)
                    At(0f, 0f, 0f, i * 60f, () => Slab(0f, 0.7f, -0.66f, 0.62f, Random.Range(1.6f, 2f), 0.09f, Paint(Random.Pick(0xE2C65A, 0xC4544A, 0x4A7FA3, 0xEDE6D3, 0xD98A4A, 0x6E9A78)), true));
            });
            Mark(x, z, 2.2f, 2.2f, 0f, PROP);
        }

        /// <summary>
        /// A stand for newspapers.
        /// </summary>
        public void Kiosk(float x, float z, float yaw)
        {
            OnGround(x, z, yaw, () =>
            {
                int green = Paint(0x2F4A3C), light = Paint(0xE8E1CC);
                Box(0f, -0.1f, 0.5f, 3.2f, 2.7f, 1.4f, green);
                Box(0f, 0f, -0.45f, 3f, 0.9f, 0.6f, green);
                Taper(0f, 2.6f, 0f, 4f, 3.2f, 0.7f, 1.4f, 0.8f, green, -1, 0f, false);
                Slab(0f, 2.25f, -1.35f, 3.6f, 0.4f, 0.08f, light);
                Letters("NEWS", 0f, 2.3f, -1.45f, 0.3f, green);
                for (int row = 0; row < 3; row++)
                {
                    for (int i = 0; i < 6; i++)
                        Slab(-1.2f + i * 0.48f, row == 0 ? 0.92f : 0.75f + row * 0.62f, row == 0 ? -0.3f : -0.2f, 0.38f, row == 0 ? 0.04f : 0.5f, row == 0 ? 0.4f : 0.04f, Paint(Random.Pick(0xE2C65A, 0xC4544A, 0x4A7FA3, 0xEDE6D3, 0xD98A4A)));
                }
            });
            Mark(x, z, 4f, 3.2f, yaw, PROP);
        }

        /// <summary>
        /// The iron entrance of the metro, with stairs that end at a door.
        /// </summary>
        public void Metro(float x, float z, float yaw, string name = "METRO")
        {
            OnGround(x, z, yaw, () =>
            {
                int iron = Paint(0x3E6B52), stone = Paint(0xBDB6A6), dark = Paint(0x1C1E1F);
                foreach (float side in new[] { -1.6f, 1.6f })
                {
                    Box(side, -0.1f, 0f, 0.3f, 1.15f, 5f, stone);
                    Solid(side, 1f, -2.4f, 0.2f, 2.6f, 0.2f);
                    Round(side, 1f, -2.4f, 6, iron, false, 0.12f, 0f, 0.07f, 1f, 0.06f, 2.4f);
                    Round(side, 3.4f, -2.4f, 6, Paint(0xE8843A), false, 0.1f, 0f, 0.24f, 0.2f, 0.1f, 0.5f);
                }
                Box(0f, -0.1f, 2.4f, 3.5f, 1.15f, 0.3f, stone);
                // Drawn steps, as the ground has no holes
                for (int i = 0; i < 7; i++)
                    Box(0f, 0.02f, -2f + i * 0.6f, 2.9f, 0.03f, 0.5f, Paint(i < 2 ? 0x8E897C : i < 4 ? 0x605D55 : 0x33322F), -1, 0f, false);
                Box(0f, 0.02f, 2f, 2.9f, 0.04f, 0.5f, dark, -1, 0f, false);
                Slab(0f, 2.55f, -2.35f, 3.2f, 0.6f, 0.1f, iron);
                Letters(name, 0f, 2.65f, -2.46f, 0.4f, Paint(0xF2E9C4));
                At(0f, 0f, -2.4f, 180f, () => Letters(name, 0f, 2.65f, -0.06f, 0.4f, Paint(0xF2E9C4)));
            });
            Mark(x, z, 4f, 6f, yaw, PROP);
        }

        public void BusStop(float x, float z, float yaw)
        {
            OnGround(x, z, yaw, () =>
            {
                int metal = Paint(0x4A5054), glass = Paint(0x9DB6BE);
                Box(0f, 0.15f, 0.7f, 3.8f, 2.05f, 0.06f, glass);
                foreach (float side in new[] { -1.9f, 1.9f })
                    Box(side, 0f, 0.7f, 0.1f, 2.4f, 0.1f, metal);
                Box(0f, 2.35f, 0.1f, 4.2f, 0.12f, 1.7f, metal);
                Box(-0.4f, 0.42f, 0.45f, 2.2f, 0.08f, 0.4f, metal);
                Box(1.85f, 0.2f, 0.1f, 0.14f, 1.9f, 1.1f, Paint(0xD9A93A));
            });
            Mark(x, z, 4.6f, 2.4f, yaw, PROP);
        }

        /// <summary>
        /// Puts something on every sidewalk now and then.
        /// </summary>
        public void Sidewalks(float spacing, params Action<float, float, float>[] things)
        {
            foreach (var road in Roads)
            {
                float since = Random.Range(0f, spacing);
                for (int i = 1; i + 1 < road.Path.Count; i++)
                {
                    since += Flat(road.Path[i - 1], road.Path[i]);
                    if (since < spacing)
                        continue;
                    since = Random.Range(0f, spacing * 0.4f);
                    int side = Random.Chance(0.5f) ? 1 : -1;
                    float yaw = Direction(road.Path[i - 1].X, road.Path[i - 1].Z, road.Path[i + 1].X, road.Path[i + 1].Z);
                    float away = side * (road.Width / 2f + 1.9f), x = road.Path[i].X + CityMath.Cos(yaw) * away, z = road.Path[i].Z - CityMath.Sin(yaw) * away;
                    if (x * x + z * z < 330f * 330f && IsFree(x, z, 3.2f, 3.6f, yaw, RESERVED | BUILT | PROP | ROAD))
                        // Its front looks at the road.
                        Small(x, z, () => Random.Pick(things)(x, z, yaw + (side > 0 ? 90f : -90f)));
                }
            }
        }

        /// <summary>
        /// Lights on the corners where wide roads meet.
        /// </summary>
        public void TrafficLights()
        {
            for (int index = 0; index < Roads.Count; index++)
            {
                var road = Roads[index];
                if (road.Width < 12f)
                    continue;
                for (int i = 1; i + 1 < road.Path.Count; i++)
                {
                    if (OnOtherRoad(road.Path[i], index) || !OnOtherRoad(road.Path[i + 1], index) && !OnOtherRoad(road.Path[i - 1], index))
                        continue;
                    float yaw = Direction(road.Path[i - 1].X, road.Path[i - 1].Z, road.Path[i + 1].X, road.Path[i + 1].Z);
                    float side = OnOtherRoad(road.Path[i + 1], index) ? 1f : -1f;
                    float away = side * (road.Width / 2f + 0.8f), x = road.Path[i].X + CityMath.Cos(yaw) * away, z = road.Path[i].Z - CityMath.Sin(yaw) * away;
                    if (IsFree(x, z, 0.6f, 0.6f, 0f, BUILT | PROP | ROAD))
                        Small(x, z, () => TrafficLight(x, z, yaw + (side > 0f ? 0f : 180f)));
                }
            }
        }
    }
}
