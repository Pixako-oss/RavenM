using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Strategy;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// The signs of the divisions. Each design has one that fits what it is made of, unless the player has chosen another one.
    /// </summary>
    public static class DivisionIcons
    {
        public class Group
        {
            public readonly string Name;
            public readonly string[] Icons;

            public Group(string name, params string[] icons)
            {
                Name = name;
                Icons = icons;
            }
        }

        /// <summary>
        /// The names are part of the designs that players have saved, so they have to stay the same.
        /// </summary>
        public static readonly Group[] GROUPS =
        {
            new Group("INFANTRY", "rifleman", "soldier", "helmet", "run-fast", "gunner", "marksman", "knife-military", "parachute", "scout", "medic", "engineer"),
            new Group("VEHICLES", "Jeep", "JeepMachineGun", "truck", "motorbike", "Quad", "Apc", "Tank", "mobile_artillery"),
            new Group("ARTILLERY", "cannon", "shell", "target", "bomb", "nuke", "rocketeer"),
            new Group("NAVAL", "strait", "ship-wheel", "sail-boat", "submarine", "waves", "AttackBoat", "destroyer", "battleship", "aircraft_carrier", "convoy_ship"),
            new Group("AIR", "jet", "bomber", "airplane", "wings", "helicopter", "AttackHelicopter", "rocket-launch", "bird"),
            new Group("SIGNS", "star", "shield", "shield-star", "sword-cross", "axe-battle", "crown", "medal", "trophy", "flag-variant", "lightning-bolt", "fire",
                "snowflake", "white-balance-sunny", "weather-night", "terrain", "pine-tree", "radioactive", "biohazard", "chess-knight", "chess-rook"),
            new Group("MISC", "skull", "skull-crossbones", "pirate", "ghost", "ninja", "robot", "alien", "emoticon-devil", "emoticon-cool", "space-invaders", "ufo",
                "cat", "dog", "duck", "shark", "spider", "snake", "owl", "bat", "penguin", "paw", "horse-variant", "unicorn-variant", "elephant", "pig", "rabbit", "panda",
                "heart", "cards-spade", "cards-club", "dice-5", "clover", "pizza", "hamburger", "beer", "mushroom", "fruit-pineapple", "halloween", "mustache",
                "sunglasses", "guitar-electric", "coffin", "bone"),
        };

        // The order in `division_icons.png`, which `tools/icons/build_division_icons.js` makes from this list. All others are in `Icons`.
        private static readonly string[] SHEET =
        {
            "run-fast", "knife-military", "parachute", "truck", "motorbike", "target", "bomb", "nuke", "ship-wheel", "sail-boat", "submarine", "waves",
            "airplane", "helicopter", "rocket-launch", "bird", "star", "shield", "shield-star", "sword-cross", "axe-battle", "crown", "medal", "trophy",
            "flag-variant", "lightning-bolt", "fire", "snowflake", "white-balance-sunny", "weather-night", "terrain", "pine-tree", "radioactive", "biohazard",
            "chess-knight", "chess-rook", "skull", "skull-crossbones", "pirate", "ghost", "ninja", "robot", "alien", "emoticon-devil", "emoticon-cool",
            "space-invaders", "ufo", "cat", "dog", "duck", "shark", "spider", "snake", "owl", "bat", "penguin", "paw", "horse-variant", "unicorn-variant",
            "elephant", "pig", "rabbit", "panda", "heart", "cards-spade", "cards-club", "dice-5", "clover", "pizza", "hamburger", "beer", "mushroom",
            "fruit-pineapple", "halloween", "mustache", "sunglasses", "guitar-electric", "coffin", "bone",
        };
        private const int COLUMNS = 10;
        private const int CELL = 96;

        private static readonly HashSet<string> known = new HashSet<string>(GROUPS.SelectMany(x => x.Icons));
        private static readonly Dictionary<string, Picture> pictures = new Dictionary<string, Picture>();
        private static Texture2D sheet;

        /// <summary>
        /// The one that a design has if the player has not chosen any.
        /// </summary>
        public static string GetUsual(DivisionDesign design)
        {
            bool Has(string kind) => design.Vehicles.Any(x => x.Kind == kind);
            if (design.IsNaval)
                return design.IsConvoy ? "convoy_ship" : Has("aircraft_carrier") ? "aircraft_carrier" : "strait";
            if (design.IsAir)
                return Has("BomberPlane") ? "bomber" : "jet";
            return design.Vehicles.Any(x => x.Kind.EndsWith("Helicopter")) ? "helicopter"
                : Has("mobile_artillery") ? "cannon"
                : Has("Tank") ? "Tank"
                : Has("Apc") ? "Apc"
                : design.Vehicles.Count > 0 ? "Jeep" : "rifleman";
        }

        public static void Draw(Rect rect, DivisionDesign design, Color color)
        {
            // It can come from another player.
            Draw(rect, known.Contains(design.Icon) ? design.Icon : GetUsual(design), color);
        }

        public static void Draw(Rect rect, string icon, Color color)
        {
            int index = Array.IndexOf(SHEET, icon);
            if (index == -1)
            {
                Icons.Draw(rect, icon, color);
                return;
            }
            if (sheet == null)
            {
                pictures.Clear();
                sheet = Load();
            }
            if (!pictures.TryGetValue(icon, out var picture))
            {
                // Textures start at the bottom.
                var area = new Rect(index % COLUMNS * CELL, sheet.height - (index / COLUMNS + 1) * CELL, CELL, CELL);
                pictures[icon] = picture = new Picture(sheet, area);
            }
            picture.Draw(rect, color);
        }

        private static Texture2D Load()
        {
            // White on black in the file, so that the edges don't get darker.
            var image = new Texture2D(2, 2);
            image.LoadImage(EarthMap.ReadResource("division_icons.png"));
            var pixels = image.GetPixels32();
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = new Color32(255, 255, 255, pixels[i].r);
            // With smaller versions, as most of them are drawn small.
            var texture = new Texture2D(image.width, image.height, TextureFormat.RGBA32, true) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels32(pixels);
            texture.Apply();
            UnityEngine.Object.Destroy(image);
            return texture;
        }
    }
}
