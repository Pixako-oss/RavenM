using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MapEditor;
using RavenM.Cities.Layouts;
using UnityEngine;

namespace RavenM.Cities
{
    /// <summary>
    /// Adds the cities to the maps that come with the game. They are built while they load, so nobody has to download them.
    /// </summary>
    public static class CityMaps
    {
        /// <summary>
        /// In front of the id of the city. Never change it, as saved games and other players use it.
        /// </summary>
        public const string SCENE_PREFIX = "ravenm-city-";

        /// <summary>The id of the map where only ships fight</summary>
        public const string OPEN_SEA = "sea_islands";
        /// <summary>The same for large fleets, see `StrategyState.GetSeaMap`</summary>
        public const string OPEN_OCEAN = "sea_ocean";

        public static bool IsOpenSea(string id) => id == OPEN_SEA || id == OPEN_OCEAN;

        private class City
        {
            public string Id;
            public string Name;
            public Func<CityMap> Build;
            public bool HasBoats;
            public bool HasAircraft;
            public MapMetaData.MapBiome Biome;
            public MapEntryData Entry;
        }

        private static readonly City[] CITIES =
        {
            Add("paris", "Paris", Paris.Build, true, false),
            Add("new_york", "New York", NewYork.Build, true, true),
            Add("london", "London", London.Build, true, false),
            Add("tokyo", "Tokyo", Tokyo.Build, true, false),
            Add("cairo", "Cairo", Cairo.Build, true, true, MapMetaData.MapBiome.Desert),
            Add("moscow", "Moscow", Moscow.Build, true, false, MapMetaData.MapBiome.Snow),
            Add("istanbul", "Istanbul", Istanbul.Build, true, false),
            Add("dubai", "Dubai", Dubai.Build, true, true, MapMetaData.MapBiome.Desert),
            Add("sydney", "Sydney", Sydney.Build, true, true),
            Add("beijing", "Beijing", Beijing.Build, true, false),
            Add("los_angeles", "Los Angeles", LosAngeles.Build, true, true),
            Add("mexico_city", "Mexico City", MexicoCity.Build, false, false),
            Add("sao_paulo", "São Paulo", SaoPaulo.Build, true, false, MapMetaData.MapBiome.Jungle),
            Add("buenos_aires", "Buenos Aires", BuenosAires.Build, true, false),
            Add("hong_kong", "Hong Kong", HongKong.Build, true, false, MapMetaData.MapBiome.Jungle),
            Add("lagos", "Lagos", Lagos.Build, true, false, MapMetaData.MapBiome.Jungle),
            Add("nairobi", "Nairobi", Nairobi.Build, false, true, MapMetaData.MapBiome.Desert),
            Add("cape_town", "Cape Town", CapeTown.Build, true, false),
            Add("mumbai", "Mumbai", Mumbai.Build, true, false, MapMetaData.MapBiome.Jungle),
            Add("singapore", "Singapore", Singapore.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("berlin", "Berlin", Berlin.Build, true, false),
            Add("rome", "Rome", Rome.Build, true, false),
            Add("seoul", "Seoul", Seoul.Build, true, false),
            Add("shanghai", "Shanghai", Shanghai.Build, true, true),
            Add("chicago", "Chicago", Chicago.Build, true, true),
            Add("honolulu", "Honolulu", Honolulu.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("san_francisco", "San Francisco", SanFrancisco.Build, true, true),
            Add("rio_de_janeiro", "Rio de Janeiro", RioDeJaneiro.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("delhi", "Delhi", Delhi.Build, true, true),
            Add("athens", "Athens", Athens.Build, true, true),
            Add("las_vegas", "Las Vegas", LasVegas.Build, false, true, MapMetaData.MapBiome.Desert),
            Add("miami", "Miami", Miami.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("toronto", "Toronto", Toronto.Build, true, true),
            Add("bangkok", "Bangkok", Bangkok.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("reykjavik", "Reykjavik", Reykjavik.Build, true, true),
            Add("madrid", "Madrid", Madrid.Build, false, true),
            Add("stockholm", "Stockholm", Stockholm.Build, true, true),
            Add("kyiv", "Kyiv", Kyiv.Build, true, true),
            Add("warsaw", "Warsaw", Warsaw.Build, true, true),
            Add("casablanca", "Casablanca", Casablanca.Build, true, true),
            Add("lima", "Lima", Lima.Build, true, true),
            Add("bogota", "Bogota", Bogota.Build, false, true),
            Add("santiago", "Santiago", Santiago.Build, true, true),
            Add("panama_city", "Panama City", PanamaCity.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("kathmandu", "Kathmandu", Kathmandu.Build, false, true),
            Add("jakarta", "Jakarta", Jakarta.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("manila", "Manila", Manila.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("kolkata", "Kolkata", Kolkata.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("karachi", "Karachi", Karachi.Build, true, true, MapMetaData.MapBiome.Desert),
            Add("tehran", "Tehran", Tehran.Build, false, true),
            Add("riyadh", "Riyadh", Riyadh.Build, false, true, MapMetaData.MapBiome.Desert),
            Add("addis_ababa", "Addis Ababa", AddisAbaba.Build, false, true),
            Add("kinshasa", "Kinshasa", Kinshasa.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("johannesburg", "Johannesburg", Johannesburg.Build, false, true),
            Add("melbourne", "Melbourne", Melbourne.Build, true, true),
            Add("auckland", "Auckland", Auckland.Build, true, true),
            // For the battles of the strategy mode that aren't in a city
            Add(OPEN_SEA, "Open Sea", SeaIslands.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add(OPEN_OCEAN, "Open Ocean", SeaOcean.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("field_jungle", "Jungle", FieldJungle.Build, false, true, MapMetaData.MapBiome.Jungle),
            Add("field_desert", "Desert", FieldDesert.Build, false, true, MapMetaData.MapBiome.Desert),
            Add("field_temperate", "Countryside", FieldTemperate.Build, false, true),
            Add("field_snow", "Snowfield", FieldSnow.Build, false, true, MapMetaData.MapBiome.Snow),
            Add("coast_jungle", "Jungle Coast", CoastJungle.Build, true, true, MapMetaData.MapBiome.Jungle),
            Add("coast_desert", "Desert Coast", CoastDesert.Build, true, true, MapMetaData.MapBiome.Desert),
            Add("coast_temperate", "Green Coast", CoastTemperate.Build, true, true),
            Add("coast_snow", "Frozen Coast", CoastSnow.Build, true, true, MapMetaData.MapBiome.Snow),
        };

        private static City Add(string id, string name, Func<CityMap> build, bool boats, bool aircraft, MapMetaData.MapBiome biome = MapMetaData.MapBiome.Grass)
        {
            return new City { Id = id, Name = name, Build = build, HasBoats = boats, HasAircraft = aircraft, Biome = biome };
        }

        /// <param name="id">The id from `EarthBoard`</param>
        /// <returns>null if there is no map for this city</returns>
        public static MapEntryData Find(string id) => CITIES.FirstOrDefault(x => x.Id == id)?.Entry;

        /// <summary>
        /// Makes the maps show up everywhere that the maps of the game do.
        /// </summary>
        public static void Register(ModManager manager)
        {
            foreach (var city in CITIES)
            {
                if (city.Entry != null)
                    continue;

                var entry = new MapEntryData
                {
                    sceneName = SCENE_PREFIX + city.Id,
                    // Makes the loading screen use the scene of the map editor.
                    isCustomMap = true,
                    hasLoadedMetaData = true,
                    sourceMod = ModInformation.OfficialContent,
                    image = LoadPreview(city.Id),
                };
                var data = MapMetaData.Default;
                data.displayName = city.Name;
                data.visibleInInstantAction = true;
                data.hasGroundVehicles = true;
                data.hasNavalVehicles = city.HasBoats;
                data.hasAirVehicles = city.HasAircraft;
                data.mapBiome = city.Biome;
                data.mapDecorator = city.Id.StartsWith("field_") || city.Id.StartsWith("coast_") || city.Id.StartsWith("sea_")
                    ? MapMetaData.MapDecorator.Settlement
                    : MapMetaData.MapDecorator.City;
                entry.metaData = data;

                GameManager.instance.builtInMaps[entry.sceneName.ToLowerInvariant()] = entry;
                manager.builtInMapEntries = manager.builtInMapEntries.Concat(new[] { entry }).ToArray();
                city.Entry = entry;
            }
        }

        private static Sprite LoadPreview(string id)
        {
            try
            {
                using var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream($"RavenM.assets.cities.{id}.jpg");
                if (resource == null)
                    return null;
                using var memory = new MemoryStream();
                resource.CopyTo(memory);
                var texture = new Texture2D(2, 2, TextureFormat.RGB24, false) { name = id };
                texture.LoadImage(memory.ToArray(), true);
                return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), Vector2.zero, 100f);
            }
            catch (Exception exception)
            {
                Plugin.logger.LogError($"Couldn't load the picture of {id}: {exception}");
                return null;
            }
        }

        /// <returns>null if the file is not one of the cities</returns>
        public static ISceneConstructor GetConstructor(string filePath)
        {
            string scene = Path.GetFileNameWithoutExtension(filePath);
            if (scene == null || !scene.StartsWith(SCENE_PREFIX, StringComparison.OrdinalIgnoreCase))
                return null;
            string id = scene.Substring(SCENE_PREFIX.Length);
            var city = CITIES.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));
            return city == null ? null : new CitySceneConstructor(city.Build);
        }
    }

    /// <summary>
    /// The first moment when the list of maps is there, but nothing has used it yet.
    /// </summary>
    [HarmonyPatch(typeof(ModManager), nameof(ModManager.OnGameManagerStart))]
    public class RegisterCityMapsPatch
    {
        static void Prefix(ModManager __instance)
        {
            try
            {
                CityMaps.Register(__instance);
            }
            catch (Exception exception)
            {
                Plugin.logger.LogError($"Couldn't add the city maps: {exception}");
            }
        }
    }

    /// <summary>
    /// On the largest maps, the water has to be larger than that of the game.
    /// </summary>
    [HarmonyPatch(typeof(PathfindingManager), "SetupScanHelpers")]
    public class CoverWaterPatch
    {
        static void Postfix(List<GameObject> ___instantiatedRecastWaterMeshes)
        {
            CitySceneConstructor.CoverWater(___instantiatedRecastWaterMeshes);
        }
    }

    /// <summary>
    /// The game reads a map of its editor from a file here. The cities have none.
    /// </summary>
    [HarmonyPatch(typeof(MapDescriptor), nameof(MapDescriptor.LoadFile))]
    public class LoadCityMapPatch
    {
        static bool Prefix(string filePath, ref MapDescriptor.ParseResult __result)
        {
            var constructor = CityMaps.GetConstructor(filePath);
            if (constructor == null)
                return true;
            __result = new MapDescriptor.ParseResult(constructor, constructor);
            return false;
        }
    }

    /// <summary>
    /// Players tell each other the number of a point, so they all need the same order.
    /// </summary>
    [HarmonyPatch(typeof(ActorManager), "SetupAllSpawnPointInformation")]
    public class CityPointOrderPatch
    {
        static void Postfix(ActorManager __instance)
        {
            __instance.spawnPoints = CitySceneConstructor.Sort(__instance.spawnPoints);
        }
    }

    /// <summary>
    /// The game gives a vehicle to any point in reach. In a city it belongs to the closest one.
    /// </summary>
    [HarmonyPatch(typeof(SpawnPoint), nameof(SpawnPoint.FindNearbyStuff))]
    public class CitySpawnersPatch
    {
        static bool Prefix(SpawnPoint __instance) => !CitySceneConstructor.GiveSpawners(__instance);
    }
}
