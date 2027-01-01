using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Cities;

namespace RavenM.Vehicles
{
    /// <summary>
    /// Finds out where people stand after they leave a seat: the closest floor with enough room.
    /// </summary>
    public class ModelExits
    {
        private const float HEIGHT = 1.9f, RADIUS = 0.3f, FARTHEST = 7f, HIGHEST = 1.6f, LOWEST = -4f;

        private readonly VehicleModel model;
        private readonly List<(V3 A, V3 B, V3 C)> faces = new List<(V3, V3, V3)>();

        public ModelExits(VehicleModel model)
        {
            this.model = model;
            for (int i = 0; i < model.Parts.Count; i++)
            {
                foreach (var mesh in new[] { model.Parts[i].Mesh, model.Parts[i].Details })
                {
                    var corners = mesh.Corners.Select(x => ToVehicle(i, x)).ToList();
                    for (int j = 0; j < mesh.Triangles.Count; j += 3)
                        faces.Add((corners[mesh.Triangles[j]], corners[mesh.Triangles[j + 1]], corners[mesh.Triangles[j + 2]]));
                }
            }
        }

        private V3 ToVehicle(int part, V3 p)
        {
            for (int i = part; i >= 0; i = model.Parts[i].Parent)
            {
                var at = model.Parts[i];
                float cos = CityMath.Cos(at.Pitch), sin = CityMath.Sin(at.Pitch);
                p = new V3(p.X, p.Y * cos + p.Z * sin, p.Z * cos - p.Y * sin);
                cos = CityMath.Cos(at.Yaw);
                sin = CityMath.Sin(at.Yaw);
                p = new V3(p.X * cos + p.Z * sin, p.Y, p.Z * cos - p.X * sin) + at.Pivot;
            }
            return p;
        }

        public void Find()
        {
            foreach (var seat in model.Seats)
            {
                V3 feet = ToVehicle(seat.Part, seat.Position);
                float yaw = seat.Yaw;
                for (int i = seat.Part; i >= 0; i = model.Parts[i].Parent)
                    yaw += model.Parts[i].Yaw;
                float reach = FARTHEST + 1f;
                var near = faces.Where(f => Math.Min(f.A.X, Math.Min(f.B.X, f.C.X)) < feet.X + reach && Math.Max(f.A.X, Math.Max(f.B.X, f.C.X)) > feet.X - reach
                    && Math.Min(f.A.Z, Math.Min(f.B.Z, f.C.Z)) < feet.Z + reach && Math.Max(f.A.Z, Math.Max(f.B.Z, f.C.Z)) > feet.Z - reach).ToList();

                // Whoever sits inside a turret has to get out of it, also if there is enough room inside.
                var walls = seat.IsEnclosed && seat.Turret != null
                    ? model.Solids.Where(x => x.Part == seat.Part && x.Points != null).Select(x => x.Points.Select(p => ToVehicle(seat.Part, p)).ToList()).ToList() : new List<List<V3>>();
                bool IsInside(float x, float z) => walls.Any(w => x > w.Min(p => p.X) - RADIUS && x < w.Max(p => p.X) + RADIUS && z > w.Min(p => p.Z) - RADIUS && z < w.Max(p => p.Z) + RADIUS);

                float best = float.MaxValue;
                for (float distance = 0.35f; distance < FARTHEST && distance < best; distance += 0.25f)
                {
                    for (int direction = 0; direction < 12; direction++)
                    {
                        // Starts behind the seat.
                        float angle = 180f + 30f * (direction % 2 == 0 ? direction / 2 : -(direction + 1) / 2);
                        V3 offset = new V3(CityMath.Sin(angle) * distance, 0f, CityMath.Cos(angle) * distance);
                        float cos = CityMath.Cos(yaw), sin = CityMath.Sin(yaw);
                        float x = feet.X + offset.X * cos + offset.Z * sin, z = feet.Z + offset.Z * cos - offset.X * sin;
                        if (IsInside(x, z))
                            continue;
                        // Nobody should climb down from a car.
                        foreach (float floor in model.Draft <= 0f ? new[] { 0f } : Floors(near, x, z))
                        {
                            float up = floor - feet.Y, cost = distance + Math.Abs(up) * 1.5f;
                            if (up < LOWEST || up > HIGHEST || cost >= best || !IsFree(near, x, floor, z))
                                continue;
                            best = cost;
                            seat.Exit = new V3(offset.X, up, offset.Z);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Finds free spots all along both sides of a big ship, a step away from the railing.
        /// </summary>
        public void FindBoarding()
        {
            const float STEP = 2f, CLOSEST = 0.8f, DEEPEST = 1.8f;
            if (model.BoardingHeight <= 0f)
                return;
            float half = model.Size.X / 2f + 1f;
            for (float z = -model.Size.Z / 2f; z < model.Size.Z / 2f; z += STEP)
            {
                var near = faces.Where(f => Math.Min(f.A.Z, Math.Min(f.B.Z, f.C.Z)) < z + 1f && Math.Max(f.A.Z, Math.Max(f.B.Z, f.C.Z)) > z - 1f).ToList();
                foreach (float side in new[] { -1f, 1f })
                {
                    float edge = -1f;
                    bool isFound = false;
                    for (float x = half; x > 1f && !isFound && (edge < 0f || x > edge - DEEPEST); x -= 0.2f)
                    {
                        foreach (float floor in Floors(near, side * x, z))
                        {
                            if (floor < model.BoardingHeight - 0.2f || floor > model.BoardingHeight + 2f)
                                continue;
                            edge = Math.Max(edge, x);
                            if (x > edge - CLOSEST || !IsFree(near, side * x, floor, z))
                                continue;
                            model.BoardingSpots.Add(new V3(side * x, floor, z));
                            isFound = true;
                            break;
                        }
                    }
                }
            }
        }

        private IEnumerable<float> Floors(List<(V3 A, V3 B, V3 C)> near, float x, float z)
        {
            foreach (var face in near)
            {
                // Not too steep to stand on
                V3 normal = V3.Cross(face.B - face.A, face.C - face.A);
                if (normal.Y > normal.Length * 0.8f && Hit(face, x, z, out float y))
                    yield return y;
            }
        }

        private static bool IsFree(List<(V3 A, V3 B, V3 C)> near, float x, float floor, float z)
        {
            for (int i = 0; i < 9; i++)
            {
                float radius = i == 0 ? 0f : RADIUS, sideX = x + CityMath.Cos(i * 45f) * radius, sideZ = z + CityMath.Sin(i * 45f) * radius;
                if (near.Any(f => Hit(f, sideX, sideZ, out float y) && y > floor + 0.15f && y < floor + HEIGHT))
                    return false;
            }
            return true;
        }

        private static bool Hit((V3 A, V3 B, V3 C) f, float x, float z, out float y)
        {
            float d = (f.B.Z - f.C.Z) * (f.A.X - f.C.X) + (f.C.X - f.B.X) * (f.A.Z - f.C.Z);
            y = 0f;
            if (Math.Abs(d) < 1e-6f)
                return false;
            float a = ((f.B.Z - f.C.Z) * (x - f.C.X) + (f.C.X - f.B.X) * (z - f.C.Z)) / d;
            float b = ((f.C.Z - f.A.Z) * (x - f.C.X) + (f.A.X - f.C.X) * (z - f.C.Z)) / d;
            if (a < 0f || b < 0f || a + b > 1f)
                return false;
            y = a * f.A.Y + b * f.B.Y + (1f - a - b) * f.C.Y;
            return true;
        }
    }
}
