using System;
using System.Collections.Generic;
using System.Linq;

namespace RavenM.Strategy
{
    /// <summary>
    /// The slots of a soldier, in the order of the loadout.
    /// </summary>
    public enum WeaponSlot
    {
        Primary,
        Secondary,
        Gear,
        LargeGear,
    }

    public class WeaponKind
    {
        /// <summary>
        /// The name of a weapon in the game, or the mark for any weapon of a kind.
        /// </summary>
        public string Id = string.Empty;
        public string Name = string.Empty;
        public WeaponSlot Slot;
        public int Price;

        /// <summary>
        /// What it is good for: a tag such as "ASSAULT", or a type such as "Repair".
        /// </summary>
        public string Kind = string.Empty;

        public bool IsAny => Id.StartsWith(Arsenal.ANY_TAG) || Id.StartsWith(Arsenal.ANY_TYPE);
    }

    public class VehicleKind
    {
        /// <summary>
        /// The game's name for this type of vehicle, or the id of one of our own in `VehicleModels`.
        /// </summary>
        public string Id = string.Empty;
        public string Name = string.Empty;
        public bool IsNaval;
        public bool IsAir;

        /// <summary>
        /// How many planes can be based on it.
        /// </summary>
        public int PlaneRoom;

        /// <summary>
        /// Carries troops and supplies over the sea.
        /// </summary>
        public bool IsConvoy;
        public int Price;
    }

    /// <summary>
    /// Everything that a division can be made of, and what it costs.
    /// The general kinds are always there. The weapons of the game and its mods are added once it has loaded them, and are the
    /// same for everyone in the lobby.
    /// </summary>
    public class Arsenal
    {
        /// <summary>
        /// Any weapon with a tag of the game, such as "@ASSAULT".
        /// </summary>
        public const string ANY_TAG = "@";

        /// <summary>
        /// Any gear of a type of the game, such as "#Repair".
        /// </summary>
        public const string ANY_TYPE = "#";

        /// <summary>
        /// What a soldier costs without any weapons.
        /// </summary>
        public const int SOLDIER_PRICE = 5;

        private static readonly Dictionary<string, int> TAG_PRICES = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            { "HANDGUNS", 1 }, { "PDW", 2 }, { "CLOSE QUARTERS", 3 }, { "ASSAULT", 4 }, { "STEALTH", 5 }, { "MARKSMAN", 7 }, { "SUPPORT", 7 },
            { "GRENADES", 1 }, { "EQUIPMENT", 2 }, { "ANTI ARMOR", 9 },
        };
        private static readonly int[] SLOT_PRICES = { 4, 1, 1, 6 };
        private static readonly string[] SLOT_KINDS = { "ASSAULT", "HANDGUNS", "EQUIPMENT", "ANTI ARMOR" };

        public readonly List<WeaponKind> Weapons = new List<WeaponKind>();
        private readonly Dictionary<string, WeaponKind> weaponsById = new Dictionary<string, WeaponKind>();

        public static readonly VehicleKind[] Vehicles =
        {
            new VehicleKind { Id = "Quad", Name = "Quad bike", Price = 25 },
            new VehicleKind { Id = "Jeep", Name = "Jeep", Price = 40 },
            new VehicleKind { Id = "JeepMachineGun", Name = "Jeep with machine gun", Price = 70 },
            new VehicleKind { Id = "Apc", Name = "Armored carrier", Price = 150 },
            new VehicleKind { Id = "Tank", Name = "Tank", Price = 260 },
            new VehicleKind { Id = "mobile_artillery", Name = "Mobile artillery", Price = 300 },
            new VehicleKind { Id = "TransportHelicopter", Name = "Transport helicopter", Price = 180 },
            new VehicleKind { Id = "AttackHelicopter", Name = "Attack helicopter", Price = 320 },
            new VehicleKind { Id = "Rhib", Name = "Speedboat", IsNaval = true, Price = 60 },
            new VehicleKind { Id = "AttackBoat", Name = "Attack boat", IsNaval = true, Price = 170 },
            new VehicleKind { Id = "landing_craft", Name = "Landing craft", IsNaval = true, Price = 110 },
            new VehicleKind { Id = "convoy_ship", Name = "Convoy ship", IsNaval = true, IsConvoy = true, Price = 60 },
            new VehicleKind { Id = "destroyer", Name = "Destroyer", IsNaval = true, Price = 550 },
            new VehicleKind { Id = "cruiser", Name = "Cruiser", IsNaval = true, Price = 900 },
            new VehicleKind { Id = "battleship", Name = "Battleship", IsNaval = true, Price = 1600 },
            new VehicleKind { Id = "aircraft_carrier", Name = "Aircraft carrier", IsNaval = true, PlaneRoom = 4, Price = 900 },
            new VehicleKind { Id = "AttackPlane", Name = "Fighter", IsAir = true, Price = 300 },
            new VehicleKind { Id = "BomberPlane", Name = "Bomber", IsAir = true, Price = 380 },
        };

