using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    public enum CityTree
    {
        Round,
        /// <summary>A spruce</summary>
        Pine,
        /// <summary>With coconuts</summary>
        Palm,
        Acacia,
        Poplar,
        Blossom,
        Bush,
        /// <summary>Pale and spotted bark, as in the avenues of Paris and London</summary>
        Plane,
        Birch,
        Willow,
        Cypress,
        /// <summary>A pine like an umbrella</summary>
        StonePine,
        /// <summary>A bent pine with flat cushions</summary>
        CloudPine,
        DatePalm,
        /// <summary>Very tall and thin</summary>
        FanPalm,
        Eucalyptus,
        /// <summary>Wide, with roots that hang from its branches</summary>
        Banyan,
        /// <summary>Flat and red</summary>
        Flame,
        Ginkgo,
        Olive,
        /// <summary>Without leaves, in winter</summary>
        Bare,
        /// <summary>A plant with a few very large leaves</summary>
        Banana,
        Fern,
        Agave,
        Cactus,
        /// <summary>Tall, for dense forests</summary>
        Oak,
        /// <summary>A tall spruce for dense forests</summary>
        Fir,
        /// <summary>Very tall, with its leaves high up</summary>
        Giant,
    }

    /// <summary>
    /// What grows on the ground of a map.
    /// </summary>
    public class CityMeadow
    {
        /// <summary>The height of the grass in meters</summary>
        public float Height = 0.34f;
        /// <summary>Tufts for each square meter</summary>
        public float Density = 1.5f;
        public int[] Flowers = { 0xF2EFE2, 0xE9CF4F };
        /// <summary>How many of the tufts have a flower</summary>
        public float Blooming = 0.06f;
        /// <summary>Larger plants between the grass</summary>
        public CityTree[] Plants = { CityTree.Bush };
        /// <summary>How many of these there are on 100 square meters</summary>
        public float Planted = 0.12f;
        /// <summary>Makes the grass higher in some places, such as on fields. 1 for the usual height</summary>
        public Func<float, float, float> Grown;
    }

    /// <summary>
    /// Trees and other plants.
    /// </summary>
    public partial class CityBuilder
    {
        private readonly Dictionary<CityTree, CityTree[]> flora = new Dictionary<CityTree, CityTree[]>();

        /// <summary>
        /// How many leaves stick out of the trees. Lower for maps with large woods.
        /// </summary>
        public float Lushness = 1f;

        /// <summary>
        /// The colors of <see cref="CityTree.Blossom"/>.
        /// </summary>
        public int[] Blossoms = { 0xE7AEBF, 0xEFC2CE, 0xDE9BB0 };

        public CityMeadow Meadow = new CityMeadow();

        /// <summary>
        /// Plants one of these wherever the other kind is asked for. A kind that is there twice is used twice as often.
        /// </summary>
        public void Grows(CityTree instead, params CityTree[] kinds) => flora[instead] = kinds;

        public int Foliage(int color, int accent = -1) => Material(CityTexture.Leaves, color, accent == -1 ? Tone(color, 1.45f) : accent, 2.3f);
        private int Needles(int color) => Material(CityTexture.Needles, color, Tone(color, 1.4f), 1.5f);
        private int Bark(int color) => Material(CityTexture.Bark, color, Tone(color, 0.74f), 0.9f);

        /// <summary>
        /// A lighter or darker version of a color.
        /// </summary>
        private static int Tone(int color, float light)
        {
            int Part(int shift) => (int)CityMath.Clamp(((color >> shift) & 255) * light, 0f, 255f) << shift;
            return Part(16) | Part(8) | Part(0);
        }

        /// <summary>
        /// A plant that stands on something.
        /// </summary>
        public void PotPlant(CityTree kind, float x, float z, float y, float size)
        {
            int seed = Random.Range(0, int.MaxValue);
            var usual = Random;
            Random = new CityRandom(seed);
            At(x, Height(x, z) + y, z, 0f, () => Only(CityDetail.Near, () => Grow(kind, size, -1)));
            Random = usual;
        }

        public void Tree(CityTree kind, float x, float z, float size = 1f, int leaves = -1, bool isNarrow = false)
        {
            size *= Random.Range(0.85f, 1.2f);
            if (flora.TryGetValue(kind, out var kinds))
                kind = Random.Pick(kinds);
            if (isNarrow && kind == CityTree.Banyan)
                kind = CityTree.Round;
            float yaw = Random.Range(0f, 360f), trunk = TrunkOf(kind) * size;
            int seed = Random.Range(0, int.MaxValue);
            OnGround(x, z, yaw, () =>
            {
                if (trunk > 0f)
                {
                    float height = kind == CityTree.Cactus ? 2f * size : 2.6f * size;
                    AddBox(new CityBox { Center = World(0f, height / 2f, 0f), Size = new V3(trunk * 2f, height, trunk * 2f), Yaw = turn });
                }
                // The same tree twice, as it's simple from far away.
                var usual = Random;
                foreach (var when in new[] { CityDetail.Near, CityDetail.Far })
                {
                    if (when == CityDetail.Far && IsSmall(kind))
                        continue;
                    Random = new CityRandom(seed);
                    Only(when, () => Grow(kind, size, leaves));
                }
                Random = usual;
            });
            if (trunk > 0f || kind == CityTree.Bush)
                Mark(x, z, 1.4f, 1.4f, 0f, PROP);
        }

        /// <summary>
        /// A large stone to hide behind.
        /// </summary>
        public void Boulder(float x, float z, float size, int surface)
        {
            OnGround(x, z, Random.Range(0f, 360f), () =>
            {
                float wide = size * Random.Range(0.85f, 1.2f), high = size * Random.Range(0.6f, 0.95f);
                Solid(0f, -0.4f, 0f, wide * 1.5f, high * 1.25f, wide * 1.5f);
                int seed = Random.Range(0, int.MaxValue);
                var usual = Random;
                foreach (var when in new[] { CityDetail.Near, CityDetail.Far })
                {
                    Random = new CityRandom(seed);
                    Only(when, () =>
                    {
                        Crown(0f, high * 0.25f, 0f, wide, high * 0.8f, surface, 0, 0f, 0.3f);
                        Crown(wide * 0.6f, 0f, wide * 0.3f, wide * 0.6f, high * 0.55f, surface, 0, 0f, 0.3f);
                    });
                }
                Random = usual;
            }, size * 0.9f);
            Mark(x, z, size * 2f, size * 2f, 0f, PROP);
        }

        private static bool IsSmall(CityTree kind) => kind == CityTree.Banana || kind == CityTree.Fern || kind == CityTree.Agave;

        /// <summary>
        /// Half the width of what stops people.
        /// </summary>
        private static float TrunkOf(CityTree kind)
        {
            switch (kind)
            {
                case CityTree.Bush:
                case CityTree.Banana:
                case CityTree.Fern:
                case CityTree.Agave:
                    return 0f;
                case CityTree.Banyan:
                    return 0.6f;
                case CityTree.Giant:
                    return 0.45f;
                case CityTree.Birch:
                case CityTree.Bare:
                case CityTree.Palm:
                case CityTree.FanPalm:
                case CityTree.Flame:
                case CityTree.Acacia:
                case CityTree.Blossom:
                    return 0.22f;
                default:
                    return 0.28f;
            }
        }

        private bool IsSimple => detail == CityDetail.Far;

        private void Grow(CityTree kind, float s, int leaves)
        {
            int Green(params int[] colors) => leaves != -1 ? leaves : Random.Pick(colors);
            switch (kind)
            {
                case CityTree.Oak:
                {
                    int bark = Bark(0x5F4C3C), green = Foliage(Green(0x4B6B36, 0x567A3C, 0x44602F, 0x5F7F3E));
                    float lean = Random.Range(-0.4f, 0.4f) * s, high = Random.Range(3.4f, 4.6f) * s;
                    Limb(0f, -0.5f, 0f, lean, high + 1.5f * s, 0f, 0.3f * s, 0.14f * s, bark);
                    Ring(3, 1.5f * s, (i, x, z) => Crown(x + lean, high + (0.6f + i * 0.5f) * s, z, 2f * s, 1.5f * s, green, 20, 0.8f * s));
                    Crown(lean, high + 3.3f * s, 0f, 1.8f * s, 1.5f * s, green, 20, 0.8f * s);
                    break;
                }
                case CityTree.Giant:
                {
                    int bark = Bark(0x80705E), green = Foliage(Green(0x3B6030, 0x457038, 0x35562C, 0x527C3A));
                    float high = Random.Range(8f, 11f) * s;
                    Limb(0f, -0.5f, 0f, 0f, high, 0f, 0.42f * s, 0.2f * s, bark);
                    for (int i = 0; i < 3; i++)
                        Limb(CityMath.Sin(i * 120f) * 1.1f * s, -0.4f, CityMath.Cos(i * 120f) * 1.1f * s, 0f, 2.4f * s, 0f, 0.16f * s, 0.2f * s, bark);
                    Ring(3, 2.3f * s, (i, x, z) =>
                    {
                        Limb(0f, high - 2f * s, 0f, x, high + 0.2f * s, z, 0.14f * s, 0.07f * s, bark);
                        Crown(x * 1.1f, high + (0.5f + i * 0.35f) * s, z * 1.1f, 2.5f * s, 1.3f * s, green, 22, 0.9f * s);
                    });
                    Crown(0f, high + 1.9f * s, 0f, 2.4f * s, 1.3f * s, green, 20, 0.9f * s);
                    break;
                }
                case CityTree.Fir:
                    Conifer(s, Green(0x2F4F36, 0x35573A, 0x2A4732));
                    break;
                case CityTree.Pine:
                    Spruce(s, Green(0x2F4F36, 0x35573A, 0x2A4732));
                    break;
                case CityTree.Palm:
                    Coconut(s, Green(0x5E7F3A, 0x6B8A42, 0x557838));
                    break;
                case CityTree.DatePalm:
                    Dates(s, Green(0x6C7F48, 0x76884E, 0x62764A));
                    break;
                case CityTree.FanPalm:
                    Fans(s, Green(0x5F7A40, 0x6A8446));
                    break;
                case CityTree.Acacia:
                    Umbrella(s, Bark(0x6A5644), Foliage(Green(0x6E7B3C, 0x7A8443, 0x66763A)), 0.5f);
                    break;
                case CityTree.Flame:
                    Umbrella(s, Bark(0x7A6A58), Foliage(Green(0xC2452A, 0xCF5630), 0x6E8F3C), 0.7f);
                    break;
                case CityTree.Poplar:
                {
                    int green = Foliage(Green(0x4F6B3A, 0x577440));
                    Limb(0f, -0.4f, 0f, 0f, 3f * s, 0f, 0.24f * s, 0.14f * s, Bark(0x6B5D4C));
                    Crown(0f, 2.9f * s, 0f, 0.95f * s, 1.5f * s, green, 24, 0.7f * s);
                    Crown(0f, 5f * s, 0f, 0.9f * s, 1.8f * s, green, 24, 0.7f * s);
                    Crown(0f, 7.2f * s, 0f, 0.6f * s, 1.7f * s, green, 20, 0.6f * s);
                    break;
                }
                case CityTree.Cypress:
                {
                    int green = Foliage(Green(0x2F4A2E, 0x365233), 0x4F6B3F);
                    Limb(0f, -0.4f, 0f, 0f, 1.4f * s, 0f, 0.2f * s, 0.14f * s, Bark(0x6B5644));
                    Crown(0f, 2.7f * s, 0f, 0.72f * s, 2.1f * s, green, 30, 0.6f * s);
                    Crown(0f, 5f * s, 0f, 0.52f * s, 2.6f * s, green, 24, 0.5f * s);
                    break;
                }
                case CityTree.Blossom:
                {
                    int bark = Bark(0x5A4640), pink = Green(Blossoms), petals = Foliage(pink, Tone(pink, 1.15f));
                    Limb(0f, -0.4f, 0f, 0.1f * s, 1.5f * s, 0f, 0.24f * s, 0.18f * s, bark);
                    Ring(5, 1.25f * s, (i, x, z) =>
                    {
                        float y = Random.Range(3f, 3.7f) * s;
                        Limb(0.1f * s, 1.4f * s, 0f, x, y, z, 0.13f * s, 0.05f * s, bark);
                        Crown(x * 1.15f, y + 0.3f * s, z * 1.15f, 1.15f * s, 0.75f * s, petals, 30, 0.6f * s);
                    });
                    Crown(0f, 4.3f * s, 0f, 1.3f * s, 0.85f * s, petals, 30, 0.6f * s);
                    if (!IsSimple)
                    {
                        // What has fallen
                        int flat = Paint(pink);
                        for (int i = 0; i < 26; i++)
                        {
                            float angle = Random.Range(0f, 360f), away = Random.Range(0.3f, 2.4f) * s, x = CityMath.Sin(angle) * away, z = CityMath.Cos(angle) * away;
                            At(x, 0.03f, z, angle, () => Leaf(new V3(0f, 0f, 0f), new V3(0f, 0f, 0.13f), 0.1f, flat, false));
                        }
                    }
                    break;
                }
                case CityTree.Plane:
                    Broad(s, Bark(0xA39A82), Foliage(Green(0x5F7F3C, 0x688842, 0x587838)), 2.9f);
                    break;
                case CityTree.Ginkgo:
                    Broad(s * 0.95f, Bark(0x75685A), Foliage(Green(0xD9B53A, 0xE0C04A, 0xC9B040)), 2.5f);
                    break;
                case CityTree.Olive:
                {
                    int bark = Bark(0x7A6E5E), green = Foliage(Green(0x7C8A66, 0x86946E), 0xA9B38E);
                    Limb(0f, -0.3f, 0f, 0.25f * s, 0.9f * s, 0f, 0.34f * s, 0.24f * s, bark);
                    Ring(3, 0.9f * s, (i, x, z) =>
                    {
                        float y = Random.Range(2f, 2.6f) * s;
                        Limb(0.25f * s, 0.8f * s, 0f, x, y, z, 0.16f * s, 0.06f * s, bark);
                        Crown(x, y + 0.3f * s, z, 1f * s, 0.8f * s, green, 28, 0.5f * s);
                    });
                    break;
                }
                case CityTree.Willow:
                {
                    int bark = Bark(0x6A5A46), green = Foliage(Green(0x7A9644, 0x86A04C));
                    Limb(0f, -0.4f, 0f, 0.2f * s, 2.8f * s, 0f, 0.34f * s, 0.2f * s, bark);
                    Ring(3, 1f * s, (i, x, z) => Limb(0.2f * s, 2.6f * s, 0f, x, 4f * s, z, 0.14f * s, 0.06f * s, bark));
                    Crown(0f, 4.3f * s, 0f, 2f * s, 1.1f * s, green, 40, 0.8f * s);
                    int strands = IsSimple ? 9 : 34;
                    for (int i = 0; i < strands; i++)
                    {
                        float angle = (i + Random.Range(-0.3f, 0.3f)) * 360f / strands, away = Random.Range(1.5f, 2.15f) * s, wide = IsSimple ? 1f * s : 0.36f * s;
                        float low = Random.Range(0.8f, 2f) * s;
                        At(CityMath.Sin(angle) * away, 0f, CityMath.Cos(angle) * away, angle, () =>
                        {
                            Leaf(new V3(0f, 4.4f * s, -0.2f * s), new V3(0f, 2.9f * s, 0.25f * s), wide, green);
                            Leaf(new V3(0f, 2.9f * s, 0.25f * s), new V3(0f, low, 0.2f * s), wide * 0.8f, green, true, 0.3f);
                        });
                    }
                    break;
                }
                case CityTree.Birch:
                {
                    int bark = Material(CityTexture.Birch, 0xE4E0D4, 0x3A3632, 0.8f), green = Foliage(Green(0x8AA048, 0x96A850, 0x7E9644));
                    float lean = Random.Range(-0.3f, 0.3f) * s;
                    Limb(0f, -0.4f, 0f, lean, 5.6f * s, 0f, 0.17f * s, 0.06f * s, bark);
                    for (int i = 0; i < 6; i++)
                    {
                        float angle = i * 137f, y = (2.6f + i * 0.62f) * s, away = (1.05f - i * 0.13f) * s;
                        float x = CityMath.Sin(angle) * away + lean * y / (5.6f * s), z = CityMath.Cos(angle) * away;
                        Limb(lean * y / (5.6f * s), y - 0.5f * s, 0f, x, y, z, 0.05f * s, 0.03f * s, bark);
                        Crown(x, y, z, 0.8f * s, 0.75f * s, green, 18, 0.5f * s);
                    }
                    break;
                }
                case CityTree.Bare:
                {
                    int bark = Random.Chance(0.5f) ? Material(CityTexture.Birch, 0xE4E0D4, 0x3A3632, 0.8f) : Bark(0x54463A);
                    Twigs(new V3(0f, -0.3f, 0f), new V3(0f, 1f, 0f), 2.4f * s, 0.17f * s, IsSimple ? 2 : 4, bark);
                    break;
                }
                case CityTree.Eucalyptus:
                {
                    int bark = Material(CityTexture.Bark, 0xCFC3AE, 0xA88E72, 1.6f), green = Foliage(Green(0x6F8460, 0x7A8E68, 0x667C5A));
                    float lean = Random.Range(0.2f, 0.7f) * s;
                    Limb(0f, -0.4f, 0f, lean, 2.9f * s, 0f, 0.27f * s, 0.2f * s, bark);
                    Ring(4, 1.3f * s, (i, x, z) =>
                    {
                        float y = (4.3f + i * 0.55f) * s;
                        Limb(lean, 2.8f * s, 0f, x, y, z, 0.14f * s, 0.05f * s, bark);
                        Crown(x * 1.1f, y + 0.3f * s, z * 1.1f, 1.1f * s, 0.65f * s, green, 26, 0.62f * s);
                        Crown(x * 0.4f + 0.3f * s, y + 0.9f * s, z * 0.4f, 0.75f * s, 0.5f * s, green, 14, 0.55f * s);
                    });
                    break;
                }
                case CityTree.Banyan:
                {
                    int bark = Bark(0x7C7062), green = Foliage(Green(0x3F6434, 0x486E38, 0x3A5C32));
                    for (int i = 0; i < 4; i++)
                        Limb(CityMath.Sin(i * 90f) * 0.45f * s, -0.4f, CityMath.Cos(i * 90f) * 0.45f * s, CityMath.Sin(i * 90f + 40f) * 0.25f * s, 2f * s, CityMath.Cos(i * 90f + 40f) * 0.25f * s, 0.36f * s, 0.26f * s, bark);
                    Ring(6, 1.7f * s, (i, x, z) =>
                    {
                        float y = Random.Range(3.3f, 4f) * s;
                        Limb(0f, 1.8f * s, 0f, x, y, z, 0.2f * s, 0.08f * s, bark);
                        Crown(x * 1.1f, y + 0.5f * s, z * 1.1f, 1.35f * s, 0.95f * s, green, 32, 0.75f * s);
                        if (IsSimple)
                            return;
                        for (int root = 0; root < 2; root++)
                        {
                            float at = Random.Range(0.45f, 0.95f);
                            Limb(x * at, y * (0.5f + 0.45f * at), z * at, x * at + 0.1f * s, root == 0 ? -0.1f : 1.6f * s, z * at, 0.035f * s, 0.03f * s, bark);
                        }
                    });
                    Crown(0f, 4.9f * s, 0f, 1.7f * s, 1f * s, green, 34, 0.75f * s);
                    break;
                }
                case CityTree.StonePine:
                {
                    int bark = Bark(0x8A5F48), green = Needles(Green(0x46663A, 0x3F5E36));
                    Limb(0f, -0.4f, 0f, 0.2f * s, 4f * s, 0f, 0.27f * s, 0.17f * s, bark);
                    Ring(5, 1.2f * s, (i, x, z) =>
                    {
                        Limb(0.2f * s, 3.8f * s, 0f, x, 5f * s, z, 0.1f * s, 0.05f * s, bark);
                        Crown(x * 1.1f, Random.Range(5.1f, 5.5f) * s, z * 1.1f, 1.15f * s, 0.5f * s, green, 24, 0.6f * s);
                    });
                    Crown(0f, 5.8f * s, 0f, 1.3f * s, 0.5f * s, green, 24, 0.6f * s);
                    break;
                }
                case CityTree.CloudPine:
                {
                    int bark = Bark(0x6E5340), green = Needles(Green(0x3E6038, 0x46683C, 0x385834));
                    V3 a = new V3(0f, -0.3f, 0f), b = new V3(0.55f * s, 1.5f * s, 0f), c = new V3(-0.1f * s, 2.9f * s, 0.25f * s), d = new V3(0.35f * s, 4.2f * s, 0f);
                    Limb(a, b, 0.27f * s, 0.2f * s, bark);
                    Limb(b, c, 0.2f * s, 0.14f * s, bark);
                    Limb(c, d, 0.14f * s, 0.07f * s, bark);
                    void Cushion(V3 from, float x, float y, float z, float radius)
                    {
                        Limb(from, new V3(x, y, z) * s, 0.09f * s, 0.05f * s, bark);
                        Crown(x * s, (y + 0.15f) * s, z * s, radius * s, 0.36f * s, green, 24, 0.5f * s);
                    }
                    Cushion(b, 1.7f, 2f, 0.2f, 0.95f);
                    Cushion(b, 0.5f, 2.3f, -1.2f, 0.85f);
                    Cushion(c, -1.3f, 3.1f, 0.5f, 1f);
                    Cushion(c, 0.1f, 3.4f, 1.3f, 0.8f);
                    Cushion(d, 0.35f, 4.3f, 0f, 1.15f);
                    break;
                }
                case CityTree.Bush:
                {
                    int color = Green(0x4C6B3B, 0x55763F, 0x5E7D45), green = Foliage(color);
                    Crown(0f, 0.5f * s, 0f, 0.85f * s, 0.68f * s, green, 30, 0.42f * s);
                    Crown(0.6f * s, 0.35f * s, 0.25f * s, 0.55f * s, 0.48f * s, green, 16, 0.38f * s);
                    if (IsSimple || leaves != -1 || !Random.Chance(0.35f))
                        break;
                    int flower = Paint(Random.Pick(0xE9E4D6, 0xD76A8A, 0xC4434B, 0xE0B23F));
                    for (int i = 0; i < 16; i++)
                    {
                        float angle = Random.Range(0f, 360f), up = Random.Range(0.2f, 1f), flat = (float)Math.Sqrt(1f - up * up * 0.8f);
                        At(CityMath.Sin(angle) * flat * 0.9f * s, (0.5f + up * 0.7f) * s, CityMath.Cos(angle) * flat * 0.9f * s, angle, () =>
                            Leaf(new V3(0f, 0f, -0.07f), new V3(0f, 0f, 0.07f), 0.14f, flower));
                    }
                    break;
                }
                case CityTree.Banana:
                {
                    int green = Foliage(Green(0x4F8038, 0x5B8C3E), 0x86AE58);
                    Fronds(0f, 0.1f * s, 0f, 9, 1.5f * s, 1.3f * s, 0.5f * s, green, 0.55f);
                    break;
                }
                case CityTree.Fern:
                    Fronds(0f, 0.05f, 0f, 11, 0.85f * s, 0.5f * s, 0.24f * s, Foliage(Green(0x4A7A38, 0x578640)), 0.35f);
                    break;
                case CityTree.Agave:
                {
                    int green = Paint(Green(0x7F9C86, 0x8AA48A)), light = Paint(Tone(0x7F9C86, 1.2f));
                    for (int i = 0; i < 18; i++)
                    {
                        float up = i < 9 ? 0.45f : 0.95f, angle = i * 40f + (i < 9 ? 0f : 20f);
                        At(0f, 0f, 0f, angle, () => Leaf(new V3(0f, 0.05f, 0.05f), new V3(0f, up * 0.75f * s, (1.05f - up * 0.5f) * s), 0.2f * s, i % 2 == 0 ? green : light, true, 0.05f));
                    }
                    break;
                }
                case CityTree.Cactus:
                {
                    int green = Material(CityTexture.Bark, Green(0x5C8250, 0x547A4A), 0x3E5E38, 0.5f);
                    Limb(0f, -0.2f, 0f, 0f, 2.5f * s, 0f, 0.22f * s, 0.2f * s, green);
                    Crown(0f, 2.5f * s, 0f, 0.2f * s, 0.2f * s, green, 0, 0f);
                    int arms = Random.Range(1, 4);
                    for (int i = 0; i < arms; i++)
                    {
                        float angle = i * 150f, y = Random.Range(0.9f, 1.4f) * s, x = CityMath.Sin(angle) * 0.6f * s, z = CityMath.Cos(angle) * 0.6f * s;
                        Limb(0f, y, 0f, x, y + 0.15f * s, z, 0.13f * s, 0.13f * s, green);
                        Limb(x, y + 0.05f * s, z, x, y + 0.95f * s, z, 0.13f * s, 0.12f * s, green);
                        Crown(x, y + 0.95f * s, z, 0.12f * s, 0.12f * s, green, 0, 0f);
                    }
                    break;
                }
                default:
                    Broad(s, Bark(0x5F4C3C), Foliage(Green(0x4F7038, 0x5A7D3F, 0x486834, 0x547A36)), 2.2f);
                    break;
            }
        }

        #region Kinds

        /// <summary>
        /// A large tree with a round crown.
        /// </summary>
        private void Broad(float s, int bark, int leaves, float trunk)
        {
            Limb(0f, -0.4f, 0f, 0f, trunk * s, 0f, 0.31f * s, 0.2f * s, bark);
            Ring(4, 1.05f * s, (i, x, z) =>
            {
                float y = (trunk + Random.Range(0.8f, 1.5f)) * s;
                Limb(0f, (trunk - 0.25f) * s, 0f, x, y, z, 0.14f * s, 0.06f * s, bark);
                Crown(x * 1.1f, y + 0.15f * s, z * 1.1f, 1.25f * s, 1.2f * s, leaves, 46, 0.66f * s);
            });
            Limb(0f, (trunk - 0.1f) * s, 0f, 0f, (trunk + 1.8f) * s, 0f, 0.17f * s, 0.07f * s, bark);
            Crown(0f, (trunk + 2.3f) * s, 0f, 1.45f * s, 1.3f * s, leaves, 50, 0.66f * s);
        }

        /// <summary>
        /// A tree that is flat on top, as in the savanna.
        /// </summary>
        private void Umbrella(float s, int bark, int leaves, float thick)
        {
            Limb(0f, -0.4f, 0f, 0.15f * s, 1.5f * s, 0f, 0.24f * s, 0.18f * s, bark);
            Ring(5, 1.6f * s, (i, x, z) =>
            {
                float y = Random.Range(3.5f, 4.2f) * s;
                Limb(0.15f * s, 1.4f * s, 0f, x * 0.5f, y * 0.68f, z * 0.5f, 0.13f * s, 0.08f * s, bark);
                Limb(x * 0.5f, y * 0.68f, z * 0.5f, x, y, z, 0.08f * s, 0.04f * s, bark);
                Crown(x * 1.1f, y + 0.15f * s, z * 1.1f, 1.35f * s, thick * 0.8f * s, leaves, 26, 0.6f * s);
            });
            Crown(0f, 4.6f * s, 0f, 1.7f * s, thick * s, leaves, 30, 0.6f * s);
        }

        private void Spruce(float s, int color)
        {
            int green = Needles(color), dark = Needles(Tone(color, 0.6f)), snow = HasSnow ? Paint(0xEDF1F4) : -1;
            Limb(0f, -0.4f, 0f, 0f, 2.2f * s, 0f, 0.25f * s, 0.16f * s, Bark(0x5B4636));
            int tiers = IsSimple ? 3 : 7, points = IsSimple ? 4 : 9;
            for (int tier = 0; tier < tiers; tier++)
            {
                float at = tier / (float)tiers, low = CityMath.Lerp(1.1f, 6.7f, at) * s, radius = CityMath.Lerp(2.1f, 0.55f, at) * s, high = low + (IsSimple ? 2.8f : 1.5f) * s;
                float start = Random.Range(0f, 360f);
                V3 top = World(0f, high, 0f), under = World(0f, low + 0.35f * s, 0f);
                V3 Tip(int i)
                {
                    float angle = start + i * 180f / points, reach = radius * (i % 2 == 0 ? 1f : 0.68f), y = low + (i % 2 == 0 ? -0.12f : 0.2f) * s;
                    return World(CityMath.Sin(angle) * reach, y, CityMath.Cos(angle) * reach);
                }
                for (int i = 0; i < points * 2; i++)
                {
                    V3 a = Tip(i), b = Tip(i + 1), slope = (a + b) * 0.5f - World(0f, low, 0f), normal = (slope.Normalized + new V3(0f, 0.7f, 0f)).Normalized;
                    Soft(green, b, top, top, a, normal);
                    if (IsSimple)
                        continue;
                    Soft(dark, a, under, under, b, new V3(0f, -1f, 0f));
                    if (snow != -1 && i % 2 == 0)
                    {
                        // Lies on the branches
                        V3 up = new V3(0f, 0.05f, 0f), middle = World(0f, low + (high - low) * 0.8f, 0f);
                        V3 before = V3.Lerp(Tip(i == 0 ? points * 2 - 1 : i - 1), a, 0.45f), after = V3.Lerp(b, a, 0.45f);
                        Soft(snow, V3.Lerp(after, middle, 0.12f) + up, V3.Lerp(a, middle, 0.75f) + up, V3.Lerp(before, middle, 0.12f) + up, a + up, (normal + new V3(0f, 1f, 0f)).Normalized);
                    }
                }
            }
        }

        /// <summary>
        /// A spruce with few corners, as there are thousands of them.
        /// </summary>
        private void Conifer(float s, int color)
        {
            int green = Needles(color), dark = Needles(Tone(color, 0.55f)), snow = HasSnow ? Paint(0xE6ECF1) : -1;
            float tall = Random.Range(0.85f, 1.25f) * s;
            Limb(0f, -0.5f, 0f, 0f, 3.4f * tall, 0f, 0.26f * s, 0.17f * s, Bark(0x5B4636));
            int tiers = IsSimple ? 3 : 5, points = IsSimple ? 5 : 7;
            for (int tier = 0; tier < tiers; tier++)
            {
                float at = tier / (float)tiers, low = CityMath.Lerp(1.9f, 9.6f, at) * tall, radius = CityMath.Lerp(2.4f, 0.5f, at) * s, high = low + (IsSimple ? 4.2f : 3f) * tall, start = Random.Range(0f, 360f);
                V3 top = World(0f, high, 0f), under = World(0f, low + 0.5f * s, 0f);
                V3 Tip(float i)
                {
                    float angle = start + i * 360f / points;
                    return World(CityMath.Sin(angle) * radius, low, CityMath.Cos(angle) * radius);
                }
                for (int i = 0; i < points; i++)
                {
                    V3 a = Tip(i), b = Tip(i + 1), middle = V3.Lerp((a + b) * 0.5f, under, 0.3f), up = new V3(0f, 0.6f, 0f);
                    V3 N(V3 tip) => ((tip - World(0f, low, 0f)).Normalized + up).Normalized;
                    if (IsSimple)
                    {
                        Soft(snow != -1 && i % 2 == 0 ? snow : green, b, top, top, a, N(b), N(middle), N(middle), N(a));
                        continue;
                    }
                    // The edge goes in between the tips.
                    Soft(green, middle, top, top, a, N(middle), N(a), N(a), N(a));
                    Soft(green, b, top, top, middle, N(b), N(b), N(b), N(middle));
                    Soft(dark, a, under, under, b, new V3(0f, -1f, 0f));
                    if (snow != -1)
                    {
                        V3 above = new V3(0f, 0.06f, 0f), left = V3.Lerp(V3.Lerp(a, Tip(i - 1), 0.35f), under, 0.2f), right = V3.Lerp(V3.Lerp(a, b, 0.35f), under, 0.2f);
                        Soft(snow, right + above, V3.Lerp(a, top, 0.55f) + above * 2f, V3.Lerp(a, top, 0.55f) + above * 2f, a + above, (N(a) + up).Normalized);
                        Soft(snow, a + above, V3.Lerp(a, top, 0.55f) + above * 2f, V3.Lerp(a, top, 0.55f) + above * 2f, left + above, (N(a) + up).Normalized);
                    }
                }
            }
        }

        /// <summary>
        /// Adds the corners of something round once, and not again for each side. Forests would be too heavy otherwise.
        /// </summary>
        private int Corner(CityMesh mesh, int surface, V3 spot, V3 normal, float u, float v)
        {
            if (surface >= PALETTE_OFFSET)
            {
                int cell = surface - PALETTE_OFFSET;
                u = (cell % CityTextures.PALETTE_CELLS + 0.5f) / CityTextures.PALETTE_CELLS;
                v = (cell / CityTextures.PALETTE_CELLS + 0.5f) / CityTextures.PALETTE_CELLS;
            }
            else
            {
                u /= Map.Materials[surface].Width;
                v /= Map.Materials[surface].Height;
            }
            mesh.Vertices.Add(spot);
            mesh.Normals.Add(normal);
            mesh.UV.Add(u);
            mesh.UV.Add(v);
            return mesh.Vertices.Count - 1;
        }

        private static void Corners(CityMesh mesh, int a, int b, int c)
        {
            mesh.Triangles.Add(a);
            mesh.Triangles.Add(b);
            mesh.Triangles.Add(c);
        }

        /// <summary>
        /// Does snow lie on the branches?
        /// </summary>
        public bool HasSnow;

        private void Twigs(V3 from, V3 way, float length, float radius, int left, int bark)
        {
            V3 to = from + way * length;
            Limb(from, to, radius, radius * 0.62f, bark);
            if (HasSnow && !IsSimple && left < 4 && Math.Abs(way.Y) < 0.85f)
            {
                V3 up = new V3(0f, radius * 0.8f, 0f);
                Leaf(from + up, to + up * 0.7f, radius * 1.5f, Paint(0xEDF1F4), false);
            }
            if (left <= 1)
                return;
            int count = left == 4 ? 4 : 3;
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < count; i++)
            {
                float angle = start + i * 360f / count + Random.Range(-25f, 25f), spread = Random.Range(0.5f, 0.85f);
                var next = (way + new V3(CityMath.Sin(angle) * spread, Random.Range(0f, 0.25f), CityMath.Cos(angle) * spread)).Normalized;
                Twigs(V3.Lerp(from, to, i == 0 ? 1f : Random.Range(0.7f, 1f)), next, length * Random.Range(0.55f, 0.72f), radius * 0.55f, left - 1, bark);
            }
        }

        private void Coconut(float s, int color)
        {
            int bark = Bark(0x8F7E68), green = Paint(color), light = Paint(Tone(color, 1.22f));
            float bend = Random.Range(0.3f, 1.3f) * s, height = 7.3f * s;
            int parts = IsSimple ? 2 : 6;
            V3 At(float t) => new V3(bend * t * t, height * t - 0.3f * (1f - t), 0f);
            for (int i = 0; i < parts; i++)
                Limb(At(i / (float)parts), At((i + 1f) / parts), CityMath.Lerp(0.25f, 0.15f, i / (float)parts) * s, CityMath.Lerp(0.22f, 0.14f, i / (float)parts) * s, bark);
            V3 top = At(1f);
            Feathers(top, IsSimple ? 6 : Lushness < 1f ? 12 : 15, 3.3f * s, 0.95f * s, 0.85f * s, 0.62f * s, green, light);
            if (IsSimple)
                return;
            for (int i = 0; i < 5; i++)
                Crown(top.X + CityMath.Sin(i * 72f) * 0.24f * s, top.Y - 0.2f * s, CityMath.Cos(i * 72f) * 0.24f * s, 0.15f * s, 0.18f * s, Paint(i % 2 == 0 ? 0x7A8A3C : 0x8A6A42), 0, 0f);
        }

        private void Dates(float s, int color)
        {
            int bark = Bark(0x7D6A52), old = Bark(0x6A563F), green = Paint(color), light = Paint(Tone(color, 1.2f));
            float height = 5.8f * s;
            int rings = IsSimple ? 1 : 9;
            // The ends of old leaves stick out all around.
            for (int i = 0; i < rings; i++)
                Limb(0f, i == 0 ? -0.3f : height * i / rings, 0f, 0f, height * (i + 1f) / rings, 0f, 0.25f * s, (IsSimple ? 0.27f : 0.34f) * s, i % 2 == 0 ? bark : old);
            var top = new V3(0f, height, 0f);
            Feathers(top, IsSimple ? 9 : 18, 2.7f * s, 1.1f * s, 0.95f * s, 0.5f * s, green, light);
            if (IsSimple)
                return;
            for (int i = 0; i < 4; i++)
                Crown(CityMath.Sin(i * 90f) * 0.45f * s, height - 0.55f * s, CityMath.Cos(i * 90f) * 0.45f * s, 0.16f * s, 0.34f * s, Paint(0xB5702E), 0, 0f);
        }

        private void Fans(float s, int color)
        {
            int green = Paint(color), light = Paint(Tone(color, 1.2f)), straw = Foliage(0x9A8258);
            float height = 10.5f * s;
            Limb(0f, -0.3f, 0f, 0.15f * s, height * 0.5f, 0f, 0.26f * s, 0.17f * s, Bark(0x8A7762));
            Limb(0.15f * s, height * 0.5f, 0f, 0f, height, 0f, 0.17f * s, 0.14f * s, Bark(0x8A7762));
            // Dead leaves that hang around the trunk
            Crown(0f, height - 0.75f * s, 0f, 0.42f * s, 0.8f * s, straw, 14, 0.4f * s);
            int count = IsSimple ? 9 : 22, blades = IsSimple ? 2 : 6;
            for (int i = 0; i < count; i++)
            {
                float angle = i * 137.5f, up = CityMath.Lerp(-0.35f, 0.95f, i / (float)count), flat = (float)Math.Sqrt(1f - up * up), reach = 0.75f * s;
                this.At(CityMath.Sin(angle) * flat * reach, height + up * reach, CityMath.Cos(angle) * flat * reach, angle, () =>
                {
                    if (!IsSimple)
                        Leaf(new V3(0f, -up * reach, -flat * reach), new V3(0f, 0f, 0f), 0.05f * s, green);
                    for (int blade = 0; blade < blades; blade++)
                    {
                        float side = (blade + 0.5f) / blades * 2f - 1f, turned = side * 80f, length = (1.05f - 0.3f * Math.Abs(side)) * s, outwards = CityMath.Cos(turned) * length;
                        Leaf(new V3(0f, 0f, 0f), new V3(CityMath.Sin(turned) * length, outwards * up - 0.18f * s, outwards * flat), (IsSimple ? 0.7f : 0.3f) * s, blade % 2 == 0 ? green : light, true, 0.1f);
                    }
                });
            }
        }

        /// <summary>
        /// Leaves like feathers, which hang down at their ends.
        /// </summary>
        private void Feathers(V3 top, int count, float length, float rise, float fall, float wide, int dark, int light)
        {
            int parts = IsSimple ? 2 : Lushness < 1f ? 6 : 9;
            for (int i = 0; i < count; i++)
            {
                // Young leaves are in the middle and stand upright.
                float young = (i * 0.618f) % 1f, angle = i * 137.5f + Random.Range(-8f, 8f), reach = length * CityMath.Lerp(1f, 0.72f, young), up = rise * CityMath.Lerp(0.2f, 2.3f, young), down = fall * CityMath.Lerp(1.6f, 0.9f, young);
                At(top.X, top.Y, top.Z, angle, () =>
                {
                    V3 Rib(float t) => new V3(0f, up * CityMath.Sin(t * 110f) - down * t * t * t * 1.4f, reach * (t - 0.18f * t * t * t));
                    for (int part = 0; part < parts; part++)
                    {
                        float t = part / (float)parts, next = (part + 1f) / parts;
                        float width = wide * (IsSimple ? 0.8f : CityMath.Lerp(0.55f, 1f, CityMath.Sin(t * 150f + 20f))) * (part == parts - 1 ? 0.6f : 1f);
                        V3 a = Rib(t), b = Rib(next);
                        foreach (float side in new[] { -1f, 1f })
                        {
                            V3 tip = V3.Lerp(a, b, 1.9f) + new V3(side * width, -width * 0.35f, 0f), behind = V3.Lerp(a, b, 1.45f) + new V3(side * width * 0.95f, -width * 0.37f, 0f);
                            Both(part % 2 == 0 ? dark : light, World(a), World(behind), World(tip), World(b), new V3(0f, 1f, 0f));
                        }
                    }
                });
            }
        }

        /// <summary>
        /// Whole leaves that bend outwards from one spot.
        /// </summary>
        private void Fronds(float x, float y, float z, int count, float height, float reach, float width, int surface, float droop)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = i * 137.5f, high = height * Random.Range(0.7f, 1.05f), far = reach * Random.Range(0.75f, 1.1f);
                At(x, y, z, angle, () =>
                {
                    V3 a = new V3(0f, 0f, 0.05f), b = new V3(0f, high * 0.75f, far * 0.35f), c = new V3(0f, high, far * 0.75f), d = new V3(0f, high * (1f - droop), far * 1.2f);
                    Fold(a, b, width * 0.25f, width, surface);
                    Fold(b, c, width, width * 0.9f, surface);
                    Fold(c, d, width * 0.9f, 0.02f, surface);
                });
            }

            void Fold(V3 from, V3 to, float w0, float w1, int color)
            {
                foreach (float side in new[] { -1f, 1f })
                {
                    V3 e0 = new V3(side * w0 / 2f, w0 * 0.14f, 0f), e1 = new V3(side * w1 / 2f, w1 * 0.14f, 0f);
                    Both(color, World(from), World(from + e0), World(to + e1), World(to), new V3(0f, 1f, 0f));
                }
            }
        }

        #endregion

        #region Parts

        private void Ring(int count, float radius, Action<int, float, float> build)
        {
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < count; i++)
            {
                float angle = start + i * 360f / count, away = radius * Random.Range(0.85f, 1.15f);
                build(i, CityMath.Sin(angle) * away, CityMath.Cos(angle) * away);
            }
        }

        /// <summary>
        /// A piece whose light doesn't come from its own direction, so that many of them look like one soft shape.
        /// </summary>
        private void Soft(int surface, V3 a, V3 b, V3 c, V3 d, V3 normal) => Soft(surface, a, b, c, d, normal, normal, normal, normal);

        private void Soft(int surface, V3 a, V3 b, V3 c, V3 d, V3 na, V3 nb, V3 nc, V3 nd)
        {
            if (stage == Stage.Plan)
                return;
            if (b.X == c.X && b.Y == c.Y && b.Z == c.Z)
            {
                Triangle(surface, a, b, d, na, nb, nd);
                return;
            }
            var mesh = Face(surface, a, b, c, d, false);
            if (mesh == null)
                return;
            int first = mesh.Normals.Count - 4;
            mesh.Normals[first] = na;
            mesh.Normals[first + 1] = nb;
            mesh.Normals[first + 2] = nc;
            mesh.Normals[first + 3] = nd;
        }

        private void Triangle(int surface, V3 a, V3 b, V3 c, V3 na, V3 nb, V3 nc)
        {
            var mesh = MeshFor(surface, (a + b + c) * (1f / 3f));
            int first = mesh.Vertices.Count;
            mesh.Vertices.Add(a);
            mesh.Vertices.Add(b);
            mesh.Vertices.Add(c);
            mesh.Normals.Add(na);
            mesh.Normals.Add(nb);
            mesh.Normals.Add(nc);
            for (int i = 0; i < 3; i++)
                mesh.Triangles.Add(first + i);
            float u0, v0, u1, v1, u2, v2;
            if (surface >= PALETTE_OFFSET)
            {
                int cell = surface - PALETTE_OFFSET;
                u0 = u1 = u2 = (cell % CityTextures.PALETTE_CELLS + 0.5f) / CityTextures.PALETTE_CELLS;
                v0 = v1 = v2 = (cell / CityTextures.PALETTE_CELLS + 0.5f) / CityTextures.PALETTE_CELLS;
            }
            else
            {
                var material = Map.Materials[surface];
                u0 = v0 = v2 = 0f;
                u2 = (c - a).Length / material.Width;
                u1 = u2 / 2f;
                v1 = (b - (a + c) * 0.5f).Length / material.Height;
            }
            mesh.UV.Add(u0);
            mesh.UV.Add(v0);
            mesh.UV.Add(u1);
            mesh.UV.Add(v1);
            mesh.UV.Add(u2);
            mesh.UV.Add(v2);
        }

        private void Both(int surface, V3 a, V3 b, V3 c, V3 d, V3 normal)
        {
            Soft(surface, a, b, c, d, normal);
            Soft(surface, d, c, b, a, normal);
        }

        /// <summary>
        /// A flat leaf that can be seen from both sides. `end` is the width of its tip, as a part of the whole width.
        /// </summary>
        private void Leaf(V3 from, V3 to, float width, int surface, bool both = true, float end = 1f)
        {
            float half = width / 2f;
            V3 a = World(from.X - half, from.Y, from.Z), b = World(to.X - half * end, to.Y, to.Z);
            V3 c = World(to.X + half * end, to.Y, to.Z), d = World(from.X + half, from.Y, from.Z), up = new V3(0f, 1f, 0f);
            if (both)
                Both(surface, a, b, c, d, up);
            else
                Soft(surface, a, b, c, d, up);
        }

        private void Limb(float ax, float ay, float az, float bx, float by, float bz, float r0, float r1, int surface) => Limb(new V3(ax, ay, az), new V3(bx, by, bz), r0, r1, surface);

        /// <summary>
        /// A round piece of wood between two spots.
        /// </summary>
        private void Limb(V3 from, V3 to, float r0, float r1, int surface)
        {
            V3 a = World(from), b = World(to), way = (b - a).Normalized;
            V3 right = V3.Cross(way, Math.Abs(way.Y) > 0.9f ? new V3(1f, 0f, 0f) : new V3(0f, 1f, 0f)).Normalized, front = V3.Cross(right, way);
            int sides = IsSimple ? 3 : r0 > 0.1f ? 7 : r0 > 0.05f ? 5 : 3;
            if (Lushness < 1f)
            {
                if (stage == Stage.Plan)
                    return;
                sides = IsSimple ? 3 : Math.Min(sides, 5);
                var mesh = MeshFor(surface, (a + b) * 0.5f);
                int first = mesh.Vertices.Count;
                float length = (b - a).Length, round = r0 * 6.28f;
                for (int i = 0; i <= sides; i++)
                {
                    V3 normal = Around(i % sides);
                    Corner(mesh, surface, a + normal * r0, normal, round * i / sides, 0f);
                    Corner(mesh, surface, b + normal * r1, normal, round * i / sides, length);
                }
                for (int i = 0; i < sides; i++)
                {
                    int at = first + i * 2;
                    Corners(mesh, at, at + 1, at + 3);
                    Corners(mesh, at, at + 3, at + 2);
                }
                return;
            }
            V3 Around(int i) => right * CityMath.Cos(i * 360f / sides) + front * CityMath.Sin(i * 360f / sides);
            for (int i = 0; i < sides; i++)
            {
                V3 n0 = Around(i), n1 = Around(i + 1);
                Soft(surface, a + n0 * r0, b + n0 * r1, b + n1 * r1, a + n1 * r0, n0, n0, n1, n1);
            }
        }

        /// <summary>
        /// A cloud of leaves: a soft shape with many small pieces that stick out of it.
        /// </summary>
        private void Crown(float x, float y, float z, float wide, float high, int surface, int tufts, float tuft, float uneven = 0f)
        {
            int sides = IsSimple ? 5 : tufts == 0 || Lushness < 1f ? 6 : 7;
            const int RINGS = 4;
            var shape = new CityRandom(Random.Range(0, int.MaxValue));
            V3 center = World(x, y, z);
            float start = shape.Range(0f, 360f);
            var spots = new V3[RINGS, sides];
            var lights = new V3[RINGS, sides];
            float[] heights = { -0.66f, -0.08f, 0.48f, 0.84f }, widths = { 0.56f, 1f, 0.86f, 0.46f };
            for (int ring = 0; ring < RINGS; ring++)
            {
                for (int i = 0; i < sides; i++)
                {
                    float angle = start + 360f * (i + ring * 0.5f) / sides, rough = uneven > 0f ? shape.Range(1f - uneven, 1f + uneven * 0.5f) : tufts == 0 ? 1f : shape.Range(0.88f, 1.1f);
                    var at = new V3(CityMath.Cos(angle) * widths[ring] * rough, heights[ring], CityMath.Sin(angle) * widths[ring] * rough);
                    spots[ring, i] = center + new V3(at.X * wide, at.Y * high, at.Z * wide);
                    lights[ring, i] = Light(at);
                }
            }
            V3 top = center + new V3(0f, high, 0f), bottom = center - new V3(0f, high * 0.86f, 0f), up = new V3(0f, 1f, 0f), down = new V3(0f, -1f, 0f);
            if (Lushness < 1f)
            {
                if (stage == Stage.Plan)
                    return;
                var mesh = MeshFor(surface, center);
                int first = mesh.Vertices.Count;
                float around = wide * 6.28f;
                for (int ring = 0; ring < RINGS; ring++)
                {
                    for (int i = 0; i <= sides; i++)
                        Corner(mesh, surface, spots[ring, i % sides], lights[ring, i % sides], around * i / sides, heights[ring] * high * 1.4f);
                }
                for (int i = 0; i < sides; i++)
                {
                    for (int ring = 0; ring + 1 < RINGS; ring++)
                    {
                        int at = first + ring * (sides + 1) + i;
                        Corners(mesh, at, at + sides + 1, at + 1);
                        Corners(mesh, at + 1, at + sides + 1, at + sides + 2);
                    }
                    int last = first + (RINGS - 1) * (sides + 1) + i;
                    Corners(mesh, last, Corner(mesh, surface, top, up, around * (i + 0.5f) / sides, high * 1.9f), last + 1);
                    Corners(mesh, Corner(mesh, surface, bottom, down, around * (i + 0.5f) / sides, -high * 1.7f), first + i, first + i + 1);
                }
            }
            for (int i = 0; i < sides && Lushness >= 1f; i++)
            {
                int next = (i + 1) % sides;
                for (int ring = 0; ring + 1 < RINGS; ring++)
                {
                    // Each ring is turned by half a side.
                    V3 a = spots[ring, i], b = spots[ring + 1, i], c = spots[ring + 1, next], d = spots[ring, next];
                    Soft(surface, a, b, b, d, lights[ring, i], lights[ring + 1, i], lights[ring + 1, i], lights[ring, next]);
                    Soft(surface, d, b, b, c, lights[ring, next], lights[ring + 1, i], lights[ring + 1, i], lights[ring + 1, next]);
                }
                Soft(surface, spots[RINGS - 1, i], top, top, spots[RINGS - 1, next], lights[RINGS - 1, i], up, up, lights[RINGS - 1, next]);
                Soft(surface, bottom, spots[0, i], spots[0, i], spots[0, next], down, lights[0, i], lights[0, i], lights[0, next]);
            }
            if (IsSimple)
                return;
            var usual = detail;
            // Only the soft shape can be seen from further away.
            detail = CityDetail.Close;
            tufts = (int)(tufts * Lushness);
            for (int i = 0; i < tufts; i++)
            {
                // Evenly all around, apart from the very bottom
                float h = 1f - (i + 0.5f) / tufts * 1.65f, flat = (float)Math.Sqrt(Math.Max(0f, 1f - h * h)), angle = i * 137.5f + shape.Range(-14f, 14f);
                var way = new V3(CityMath.Sin(angle) * flat, h, CityMath.Cos(angle) * flat);
                V3 normal = new V3(way.X / wide, way.Y / high, way.Z / wide).Normalized, side = V3.Cross(normal, up);
                side = side.Length < 0.05f ? new V3(1f, 0f, 0f) : side.Normalized;
                V3 along = V3.Cross(side, normal);
                float turned = shape.Range(0f, 360f);
                V3 length = (side * CityMath.Cos(turned) + along * CityMath.Sin(turned) + normal * shape.Range(0.35f, 1.1f)).Normalized, across = V3.Cross(length, normal).Normalized;
                V3 middle = center + new V3(way.X * wide, way.Y * high, way.Z * wide) * shape.Range(0.97f, 1.1f);
                float size = tuft * shape.Range(0.75f, 1.2f);
                V3 light = Light(way);
                Soft(surface, middle - length * (size * 0.5f), middle + across * (size * 0.34f), middle + length * (size * 0.55f), middle - across * (size * 0.34f), light);
            }
            detail = usual;

            // The sky lights the top, and the bottom is darker.
            V3 Light(V3 way) => (new V3(way.X, way.Y + 0.15f, way.Z)).Normalized;
        }

        #endregion

        #region Meadow

        /// <summary>
        /// Grass and small plants wherever the ground is green. Comes after everything else that stands on it.
        /// </summary>
        private void Meadows()
        {
            var meadow = Meadow;
            if (meadow == null)
                return;
            const float CELL = 12f;
            // A bit lighter than the ground that they stand on
            var blades = new Dictionary<int, int[]>();
            for (int i = 0; i < Map.GroundMaterials.Count; i++)
            {
                var ground = Map.Materials[Map.GroundMaterials[i]];
                if (ground.Texture == CityTexture.Grass)
                    blades[i] = new[] { Paint(Tone(ground.Color, 1.08f)), Paint(Tone(ground.Color, 1.2f)), Paint(Tone(ground.Color, 0.97f)) };
            }
            var flowers = Array.ConvertAll(meadow.Flowers, Paint);
            for (float z = -Map.Size / 2f; z < Map.Size / 2f; z += CELL)
            {
                for (float x = -Map.Size / 2f; x < Map.Size / 2f; x += CELL)
                {
                    int green = 0;
                    for (int i = 0; i < 16; i++)
                        green += IsGreen(x + (i % 4 + 0.5f) * CELL / 4f, z + (i / 4 + 0.5f) * CELL / 4f) ? 1 : 0;
                    if (green == 0)
                        continue;
                    float left = x, front = z;
                    At(x + CELL / 2f, 0f, z + CELL / 2f, 0f, () =>
                    {
                        Only(CityDetail.Near, () => Sow(6, 1.5f, 3));
                        Only(CityDetail.Close, () => Inside(() => Sow((int)(CELL * CELL * meadow.Density), 1f, 4)));
                    });
                    if (meadow.Plants.Length > 0 && Random.Chance(meadow.Planted * CELL * CELL / 100f))
                    {
                        float px = left + Random.Range(0f, CELL), pz = front + Random.Range(0f, CELL);
                        if (IsGreen(px, pz) && IsFree(px, pz, 2.4f, 2.4f, 0f, 255))
                            Tree(Random.Pick(meadow.Plants), px, pz, 0.9f);
                    }

                    void Sow(int count, float size, int most)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            float px = left + Random.Range(0f, CELL), pz = front + Random.Range(0f, CELL), high = meadow.Height * size * Random.Range(0.6f, 1.25f), yaw = Random.Range(0f, 360f);
                            int shade = Random.Range(0, 3);
                            bool blooms = Random.Chance(meadow.Blooming);
                            int flower = Random.Pick(flowers);
                            if (!IsGreen(px, pz))
                                continue;
                            int color = blades[LayerAt(px, pz)][shade];
                            if (meadow.Grown != null)
                                high *= meadow.Grown(px, pz);
                            V3 foot = new V3(px, Height(px, pz) - 0.03f, pz), up = new V3(0f, 1f, 0f);
                            for (int blade = 0; blade < most; blade++)
                            {
                                float angle = yaw + blade * 360f / most + 20f * blade, lean = high * Random.Range(0.25f, 0.6f), wide = (0.035f + 0.02f * size) * (0.6f + meadow.Height);
                                V3 way = new V3(CityMath.Sin(angle), 0f, CityMath.Cos(angle)), side = new V3(way.Z, 0f, -way.X) * wide, root = foot + way * (0.06f * size);
                                V3 tip = root + way * lean + up * (high * Random.Range(0.7f, 1f));
                                Both(color, root - side, tip, tip, root + side, up);
                            }
                            if (!blooms || size > 1f)
                                continue;
                            V3 head = foot + up * (high * 1.25f), a = new V3(0.05f, 0.02f, 0f), b = new V3(0f, 0.02f, 0.05f);
                            Both(color, foot - a * 0.2f, head, head, foot + a * 0.2f, up);
                            Both(flower, head - a, head + b, head + a, head - b, up);
                        }
                    }
                }
            }

            bool IsGreen(float px, float pz)
            {
                return InMap(Cell(pz), Cell(px)) && blades.ContainsKey(LayerAt(px, pz)) && (used[Cell(pz), Cell(px)] & (ROAD | BUILT)) == 0 && Height(px, pz) > 0.5f;
            }

            int LayerAt(float px, float pz)
            {
                int Spot(float value) => (int)CityMath.Clamp((value + Map.Size / 2f) * CityMap.GROUND_POINTS / Map.Size, 0f, CityMap.GROUND_POINTS - 1);
                return Map.Ground[Spot(pz), Spot(px)];
            }
        }

        #endregion
    }
}
