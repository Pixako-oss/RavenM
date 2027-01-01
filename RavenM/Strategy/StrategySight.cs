using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Conquest;

namespace RavenM.Strategy
{
    /// <summary>
    /// What each team can see, and where it is night.
    /// </summary>
    public partial class StrategyState
    {
        private const float CITY_SIGHT = 0.035f;
        private const float LAND_SIGHT = 0.025f;
        private const float NAVAL_SIGHT = 0.03f;
        private const float AIR_SIGHT = 0.045f;

        /// <summary>
        /// Seconds on the board.
        /// </summary>
        private const float DAY_LENGTH = 360f;
        public const float NIGHT_LENGTH = 9f; // hours
        public const float MIDNIGHT = 0.5f; // the darkest hour

        /// <summary>
        /// Are enemies hidden that are not close to anything of the own side? Chosen by the host for the whole game.
        /// </summary>
        public bool HasFog;

        public float GetSight(StrategyUnit unit) => DesignOf(unit).IsAir ? AIR_SIGHT : DesignOf(unit).IsNaval ? NAVAL_SIGHT : LAND_SIGHT;
        public static float GetSight(StrategyCity city) => CITY_SIGHT;

        /// <summary>
        /// Everyone in the lobby gets the whole board, so this is only about what is shown and which orders are possible.
        /// </summary>
        public bool CanSee(int team, BoardPoint point)
        {
            return !HasFog || SeesFromLand(team, Grid.CellAt(point)) || Cities.Any(x => x.Owner == team && x.Position.DistanceTo(point) < GetSight(x))
                // Most of them are far away, and there can be hundreds.
                || Units.Any(x => x.Team == team && Math.Abs(x.Position.Y - point.Y) < AIR_SIGHT && x.Position.DistanceTo(point) < GetSight(x));
        }

        // What each team sees of the other at a time, as the map and the computer ask for it again and again.
        private readonly Dictionary<StrategyUnit, bool>[] sight = { new Dictionary<StrategyUnit, bool>(), new Dictionary<StrategyUnit, bool>() };
        private float sightTime = -1f;
        private int sightCount;

        public bool CanSee(int team, StrategyUnit unit)
        {
            if (unit.Team == team || !HasFog)
                return true;
            if (sightTime != Time || sightCount != Units.Count)
            {
                sightTime = Time;
                sightCount = Units.Count;
                sight[0].Clear();
                sight[1].Clear();
            }
            if (!sight[team].TryGetValue(unit, out bool isSeen))
                sight[team][unit] = isSeen = CanSee(team, unit.Position);
            return isSeen;
        }

        /// <summary>
        /// The local time from 0 to 24. The night moves over the Earth from the east to the west.
        /// </summary>
        public float GetHour(float x)
        {
            float longitude = EarthBoard.LEFT + x / EarthBoard.WIDTH * 360f;
            // The game starts at noon in London.
            float hour = (12f + Time / DAY_LENGTH * 24f + longitude / 15f) % 24f;
            return hour < 0f ? hour + 24f : hour;
        }

        /// <summary>
        /// From 8 in the evening to 5 in the morning
        /// </summary>
        public static bool IsNight(float hour) => Math.Abs((hour - MIDNIGHT + 36f) % 24f - 12f) < NIGHT_LENGTH / 2f;
    }
}