        public Arsenal()
        {
            AddAny("@ASSAULT", "Any assault rifle", WeaponSlot.Primary);
            AddAny("@CLOSE QUARTERS", "Any close quarters weapon", WeaponSlot.Primary);
            AddAny("@SUPPORT", "Any machine gun", WeaponSlot.Primary);
            AddAny("@MARKSMAN", "Any marksman rifle", WeaponSlot.Primary);
            AddAny("@STEALTH", "Any silent weapon", WeaponSlot.Primary);
            AddAny("@HANDGUNS", "Any handgun", WeaponSlot.Secondary);
            AddAny("@PDW", "Any personal defense weapon", WeaponSlot.Secondary);
            AddAny("@GRENADES", "Any grenade", WeaponSlot.Gear);
            AddAny("#ResupplyHealth", "Medic bag", WeaponSlot.Gear);
            AddAny("#ResupplyAmmo", "Ammo bag", WeaponSlot.Gear);
            AddAny("#Repair", "Repair tool", WeaponSlot.Gear);
            AddAny("@ANTI ARMOR", "Any anti-tank weapon", WeaponSlot.LargeGear);
        }

        private void AddAny(string id, string name, WeaponSlot slot)
        {
            Add(new WeaponKind { Id = id, Name = name, Slot = slot, Price = GetPrice(slot, id.StartsWith(ANY_TAG) ? id.Substring(1) : "EQUIPMENT"), Kind = id.Substring(1) });
        }

        private static int GetPrice(WeaponSlot slot, params string[] tags)
        {
            int price = (tags ?? new string[0]).Select(x => x != null && TAG_PRICES.TryGetValue(x.Trim(), out int value) ? value : 0).DefaultIfEmpty(0).Max();
            return price > 0 ? price : SLOT_PRICES[(int)slot];
        }

        /// <summary>
        /// Add a weapon of the game. Those with the same name count as one.
        /// </summary>
        /// <param name="type">The type of the game for gear that is not a weapon, such as "Repair"</param>
        public void Add(string name, WeaponSlot slot, string[] tags, string type = null)
        {
            string kind = type != null && weaponsById.ContainsKey(ANY_TYPE + type) ? type
                // The one that sets the price.
                : (tags ?? new string[0]).Where(x => x != null && TAG_PRICES.ContainsKey(x.Trim())).OrderByDescending(x => TAG_PRICES[x.Trim()]).FirstOrDefault()?.Trim().ToUpperInvariant();
            Add(new WeaponKind { Id = name, Name = name, Slot = slot, Price = GetPrice(slot, tags), Kind = kind ?? SLOT_KINDS[(int)slot] });
        }

        private void Add(WeaponKind weapon)
        {
            if (weaponsById.ContainsKey(weapon.Id))
                return;
            weaponsById[weapon.Id] = weapon;
            Weapons.Add(weapon);
        }

        /// <returns>null if this weapon is not there, such as when its mod is missing</returns>
        public WeaponKind FindWeapon(string id)
        {
            return id != null && weaponsById.TryGetValue(id, out var weapon) ? weapon : null;
        }

        public static VehicleKind FindVehicle(string id) => Vehicles.FirstOrDefault(x => x.Id == id);
    }
}
