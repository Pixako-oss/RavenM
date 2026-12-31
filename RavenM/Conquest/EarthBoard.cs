using System;
using System.Collections.Generic;
using System.Linq;

namespace RavenM.Conquest
{
    public class EarthCity
    {
        /// <summary>
        /// Never changes, as saves and the maps of the cities use it.
        /// </summary>
        public readonly string Id;
        public readonly string Name;
        public readonly float X;
        public readonly float Y;

        /// <summary>
        /// Where the units are drawn, seen from the city. Some cities are too close to each other.
        /// </summary>
        public readonly int OffsetX;
        public readonly int OffsetY;

        public EarthCity(string id, string name, float latitude, float longitude, int offsetX = 0, int offsetY = 0)
        {
            Id = id;
            Name = name;
            X = (longitude - EarthBoard.LEFT) / 360f * EarthBoard.WIDTH;
            Y = (float)((EarthBoard.Mercator(EarthBoard.NORTH) - EarthBoard.Mercator(latitude)) / (2 * Math.PI) * EarthBoard.WIDTH);
            OffsetX = offsetX;
            OffsetY = offsetY;
        }
    }

    /// <summary>
    /// The cities on the map of the Earth, and the ways between them.
    /// The picture and the land of each city are made by `tools/earth-map/build_earth_map.py`, which needs the same order and projection.
    /// </summary>
    public static class EarthBoard
    {
        public const int COLUMNS = 1824;
        public const int ROWS = 953;
        public const float WIDTH = COLUMNS / (float)ROWS;

        // The edges of the map in degrees. It is a Mercator projection that starts at the Bering Strait.
        public const float LEFT = -169f;
        public const float NORTH = 76f;

        public static readonly EarthCity[] Cities =
        {
            new EarthCity("new_york", "New York", 40.7f, -74f),
            new EarthCity("los_angeles", "Los Angeles", 34.1f, -118.2f, -16, -12),
            new EarthCity("mexico_city", "Mexico City", 19.4f, -99.1f, 10, 12),
            new EarthCity("sao_paulo", "São Paulo", -23.5f, -46.6f, 6, -16),
            new EarthCity("buenos_aires", "Buenos Aires", -34.6f, -58.4f, -14, 26),
            new EarthCity("london", "London", 51.5f, -0.1f, -62, -40),
            new EarthCity("paris", "Paris", 48.9f, 2.4f, -62, 34),
            new EarthCity("moscow", "Moscow", 55.8f, 37.6f),
            new EarthCity("istanbul", "Istanbul", 41f, 29f),
            new EarthCity("cairo", "Cairo", 30f, 31.2f, -14, 28),
            new EarthCity("lagos", "Lagos", 6.5f, 3.4f),
            new EarthCity("nairobi", "Nairobi", -1.3f, 36.8f),
            new EarthCity("cape_town", "Cape Town", -33.9f, 18.4f),
            new EarthCity("dubai", "Dubai", 25.2f, 55.3f),
            new EarthCity("mumbai", "Mumbai", 19.1f, 72.9f, 30, 6),
            new EarthCity("beijing", "Beijing", 39.9f, 116.4f),
            new EarthCity("hong_kong", "Hong Kong", 22.3f, 114.2f),
            new EarthCity("tokyo", "Tokyo", 35.7f, 139.7f, 20, 0),
            new EarthCity("singapore", "Singapore", 1.35f, 103.8f),
            new EarthCity("sydney", "Sydney", -33.9f, 151.2f),
        };

        private static readonly string[][] LAND_LINKS =
        {
            new[] { "new_york", "los_angeles" }, new[] { "new_york", "mexico_city" }, new[] { "los_angeles", "mexico_city" },
            new[] { "mexico_city", "sao_paulo" }, new[] { "sao_paulo", "buenos_aires" },
            new[] { "london", "moscow" }, new[] { "paris", "moscow" }, new[] { "paris", "istanbul" }, new[] { "moscow", "istanbul" },
            new[] { "moscow", "dubai" }, new[] { "moscow", "beijing" }, new[] { "istanbul", "cairo" }, new[] { "istanbul", "dubai" },
            new[] { "cairo", "dubai" }, new[] { "cairo", "lagos" }, new[] { "cairo", "nairobi" }, new[] { "lagos", "nairobi" },
            new[] { "lagos", "cape_town" }, new[] { "nairobi", "cape_town" }, new[] { "dubai", "mumbai" }, new[] { "mumbai", "beijing" },
            new[] { "mumbai", "singapore" }, new[] { "beijing", "hong_kong" }, new[] { "beijing", "tokyo" }, new[] { "hong_kong", "singapore" },
        };

        private static readonly string[][] SEA_LINKS =
        {
            new[] { "new_york", "london" }, new[] { "london", "paris" }, new[] { "paris", "lagos" }, new[] { "sao_paulo", "lagos" },
            new[] { "buenos_aires", "cape_town" }, new[] { "nairobi", "mumbai" }, new[] { "hong_kong", "tokyo" }, new[] { "singapore", "sydney" },
            // Over the edge of the map.
            new[] { "los_angeles", "tokyo" }, new[] { "buenos_aires", "sydney" },
        };

        public static double Mercator(double latitude)
        {
            return Math.Log(Math.Tan(Math.PI / 4 + latitude * Math.PI / 360));
        }

        /// <returns>null if this is not one of the cities</returns>
        public static EarthCity Find(string id)
        {
            return Cities.FirstOrDefault(x => x.Id == id);
        }

        public static List<ConquestPoint> CreatePoints()
        {
            var points = Cities.Select(x => new ConquestPoint
            {
                City = x.Id,
                Name = x.Name,
                // Exactly what the other players will receive.
                X = ConquestState.FromFixed(ConquestState.ToFixed(x.X)),
                Y = ConquestState.FromFixed(ConquestState.ToFixed(x.Y)),
            }).ToList();

            foreach (var link in LAND_LINKS.Concat(SEA_LINKS))
            {
                int a = Array.FindIndex(Cities, x => x.Id == link[0]), b = Array.FindIndex(Cities, x => x.Id == link[1]);
                points[a].Links.Add(b);
                points[b].Links.Add(a);
            }
            foreach (var link in SEA_LINKS)
            {
                int a = Array.FindIndex(Cities, x => x.Id == link[0]), b = Array.FindIndex(Cities, x => x.Id == link[1]);
                points[a].SeaLinks.Add(b);
                points[b].SeaLinks.Add(a);
            }
            return points;
        }
    }
}
