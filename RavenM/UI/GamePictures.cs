using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RavenM.Strategy;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// The game's own pictures of weapons, vehicles and soldiers, including those of mods.
    /// It has the weapons ready, and can take photos of the rest like for the shop of its campaign.
    /// </summary>
    public static class GamePictures
    {
        private const int PHOTO_WIDTH = 384;
        private const int PHOTO_HEIGHT = 256;

        // New in EA41, so the libraries that we build with don't have it.
        private static readonly MethodInfo RENDER_VEHICLE = AccessTools.Method(typeof(RuntimePortraitGenerator), "RenderVehiclePortrait",
            new[] { typeof(VehicleInfo), typeof(int), typeof(int), typeof(int) });

        private static Arsenal shownArsenal;
        private static readonly Dictionary<string, Picture> weapons = new Dictionary<string, Picture>();

        // Null for those that did not work.
        private static readonly Dictionary<string, Picture> photos = new Dictionary<string, Picture>();
        private static readonly Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
        private static readonly Queue<KeyValuePair<string, Func<Texture>>> waiting = new Queue<KeyValuePair<string, Func<Texture>>>();

        // The one that was taken in the last frame, and has to be taken again.
        private static string preparedPhoto;

        /// <summary>
        /// Look again which vehicles and soldiers are set up in Instant Action.
        /// </summary>
        public static void Refresh()
        {
            prefabs.Clear();
            photos.Remove(GetPortraitKey(0));
            photos.Remove(GetPortraitKey(1));
        }

        /// <returns>null if the game has none</returns>
        public static Picture GetWeapon(string id)
        {
            var arsenal = GameArsenal.Get();
            if (shownArsenal != arsenal)
            {
                shownArsenal = arsenal;
                weapons.Clear();
            }
            if (weapons.TryGetValue(id, out var picture) && (picture == null || picture.Texture != null))
                return picture;

            picture = null;
            try
            {
                var sprite = GameArsenal.FindWeapons(id).Select(x => x.uiSprite != null ? x.uiSprite : x.prefab.GetComponent<Weapon>()?.uiSprite).FirstOrDefault(x => x != null);
                if (sprite != null)
                    picture = new Picture(sprite.texture, GetArea(sprite));
            }
            catch (Exception e)
            {
                Plugin.logger.LogWarning($"Cannot show a picture of the weapon {id}: {e}");
            }
            return weapons[id] = picture;
        }

        /// <summary>
        /// Where the sprite is in its texture, which it can share with others.
        /// </summary>
        private static Rect GetArea(Sprite sprite)
        {
            if (!sprite.packed || sprite.packingMode != SpritePackingMode.Tight)
                return sprite.textureRect;
            // The game can't tell the area of these, but their corners are known.
            var corners = sprite.uv;
            float width = sprite.texture.width, height = sprite.texture.height;
            return Rect.MinMaxRect(corners.Min(x => x.x) * width, corners.Min(x => x.y) * height, corners.Max(x => x.x) * width, corners.Max(x => x.y) * height);
        }

        /// <returns>null if there is none, or none yet</returns>
        public static Picture GetVehicle(string kind, int team)
        {
            team = Mathf.Clamp(team, 0, 1);
            string place = $"{kind} {team}";
            if (!prefabs.TryGetValue(place, out var prefab))
                prefabs[place] = prefab = GameArsenal.FindUsualVehicle(kind, team);
            return prefab == null ? null : GetPhoto($"{prefab.GetInstanceID()} {team}", () =>
            {
                // The same view as in the shop of the campaign.
                RuntimePortraitGenerator.ApplyOffset(new Vector3(0f, 0f, -1f), Quaternion.Euler(15f, 45f, 0f));
                return (Texture)RENDER_VEHICLE.Invoke(null, new object[] { VehicleInfo.GetFromPrefab(prefab) ?? new VehicleInfo(prefab, null), team, PHOTO_WIDTH, PHOTO_HEIGHT });
            });
        }

        private static string GetPortraitKey(int team) => $"soldier {team}";

        /// <returns>null if there is none, or none yet</returns>
        public static Picture GetSoldier(int team)
        {
            team = Mathf.Clamp(team, 0, 1);
            return GetPhoto(GetPortraitKey(team), () => RuntimePortraitGenerator.RenderTeamPortrait(team));
        }

        private static Picture GetPhoto(string key, Func<Texture> take)
        {
            if (photos.TryGetValue(key, out var photo) && (photo == null || photo.Texture != null))
                return photo;
            if (waiting.All(x => x.Key != key))
                waiting.Enqueue(new KeyValuePair<string, Func<Texture>>(key, take));
            return null;
        }

        /// <summary>
        /// Take one photo that somebody wanted to see. One in each frame keeps the menu smooth.
        /// The game takes all photos with the same render texture, and a copy of it can still show what was there before. So each
        /// photo is taken twice, and only the one of the second frame is kept.
        /// </summary>
        public static void Update()
        {
            if (waiting.Count == 0 || RuntimePortraitGenerator.instance == null)
                return;

            var next = waiting.Peek();
            bool isReady = preparedPhoto == next.Key;
            try
            {
                var texture = next.Value();
                if (!isReady)
                {
                    UnityEngine.Object.Destroy(texture);
                    preparedPhoto = next.Key;
                    return;
                }
                waiting.Dequeue();
                preparedPhoto = null;
                texture.hideFlags = HideFlags.HideAndDontSave;
                photos[next.Key] = new Picture(texture);
            }
            catch (Exception e)
            {
                if (waiting.Count > 0 && waiting.Peek().Key == next.Key)
                    waiting.Dequeue();
                preparedPhoto = null;
                photos[next.Key] = null;
                Plugin.logger.LogWarning($"Cannot take a photo of {next.Key}: {e}");
                try
                {
                    // The light of the menu was changed for the photo.
                    AccessTools.Method(typeof(RuntimePortraitGenerator), "EndRender").Invoke(null, null);
                }
                catch (Exception endError)
                {
                    Plugin.logger.LogWarning($"Cannot clean up after the photo: {endError}");
                }
            }
        }
    }
}
