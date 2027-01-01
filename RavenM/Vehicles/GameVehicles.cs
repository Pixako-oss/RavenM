using System;
using System.Collections.Generic;
using UnityEngine;

namespace RavenM.Vehicles
{
    /// <summary>
    /// A vehicle of the mod that can be spawned.
    /// </summary>
    public class GameVehicle
    {
        public string Id;
        public string Name;
        /// <summary>Has a `Vehicle`. Spawn it like a prefab of the game, for example with `VehicleSpawner.prefab`.</summary>
        public GameObject Prefab;
        /// <summary>The size in meters, and the spots for planes</summary>
        public VehicleModel Model;

        public int Seats => Model.Seats.Count;
    }

    /// <summary>
    /// The vehicles that the mod adds to the game: three ships and a mobile artillery.
    /// </summary>
    public static class Vehicles
    {
        private static readonly Dictionary<string, GameVehicle> vehicles = new Dictionary<string, GameVehicle>();
        private static readonly HashSet<string> ready = new HashSet<string>();

        /// <summary>
        /// Builds all vehicles out of parts of the game's own ones. Everyone needs this before a battle, so that the others'
        /// vehicles can appear.
        /// </summary>
        public static void Create(ActorManager manager)
        {
            if (vehicles.Count > 0)
                return;
            GameVehicleBuilder builder = null;
            foreach (string id in VehicleModels.Ids)
            {
                try
                {
                    builder = builder ?? new GameVehicleBuilder(manager);
                    var model = VehicleModels.Find(id);
                    var prefab = builder.Build(model);
                    IngameNetManager.TagPrefab(prefab);
                    vehicles[id] = new GameVehicle { Id = id, Name = model.Name, Prefab = prefab, Model = model };
                    Plugin.logger.LogInfo($"Built vehicle {model.Name} with {model.Seats.Count} seats");
                }
                catch (Exception e)
                {
                    Plugin.logger.LogError($"Could not build vehicle {id}: {e}");
                }
            }
        }

        /// <summary>
        /// Null if there is no such vehicle. The ids are in `VehicleModels`.
        /// </summary>
        public static GameVehicle Find(string id)
        {
            if (id == null || !vehicles.TryGetValue(id, out var vehicle) || vehicle.Prefab == null)
                return null;
            // Needs the game's sounds and mixers, which may not be there yet when the vehicle is built.
            if (ready.Add(id))
                GameManager.SetupVehiclePrefab(vehicle.Prefab, GameManager.instance.sceneContentInfo);
            return vehicle;
        }
    }
}
