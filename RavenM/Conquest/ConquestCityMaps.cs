namespace RavenM.Conquest
{
    /// <summary>
    /// The maps that were made for the cities on the Earth board.
    /// </summary>
    public static class ConquestCityMaps
    {
        /// <summary>
        /// The city maps are among the built-in maps of the game, with this in front of the id of the city.
        /// </summary>
        public const string SCENE_PREFIX = Cities.CityMaps.SCENE_PREFIX;

        /// <param name="city">The id from `EarthBoard`</param>
        /// <returns>null if the city has no map yet, so that any other map is used</returns>
        public static MapEntryData Find(string city)
        {
            return Cities.CityMaps.Find(city);
        }
    }
}
