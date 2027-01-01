using System;
using System.Collections.Generic;

namespace RavenM.Cities
{
    public enum CityTexture
    {
        /// <summary>One color for each cell. All small objects share it.</summary>
        Palette,
        Windows,
        Shops,
        Glass,
        Haussmann,
        /// <summary>Glass that can't be looked through, around real windows</summary>
        Panels,
        Brick,
        Stone,
        Plaster,
        Concrete,
        Corrugated,
        RoofTiles,
        Asphalt,
        /// <summary>Small square stones</summary>
        Cobbles,
        Paving,
        Grass,
        Sand,
        Dirt,
        Snow,
        Rock,
        Planks,
        /// <summary>Many small leaves, for plants</summary>
        Leaves,
        Needles,
        Bark,
        /// <summary>White bark with dark marks</summary>
        Birch,
    }

    /// <summary>
    /// A surface. The texture is drawn while the map loads.
    /// </summary>
    public class CityMaterial
    {
        public CityTexture Texture;
        /// <summary>The main color as 0xRRGGBB</summary>
        public int Color;
        /// <summary>Windows, joints or patches, depending on the texture</summary>
        public int Accent;
        /// <summary>The size of one repetition in meters</summary>
        public float Width = 1f;
        public float Height = 1f;
        public float Gloss;
        /// <summary>Windows are painted on it, two on each of two floors.</summary>
        public bool HasWindows;
    }

    public enum CityDetail
    {
        Always,
        /// <summary>Everything up to where the pictures on the walls are good enough</summary>
        Near,
        Far,
        /// <summary>Furniture and other small things, on top of `Near`</summary>
        Close,
        /// <summary>Houses without rooms: what can be seen through the windows from further away</summary>
        Hollow,
    }

    /// <summary>
    /// Triangles of one material in one part of the map.
    /// </summary>
    public class CityMesh
    {
        public int Material;
        /// <summary>Is it only there from close up, or only from far away?</summary>
        public CityDetail Detail;
        /// <summary>Which of the changing parts it belongs to</summary>
        public int Part;
        public List<V3> Vertices = new List<V3>();
        public List<V3> Normals = new List<V3>();
        /// <summary>Two values for each vertex</summary>
        public List<float> UV = new List<float>();
        public List<int> Triangles = new List<int>();

        public void Clear()
        {
            Vertices = new List<V3>();
            Normals = new List<V3>();
            UV = new List<float>();
            Triangles = new List<int>();
        }
    }

    /// <summary>
    /// Something that stops people and bullets.
    /// </summary>
    public struct CityBox
    {
        public V3 Center;
        public V3 Size;
        /// <summary>Clockwise from above, in degrees</summary>
        public float Yaw;
        /// <summary>Above 0 when the front points down, in degrees</summary>
        public float Pitch;
    }

    /// <summary>
    /// Glass that breaks when it's hit.
    /// </summary>
    public struct CityPane
    {
        public V3 Center;
        public float Yaw;
        public float Width;
        public float Height;
        /// <summary>The same as in `CityMesh`</summary>
        public int Part;
    }

    public class CityPoint
    {
        public string Name;
        /// <summary>The team that starts with it, or -1</summary>
        public int Owner = -1;
        public V3 Position;
        public float CaptureRange = 18f;
        public float ProtectRange = 65f;
        /// <summary>Is it on something that stands in the sea? Boats next to it count as well then</summary>
        public bool IsAtSea;
        public List<V3> Spawns = new List<V3>();
        public List<int> Links = new List<int>();
        /// <summary>The links that boats can take</summary>
        public List<int> WaterLinks = new List<int>();
    }

    public enum CityVehicleType
    {
        Jeep,
        ArmedJeep,
        Quad,
        Tank,
        AttackHelicopter,
        Jet,
        Dinghy,
        AttackBoat,
        Bomber,
        TransportHelicopter,
        Apc,
        // Those of the mod. The game has no types for them.
        LandingCraft,
        Destroyer,
        AircraftCarrier,
        MobileArtillery,
        Cruiser,
        Battleship,
    }

    public struct CityVehicle
    {
        public CityVehicleType Type;
        public V3 Position;
        public float Yaw;
        public float RespawnTime;

        /// <summary>The id of a vehicle of the mod, null for those of the game</summary>
        public string Model => Type switch
        {
            CityVehicleType.LandingCraft => "landing_craft",
            CityVehicleType.Destroyer => "destroyer",
            CityVehicleType.Cruiser => "cruiser",
            CityVehicleType.Battleship => "battleship",
            CityVehicleType.AircraftCarrier => "aircraft_carrier",
            CityVehicleType.MobileArtillery => "mobile_artillery",
            _ => null,
        };

        public static bool IsBoat(CityVehicleType type) => type == CityVehicleType.Dinghy || type == CityVehicleType.AttackBoat || IsShip(type);

        public static bool IsShip(CityVehicleType type) => type == CityVehicleType.LandingCraft || type == CityVehicleType.Destroyer || type == CityVehicleType.AircraftCarrier
            || type == CityVehicleType.Cruiser || type == CityVehicleType.Battleship;
    }

    /// <summary>
    /// A pontoon that boats can lie at, and from where people can walk up.
    /// </summary>
    public struct CityJetty
    {
        /// <summary>The middle of the end that is out in the water, on top</summary>
        public V3 End;
        /// <summary>The direction from there to the way up</summary>
        public float Yaw;
    }

    public enum CityTurretType
    {
        MachineGun,
        AntiTank,
        AntiAir,
    }

    public struct CityTurret
    {
        public CityTurretType Type;
        public V3 Position;
        public float Yaw;
    }

