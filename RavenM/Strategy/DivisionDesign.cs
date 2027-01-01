using System;
using System.Collections.Generic;
using System.Linq;
using SimpleJSON;

namespace RavenM.Strategy
{
    /// <summary>
    /// Soldiers of a division with the same weapons.
    /// </summary>
    public class SoldierGroup
    {
        public int Count = 1;

        /// <summary>
        /// One id of `Arsenal` for each `WeaponSlot`, or empty.
        /// </summary>
        public string[] Weapons = { string.Empty, string.Empty, string.Empty, string.Empty };

        /// <summary>
        /// What each of them costs. Set by `DivisionDesign.UpdatePrices`.
        /// </summary>
        public int Price;
    }

    public class VehicleGroup
    {
        public string Kind = string.Empty;
        public int Count = 1;
        public int Price;
    }

    /// <summary>
    /// What a division is made of. Players can make their own ones and keep them.
    /// </summary>
    public class DivisionDesign
    {
        public const int MAX_SOLDIERS = 30;
        public const int MAX_VEHICLES = 6;
        public const int MAX_PLANES = 4;
        public const int MAX_GROUPS = 6;
        public const int MAX_NAME = 24;
        private const int MAX_ICON = 32;

        public string Name = string.Empty;

        /// <summary>
        /// The sign that the player has chosen from `DivisionIcons`, or empty for the usual one.
        /// </summary>
        public string Icon = string.Empty;
        public bool IsNaval;

        /// <summary>
        /// Has nothing but planes, and one pilot for each.
        /// </summary>
        public bool IsAir;
        public List<SoldierGroup> Soldiers = new List<SoldierGroup>();
        public List<VehicleGroup> Vehicles = new List<VehicleGroup>();

        public int SoldierCount => Soldiers.Sum(x => x.Count);
        public int VehicleCount => Vehicles.Sum(x => x.Count);
        public int Price => Soldiers.Sum(x => x.Count * x.Price) + Vehicles.Sum(x => x.Count * x.Price);

        public bool IsConvoy => IsNaval && Vehicles.Any(x => Arsenal.FindVehicle(x.Kind)?.IsConvoy == true);

        public int MaxVehicles => IsAir ? MAX_PLANES : MAX_VEHICLES;

        public bool Fits(VehicleKind kind) => kind.IsNaval == IsNaval && kind.IsAir == IsAir;

        /// <returns>why such a division can't be built, or null if it can</returns>
        public string Check(Arsenal arsenal)
        {
            if (string.IsNullOrEmpty(Name.Trim()) || Name.Length > MAX_NAME)
                return "The division needs a name.";
            if (Soldiers.Count > MAX_GROUPS || Vehicles.Count > MAX_GROUPS)
                return $"There can be {MAX_GROUPS} different kinds at most.";
            if (Soldiers.Any(x => x.Count < 1 || x.Count > MAX_SOLDIERS) || Vehicles.Any(x => x.Count < 1 || x.Count > MAX_VEHICLES))
                return "The numbers are not possible.";
            if (SoldierCount < 1)
                return "The division needs soldiers.";
            if (SoldierCount > MAX_SOLDIERS)
                return $"There can be {MAX_SOLDIERS} soldiers at most.";
            if (IsNaval && IsAir)
                return "Ships and planes can't be mixed.";
            if (VehicleCount > MaxVehicles)
                return $"There can be {MaxVehicles} {(IsAir ? "planes" : "vehicles")} at most.";
            if (IsAir && VehicleCount == 0)
                return "An air division needs a plane.";
            if (IsAir && (SoldierCount != VehicleCount || Soldiers.Count != 1))
                return "An air division has one pilot for each plane.";
            if (VehicleCount > SoldierCount)
                return "Each vehicle needs a driver.";
            foreach (var group in Vehicles)
            {
                var kind = Arsenal.FindVehicle(group.Kind);
                if (kind == null)
                    return $"The vehicle \"{group.Kind}\" is unknown.";
                if (!Fits(kind))
                    return "Ships, planes, and land vehicles can't be mixed.";
            }
            if (IsNaval && VehicleCount == 0)
                return "A naval division needs a ship.";
            foreach (var group in Soldiers)
            {
                if (group.Weapons.Length != 4)
                    return "The weapons are not possible.";
                for (int i = 0; i < group.Weapons.Length; i++)
                {
                    if (group.Weapons[i] == string.Empty)
                        continue;
                    var weapon = arsenal.FindWeapon(group.Weapons[i]);
                    if (weapon == null)
                        return $"The weapon \"{group.Weapons[i]}\" is not in this game.";
                    if ((int)weapon.Slot != i)
                        return $"{weapon.Name} does not fit there.";
                }
                if (group.Weapons.All(x => x == string.Empty))
                    return "Every soldier needs a weapon.";
            }
            return null;
        }

