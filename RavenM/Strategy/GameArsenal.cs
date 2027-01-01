using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SimpleJSON;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RavenM.Strategy
{
    /// <summary>
    /// Connects the `Arsenal` with the weapons and vehicles that the game has loaded.
    /// </summary>
    public static class GameArsenal
    {
        private static Arsenal arsenal;
        private static int shownWeapons = -1;

        public static Arsenal Get()
        {
            var weapons = WeaponManager.instance != null ? WeaponManager.instance.allWeapons : null;
            int count = weapons?.Count ?? 0;
            // Mods can be loaded at any time in the menu.
            if (arsenal != null && shownWeapons == count)
                return arsenal;

            arsenal = new Arsenal();
            shownWeapons = count;
            foreach (var entry in weapons ?? new List<WeaponManager.WeaponEntry>())
            {
                // The bots have to be able to use them.
                if (entry != null && entry.usableByAi && !entry.hidden && entry.prefab != null && !string.IsNullOrEmpty(entry.name))
                    arsenal.Add(entry.name, (WeaponSlot)(int)entry.slot, entry.tags);
            }
            return arsenal;
        }

        /// <returns>null if nothing fits</returns>
        private static WeaponManager.WeaponEntry FindWeapon(string id, WeaponSlot slot)
        {
            var usable = WeaponManager.instance.allWeapons.Where(x => x != null && x.usableByAi && !x.hidden && x.prefab != null && (int)x.slot == (int)slot);
            if (!id.StartsWith(Arsenal.ANY_TAG) && !id.StartsWith(Arsenal.ANY_TYPE))
                return usable.FirstOrDefault(x => x.name == id);

            string kind = id.Substring(1);
            var fitting = usable.Where(x => x.isAvailableByDefault && (id.StartsWith(Arsenal.ANY_TAG)
                ? x.tags != null && x.tags.Any(tag => string.Equals(tag?.Trim(), kind, StringComparison.OrdinalIgnoreCase))
                : x.type.ToString() == kind)).ToList();
            return fitting.Count == 0 ? null : fitting[Random.Range(0, fitting.Count)];
        }

        /// <param name="usual">What the game would have given to this soldier. Replaces what is missing.</param>
        public static WeaponManager.LoadoutSet CreateLoadout(SoldierGroup group, WeaponManager.LoadoutSet usual)
        {
            WeaponManager.WeaponEntry Find(WeaponSlot slot, WeaponManager.WeaponEntry replacement)
            {
                string id = group.Weapons[(int)slot];
                return id == string.Empty ? null : FindWeapon(id, slot) ?? replacement;
            }

            return new WeaponManager.LoadoutSet
            {
                primary = Find(WeaponSlot.Primary, usual?.primary),
                secondary = Find(WeaponSlot.Secondary, usual?.secondary),
                gear1 = Find(WeaponSlot.Gear, usual?.gear1),
                gear2 = Find(WeaponSlot.LargeGear, usual?.gear2),
            };
        }

        /// <summary>
        /// The vehicle that a team uses for this kind. Comes from the Instant Action setup, which can have mods.
        /// </summary>
        /// <returns>null if there is none</returns>
        public static GameObject FindVehicle(string kind, int team)
        {
            var type = (VehicleSpawner.VehicleSpawnType)Enum.Parse(typeof(VehicleSpawner.VehicleSpawnType), kind);
            var prefab = VehicleSpawner.RollPrefab(team, type, RarityTier.Common, RarityTierFallback.LowerThenHigher, false);
            if (prefab != null)
                return prefab;
            int index = Array.IndexOf(VehicleSpawner.ALL_VEHICLE_TYPES, type);
            var defaults = ActorManager.instance.defaultVehiclePrefabs;
            return index >= 0 && index < defaults.Length ? defaults[index] : null;
        }
    }

    /// <summary>
    /// The division designs of this player. They stay for all later games.
    /// </summary>
    public static class DesignStore
    {
        private const int MAX_DESIGNS = 40;

        private static string SavePath => Path.Combine(Plugin.storageDirectoryPath, "Divisions.json");

        private static List<DivisionDesign> designs;

        /// <summary>
        /// Only those made by the player, without the ready-made ones.
        /// </summary>
        public static List<DivisionDesign> Designs => designs ??= Load();

        private static List<DivisionDesign> Load()
        {
            try
            {
                if (File.Exists(SavePath))
                    return JSON.Parse(File.ReadAllText(SavePath))["designs"].Children.Select(DivisionDesign.FromJson).ToList();
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot load the division designs: {e}");
                try
                {
                    // The next change would overwrite it.
                    File.Copy(SavePath, SavePath + ".broken", true);
                }
                catch (Exception copyError)
                {
                    Plugin.logger.LogError($"Cannot keep the old division designs: {copyError}");
                }
            }
            return new List<DivisionDesign>();
        }

        /// <returns>why it can't be saved, or null if it was</returns>
        public static string Save(DivisionDesign design, string previousName)
        {
            string error = design.Check(GameArsenal.Get());
            if (error != null)
                return error;
            if (DivisionDesign.CreateDefaults(new Arsenal()).Any(x => x.Name == design.Name))
                return "This name belongs to a ready-made division.";
            if (design.Name != previousName && Designs.Any(x => x.Name == design.Name))
                return "You already have a division with this name.";

            var copy = design.Copy();
            int index = Designs.FindIndex(x => x.Name == previousName);
            if (index == -1 && Designs.Count >= MAX_DESIGNS)
                return $"You can keep {MAX_DESIGNS} designs.";
            if (index == -1)
                Designs.Add(copy);
            else
                Designs[index] = copy;
            return Write();
        }

        public static string Delete(string name)
        {
            Designs.RemoveAll(x => x.Name == name);
            return Write();
        }

        private static string Write()
        {
            try
            {
                Directory.CreateDirectory(Plugin.storageDirectoryPath);
                var list = new JSONArray();
                foreach (var design in Designs)
                    list.Add(design.ToJson());
                var json = new JSONObject();
                json["designs"] = list;
                File.WriteAllText(SavePath, json.ToString());
                return null;
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot save the division designs: {e}");
                return "The design can't be saved. Look at the log for the reason.";
            }
        }
    }
}