    public class CitySky
    {
        public int Sun = 0xFFF2DC;
        public float SunPitch = 48f;
        public float SunYaw = 145f;
        public int Sky = 0x8FA9C4;
        public int Equator = 0x9A9C98;
        public int Ground = 0x5C5850;
        public int Fog = 0xC3D0DB;
        public float FogDensity = 0.0012f;
        public int Tint = 0x808080;
        /// <summary>How thick the air looks. Higher values make the sky warmer.</summary>
        public float Thickness = 1f;
        /// <summary>One of the game's color presets</summary>
        public int Grading;
    }

    /// <summary>
    /// Everything that makes up a map. Knows nothing about the game, so that it can be checked on its own.
    /// </summary>
    public class CityMap
    {
        /// <summary>The number of meters along each side of the ground. The middle is at 0, 0.</summary>
        public readonly int Size;
        /// <summary>The number of heights along each side</summary>
        public readonly int HeightPoints;
        public const int GROUND_POINTS = 1024;
        /// <summary>The water is always at 0.</summary>
        public const float LOWEST = -14f;
        public const float HIGHEST = 146f;
        public const int CHUNK = 128;

        public string Id;
        public string Name;
        /// <summary>From the middle to where the battle ends, in meters</summary>
        public float Radius = 280f;
        public bool HasBoats;
        public bool HasAircraft;
        public CitySky Sky = new CitySky();
        /// <summary>Where the camera is before the player spawns, and what it looks at</summary>
        public V3 Eye = new V3(-230f, 95f, -230f), Target = new V3(0f, 5f, 0f);

        /// <summary>In meters, by north and then east, from the south west corner</summary>
        public float[,] Heights;
        /// <summary>The index in `GroundMaterials`, in the same order as the heights</summary>
        public byte[,] Ground = new byte[GROUND_POINTS, GROUND_POINTS];
        public List<int> GroundMaterials = new List<int>();

        public List<CityMaterial> Materials = new List<CityMaterial>();
        /// <summary>The colors of `CityTexture.Palette`, as 0xRRGGBB</summary>
        public List<int> Palette = new List<int>();
        public List<CityMesh> Meshes = new List<CityMesh>();
        public List<CityBox> Boxes = new List<CityBox>();
        /// <summary>Solid shapes that aren't boxes. Only have vertices and triangles.</summary>
        public List<CityMesh> Solids = new List<CityMesh>();

        /// <summary>The middle of each floor inside of a house</summary>
        public List<V3> Rooms = new List<V3>();
        /// <summary>
        /// The rooms of the houses in each part. There are too many to keep all of them, so they are built when someone comes close.
        /// Must not run more than once at the same time.
        /// </summary>
        public Dictionary<int, Func<List<CityMesh>>> Inside = new Dictionary<int, Func<List<CityMesh>>>();
        public List<CityPane> Panes = new List<CityPane>();
        public List<CityPoint> Points = new List<CityPoint>();
        public List<CityVehicle> Vehicles = new List<CityVehicle>();
        /// <summary>How far the paths of boats stay away from everything</summary>
        public float BoatRadius = 2.5f;
        public List<CityTurret> Turrets = new List<CityTurret>();
        public List<CityJetty> Jetties = new List<CityJetty>();

        /// <summary>
        /// Where people can walk, for large maps that are mostly water. Empty for the whole map.
        /// </summary>
        public List<CityBox> Areas = new List<CityBox>();

        /// <param name="heightPoints">A power of two, and one more</param>
        public CityMap(int size = 768, int heightPoints = 513)
        {
            Size = size;
            HeightPoints = heightPoints;
            Heights = new float[heightPoints, heightPoints];
        }

        public float HeightAt(float x, float z)
        {
            float scale = (HeightPoints - 1) / (float)Size;
            float column = CityMath.Clamp((x + Size / 2f) * scale, 0f, HeightPoints - 1.001f);
            float row = CityMath.Clamp((z + Size / 2f) * scale, 0f, HeightPoints - 1.001f);
            int c = (int)column, r = (int)row;
            float fc = column - c, fr = row - r;
            return CityMath.Lerp(
                CityMath.Lerp(Heights[r, c], Heights[r, c + 1], fc),
                CityMath.Lerp(Heights[r + 1, c], Heights[r + 1, c + 1], fc), fr);
        }

        /// <summary>
        /// The index of the point that a vehicle belongs to.
        /// </summary>
        public int ClosestPoint(V3 position)
        {
            int best = 0;
            float closest = float.MaxValue;
            for (int i = 0; i < Points.Count; i++)
            {
                float x = Points[i].Position.X - position.X, z = Points[i].Position.Z - position.Z;
                if (x * x + z * z < closest)
                {
                    closest = x * x + z * z;
                    best = i;
                }
            }
            return best;
        }

        /// <summary>
        /// Tells apart maps that came out differently. They would make players on two computers walk through walls.
        /// </summary>
        public uint Checksum()
        {
            unchecked
            {
                uint hash = 2166136261;
                void Add(float value) => hash = (hash ^ (uint)(int)Math.Floor(value * 100f + 0.5f)) * 16777619;

                foreach (float height in Heights)
                    Add(height);
                foreach (var box in Boxes)
                {
                    Add(box.Center.X);
                    Add(box.Center.Y);
                    Add(box.Center.Z);
                    Add(box.Size.X);
                    Add(box.Size.Y);
                    Add(box.Size.Z);
                    Add(box.Yaw);
                }
                foreach (var solid in Solids)
                    Add(solid.Vertices.Count);
                foreach (var point in Points)
                {
                    Add(point.Position.X);
                    Add(point.Position.Z);
                }
                return hash;
            }
        }
    }
}