        public void UpdatePrices(Arsenal arsenal)
        {
            foreach (var group in Soldiers)
                group.Price = Arsenal.SOLDIER_PRICE + group.Weapons.Sum(x => arsenal.FindWeapon(x)?.Price ?? 0);
            foreach (var group in Vehicles)
                group.Price = Arsenal.FindVehicle(group.Kind)?.Price ?? 0;
        }

        public DivisionDesign Copy() => FromJson(ToJson());

        #region JSON

        public JSONNode ToJson()
        {
            var json = new JSONObject();
            json["name"] = Name;
            if (Icon != string.Empty)
                json["icon"] = new JSONString(Icon);
            json["naval"] = IsNaval;
            json["air"] = IsAir;
            var soldiers = new JSONArray();
            foreach (var group in Soldiers)
            {
                var item = new JSONArray();
                item.Add(group.Count);
                item.Add(group.Price);
                foreach (string weapon in group.Weapons)
                    item.Add(new JSONString(weapon));
                soldiers.Add(item);
            }
            json["soldiers"] = soldiers;
            var vehicles = new JSONArray();
            foreach (var group in Vehicles)
            {
                var item = new JSONArray();
                item.Add(group.Count);
                item.Add(group.Price);
                item.Add(new JSONString(group.Kind));
                vehicles.Add(item);
            }
            json["vehicles"] = vehicles;
            return json;
        }

        /// <summary>
        /// The result can come from another player, so it has to be checked.
        /// </summary>
        public static DivisionDesign FromJson(JSONNode json)
        {
            return new DivisionDesign
            {
                Name = json["name"].Value,
                Icon = json["icon"].Value.Length <= MAX_ICON ? json["icon"].Value : string.Empty,
                IsNaval = json["naval"].AsBool,
                IsAir = json["air"].AsBool,
                Soldiers = json["soldiers"].Children.Select(x => new SoldierGroup
                {
                    Count = x[0].AsInt,
                    Price = x[1].AsInt,
                    Weapons = Enumerable.Range(2, 4).Select(i => x[i].Value).ToArray(),
                }).ToList(),
                Vehicles = json["vehicles"].Children.Select(x => new VehicleGroup { Count = x[0].AsInt, Price = x[1].AsInt, Kind = x[2].Value }).ToList(),
            };
        }

        #endregion

        #region Ready-made

        private static SoldierGroup Group(int count, string primary, string secondary, string gear, string largeGear = "")
        {
            return new SoldierGroup { Count = count, Weapons = new[] { primary, secondary, gear, largeGear } };
        }

        private static SoldierGroup Riflemen(int count) => Group(count, "@ASSAULT", "@HANDGUNS", "@GRENADES");
        private static SoldierGroup Gunners(int count) => Group(count, "@SUPPORT", "@HANDGUNS", "#ResupplyAmmo");
        private static SoldierGroup Medics(int count) => Group(count, "@ASSAULT", "@HANDGUNS", "#ResupplyHealth");
        private static SoldierGroup Marksmen(int count) => Group(count, "@MARKSMAN", "@HANDGUNS", "@GRENADES");
        private static SoldierGroup Rockets(int count) => Group(count, "@ASSAULT", "", "@GRENADES", "@ANTI ARMOR");
        public static SoldierGroup Pilots(int count) => Group(count, "@CLOSE QUARTERS", "@HANDGUNS", "#ResupplyHealth");
        private static SoldierGroup Crew(int count) => Group(count, "@CLOSE QUARTERS", "@HANDGUNS", "#Repair");

        private static SoldierGroup Sailors(int count) => Group(count, "", "@HANDGUNS", "#Repair");

