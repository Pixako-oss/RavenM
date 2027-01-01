using System;
using System.Collections.Generic;
using System.Linq;

namespace RavenM.Vehicles
{
    /// <summary>
    /// All vehicles that the mod adds, as plain data. Works outside of the game.
    /// </summary>
    public static class VehicleModels
    {
        public const string LANDING_CRAFT = "landing_craft";
        public const string DESTROYER = "destroyer";
        public const string CRUISER = "cruiser";
        public const string BATTLESHIP = "battleship";
        public const string AIRCRAFT_CARRIER = "aircraft_carrier";
        public const string CONVOY_SHIP = "convoy_ship";
        public const string MOBILE_ARTILLERY = "mobile_artillery";

        /// <summary>How far bots can be from the side of a ship to climb on board</summary>
        public const float BOARDING_DISTANCE = 8f;

        private static readonly Dictionary<string, Func<VehicleModel>> builders = new Dictionary<string, Func<VehicleModel>>
        {
            [LANDING_CRAFT] = LandingCraft.Build,
            [DESTROYER] = Destroyer.Build,
            [CRUISER] = Cruiser.Build,
            [BATTLESHIP] = Battleship.Build,
            [AIRCRAFT_CARRIER] = AircraftCarrier.Build,
            [CONVOY_SHIP] = ConvoyShip.Build,
            [MOBILE_ARTILLERY] = MobileArtillery.Build,
        };

        private static readonly Dictionary<string, VehicleModel> models = new Dictionary<string, VehicleModel>();

        public static IEnumerable<string> Ids => builders.Keys;

        /// <summary>
        /// Has the size and the draft of a vehicle in meters. Null if there is no such vehicle.
        /// </summary>
        public static VehicleModel Find(string id)
        {
            if (id == null || !builders.TryGetValue(id, out var build))
                return null;
            if (!models.TryGetValue(id, out var model))
            {
                model = build();
                // The game lets whoever has the first seat drive, and fills the others in this order.
                var seats = model.Seats.OrderBy(x => (int)x.Kind).ThenBy(x => x.IsEnclosed ? 0 : 1).ToList();
                model.Seats.Clear();
                model.Seats.AddRange(seats);
                var exits = new ModelExits(model);
                exits.Find();
                exits.FindBoarding();
                models[id] = model;
            }
            return model;
        }
    }
}
