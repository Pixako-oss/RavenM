using System;
using System.Collections.Generic;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// A vehicle as plain data: what it looks like, what is solid, and where people sit. Knows nothing about the engine, so it can
    /// be made and checked outside of the game. X is right, Y is up and Z is the front. Y = 0 is the water or the ground.
    /// </summary>
    public class VehicleModel
    {
        public string Id;
        public string Name;
        /// <summary>Width, height and length of everything that is solid</summary>
        public V3 Size;
        /// <summary>How far it reaches below the water</summary>
        public float Draft;
        /// <summary>The first one is the body. Parents come before their children.</summary>
        public readonly List<ModelPart> Parts = new List<ModelPart>();
        public readonly List<ModelSolid> Solids = new List<ModelSolid>();
        public readonly List<ModelSeat> Seats = new List<ModelSeat>();

        /// <summary>Where planes can stand on the deck. They look to the front.</summary>
        public readonly List<V3> PlaneSpots = new List<V3>();
        /// <summary>Where planes begin to roll, straight to the front</summary>
        public V3? TakeoffStart;

        /// <summary>The height of the lowest deck of a big ship, or 0 if nobody has to climb up to it</summary>
        public float BoardingHeight;
        /// <summary>Where people stand on that deck after they climbed up the side of the ship</summary>
        public readonly List<V3> BoardingSpots = new List<V3>();

        public ModelPart Find(string part) => Parts.Find(x => x.Name == part);
    }

    /// <summary>
    /// Something that can move on its own, like a turret.
    /// </summary>
    public class ModelPart
    {
        public string Name;
        public int Parent = -1;
        /// <summary>The spot it turns around, in the space of its parent</summary>
        public V3 Pivot;
        /// <summary>How far its front is tilted up when nobody uses it, in degrees</summary>
        public float Pitch;
        public float Yaw;
        public readonly ModelMesh Mesh = new ModelMesh();
        /// <summary>Small things that can't be seen from far away</summary>
        public readonly ModelMesh Details = new ModelMesh();
        /// <summary>Where shots come out, in the space of this part</summary>
        public readonly List<V3> Muzzles = new List<V3>();
    }

    /// <summary>
    /// Flat faces. Every face has its own corners, in the order that the engine sees from the front.
    /// </summary>
    public class ModelMesh
    {
        public readonly List<V3> Corners = new List<V3>();
        public readonly List<V3> Normals = new List<V3>();
        /// <summary>For each corner, an RGB color or `ModelBuilder.TEAM`</summary>
        public readonly List<int> Colors = new List<int>();
        public readonly List<int> Triangles = new List<int>();
    }

    /// <summary>
    /// A convex shape that people and shots can't pass.
    /// </summary>
    public class ModelSolid
    {
        public int Part;
        /// <summary>Not null if it is a level box. Everything in the space of the part.</summary>
        public V3? BoxSize;
        public V3 BoxCenter;
        public V3[] Points;
    }

    public enum ModelSeatKind
    {
        Driver,
        Gunner,
        /// <summary>Can use their own weapon</summary>
        Passenger,
    }

    public class ModelSeat
    {
        public ModelSeatKind Kind;
        public int Part;
        /// <summary>Where the feet are</summary>
        public V3 Position;
        public float Yaw;
        public bool IsEnclosed;
        public bool IsStanding;
        /// <summary>The parts that a gunner turns and tilts</summary>
        public string Turret, Gun;
        /// <summary>Where the feet are after leaving it, from the seat</summary>
        public V3 Exit;
    }
}
