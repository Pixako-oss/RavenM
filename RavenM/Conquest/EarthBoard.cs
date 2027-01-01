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
    /// The picture and the land of each city are made by `tools/earth-map/build_earth_map.py`, which needs the same projection.
    /// </summary>
    public static class EarthBoard
    {
        public const int COLUMNS = 1824;
        public const int ROWS = 953;
        public const float WIDTH = COLUMNS / (float)ROWS;

        // The edges of the map in degrees. It is a Mercator projection that starts at the Bering Strait.
        public const float LEFT = -169f;
        public const float NORTH = 76f;

        /// <summary>
        /// The cities of the classic Conquest. `build_earth_map.py` needs the same order.
        /// </summary>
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

        /// <summary>
        /// The real-time strategy mode has room for more. Each of them uses the battle map with the same id, if there is one.
        /// </summary>
        public static readonly EarthCity[] StrategyCities = Cities.Concat(new[]
        {
            new EarthCity("san_francisco", "San Francisco", 37.8f, -122.4f),
            new EarthCity("chicago", "Chicago", 41.9f, -87.6f),
            new EarthCity("toronto", "Toronto", 43.7f, -79.4f),
            new EarthCity("miami", "Miami", 25.8f, -80.2f),
            new EarthCity("bogota", "Bogotá", 4.7f, -74.1f),
            new EarthCity("lima", "Lima", -12f, -77f),
            new EarthCity("rio_de_janeiro", "Rio de Janeiro", -22.9f, -43.2f),
            new EarthCity("santiago", "Santiago", -33.4f, -70.7f),
            new EarthCity("stockholm", "Stockholm", 59.3f, 18.1f),
            new EarthCity("berlin", "Berlin", 52.5f, 13.4f),
            new EarthCity("warsaw", "Warsaw", 52.2f, 21f),
            new EarthCity("kyiv", "Kyiv", 50.5f, 30.5f),
            new EarthCity("madrid", "Madrid", 40.4f, -3.7f),
            new EarthCity("rome", "Rome", 41.9f, 12.5f),
            new EarthCity("athens", "Athens", 38f, 23.7f),
            new EarthCity("casablanca", "Casablanca", 33.6f, -7.6f),
            new EarthCity("kinshasa", "Kinshasa", -4.3f, 15.3f),
            new EarthCity("addis_ababa", "Addis Ababa", 9f, 38.7f),
            new EarthCity("johannesburg", "Johannesburg", -26.2f, 28f),
            new EarthCity("tehran", "Tehran", 35.7f, 51.4f),
            new EarthCity("riyadh", "Riyadh", 24.7f, 46.7f),
            new EarthCity("karachi", "Karachi", 24.9f, 67f),
            new EarthCity("delhi", "Delhi", 28.6f, 77.2f),
            new EarthCity("kolkata", "Kolkata", 22.6f, 88.4f),
            new EarthCity("bangkok", "Bangkok", 13.8f, 100.5f),
            new EarthCity("jakarta", "Jakarta", -6.2f, 106.8f),
            new EarthCity("manila", "Manila", 14.6f, 121f),
            new EarthCity("shanghai", "Shanghai", 31.2f, 121.5f),
            new EarthCity("seoul", "Seoul", 37.6f, 127f),
            new EarthCity("melbourne", "Melbourne", -37.8f, 145f),
            new EarthCity("honolulu", "Honolulu", 21.4f, -157.9f),
            new EarthCity("reykjavik", "Reykjavik", 64.1f, -21.9f),
            new EarthCity("panama_city", "Panama City", 9f, -79.5f),
            new EarthCity("kathmandu", "Kathmandu", 27.7f, 85.3f),
            new EarthCity("auckland", "Auckland", -36.9f, 174.8f),
            new EarthCity("las_vegas", "Las Vegas", 36.2f, -115.1f),
        }).ToArray();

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
            return StrategyCities.FirstOrDefault(x => x.Id == id);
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