        /// <summary>
        /// Divisions that everyone has from the start.
        /// </summary>
        public static List<DivisionDesign> CreateDefaults(Arsenal arsenal)
        {
            var designs = new List<DivisionDesign>
            {
                new DivisionDesign
                {
                    Name = "Infantry",
                    Soldiers = { Riflemen(18), Gunners(4), Medics(3), Marksmen(2), Rockets(3) },
                },
                new DivisionDesign
                {
                    Name = "Motorized",
                    Soldiers = { Riflemen(20), Gunners(4), Medics(2), Rockets(4) },
                    Vehicles = { new VehicleGroup { Kind = "JeepMachineGun", Count = 2 }, new VehicleGroup { Kind = "Jeep", Count = 2 } },
                },
                new DivisionDesign
                {
                    Name = "Armored",
                    Soldiers = { Riflemen(12), Crew(12), Rockets(6) },
                    Vehicles = { new VehicleGroup { Kind = "Tank", Count = 2 }, new VehicleGroup { Kind = "Apc", Count = 1 } },
                },
                new DivisionDesign
                {
                    Name = "Artillery",
                    Soldiers = { Riflemen(15), Crew(9), Rockets(4), Medics(2) },
                    Vehicles = { new VehicleGroup { Kind = "mobile_artillery", Count = 2 }, new VehicleGroup { Kind = "JeepMachineGun", Count = 1 } },
                },
                new DivisionDesign
                {
                    Name = "Airborne",
                    Soldiers = { Riflemen(20), Marksmen(4), Medics(2), Rockets(4) },
                    Vehicles = { new VehicleGroup { Kind = "TransportHelicopter", Count = 1 }, new VehicleGroup { Kind = "AttackHelicopter", Count = 1 } },
                },
                new DivisionDesign
                {
                    Name = "Convoy",
                    IsNaval = true,
                    Soldiers = { Sailors(8) },
                    Vehicles = { new VehicleGroup { Kind = "convoy_ship", Count = 2 } },
                },
                new DivisionDesign
                {
                    Name = "Patrol boats",
                    IsNaval = true,
                    Soldiers = { Crew(12), Rockets(4), Gunners(4) },
                    Vehicles = { new VehicleGroup { Kind = "Rhib", Count = 3 }, new VehicleGroup { Kind = "AttackBoat", Count = 1 } },
                },
                new DivisionDesign
                {
                    Name = "Attack boats",
                    IsNaval = true,
                    Soldiers = { Crew(20), Rockets(6), Gunners(4) },
                    Vehicles = { new VehicleGroup { Kind = "AttackBoat", Count = 4 } },
                },
                new DivisionDesign
                {
                    Name = "Cruiser group",
                    IsNaval = true,
                    Soldiers = { Crew(20), Medics(2), Rockets(4) },
                    Vehicles = { new VehicleGroup { Kind = "cruiser", Count = 1 }, new VehicleGroup { Kind = "destroyer", Count = 1 } },
                },
                new DivisionDesign
                {
                    Name = "Battleship group",
                    IsNaval = true,
                    Soldiers = { Crew(24), Medics(2), Rockets(4) },
                    Vehicles = { new VehicleGroup { Kind = "battleship", Count = 1 }, new VehicleGroup { Kind = "destroyer", Count = 1 } },
                },
                new DivisionDesign
                {
                    Name = "Carrier group",
                    IsNaval = true,
                    Soldiers = { Crew(24), Medics(2), Rockets(4) },
                    Vehicles = { new VehicleGroup { Kind = "aircraft_carrier", Count = 1 }, new VehicleGroup { Kind = "destroyer", Count = 1 } },
                },
                new DivisionDesign
                {
                    Name = "Fighters",
                    IsAir = true,
                    Soldiers = { Pilots(2) },
                    Vehicles = { new VehicleGroup { Kind = "AttackPlane", Count = 2 } },
                },
                new DivisionDesign
                {
                    Name = "Bombers",
                    IsAir = true,
                    Soldiers = { Pilots(4) },
                    Vehicles = { new VehicleGroup { Kind = "BomberPlane", Count = 2 }, new VehicleGroup { Kind = "AttackPlane", Count = 2 } },
                },
            };
            foreach (var design in designs)
                design.UpdatePrices(arsenal);
            return designs;
        }

        #endregion
    }
}
