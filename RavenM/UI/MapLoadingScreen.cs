using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using RavenM.Cities;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RavenM.UI
{
    /// <summary>
    /// Shows what the game is doing while a map loads. Maps that are built by RavenM take long, and the game's own loading
    /// screen can be black behind them. After that, every map is black while the game gets the battle ready.
    /// </summary>
    public class MapLoadingScreen : MonoBehaviour
    {
        private static MapLoadingScreen instance;

        private LoadingScreen loader;
        private MapEntryData map;
        /// <summary>Is this one of our own maps? Others have a loading screen that works.</summary>
        private bool isBuilt;
        private bool isShown;
        private bool hasFailed;
        /// <summary>The frame in which the game began to start the battle, or -1</summary>
        private int startFrame = -1;

        private string status = string.Empty;
        private float progress, shownProgress;
        private float startTime, stepTime;
        private readonly List<string> times = new List<string>();

        private void Awake() => instance = this;

        private bool IsVisible => isShown && (isBuilt || startFrame >= 0);

        private static float Now => Time.realtimeSinceStartup;

        #region For the patches

        public static void Open(LoadingScreen loader)
        {
            if (instance == null)
                return;
            var map = GameManager.instance.lastMapEntry;
            string scene = map?.sceneName == null ? string.Empty : Path.GetFileName(map.sceneName);
            instance.loader = loader;
            instance.map = map;
            instance.isBuilt = scene.StartsWith(CityMaps.SCENE_PREFIX, StringComparison.OrdinalIgnoreCase);
            instance.isShown = true;
            instance.hasFailed = false;
            instance.startFrame = -1;
            instance.status = string.Empty;
            instance.progress = instance.shownProgress = 0f;
            instance.startTime = instance.stepTime = Now;
            instance.times.Clear();
        }

        public static void OnBattleStarts()
        {
            if (instance == null || !instance.isShown)
                return;
            instance.SetStatus("Getting the battle ready");
            instance.progress = 1f;
            instance.startFrame = Time.frameCount;
        }

        public static void OnBattleStarted()
        {
            if (instance == null || !instance.isShown)
                return;
            instance.SetStatus(string.Empty);
            Plugin.logger.LogInfo($"Loaded {instance.map?.metaData.displayName} in {Now - instance.startTime:0.0} s: {string.Join(", ", instance.times)}");
            instance.isShown = false;
        }

        public static void Fail()
        {
            if (instance != null)
                instance.hasFailed = true;
        }

        #endregion

        private void SetStatus(string text)
        {
            if (text == status)
                return;
            if (status != string.Empty)
                times.Add($"{status.ToLowerInvariant()} {Now - stepTime:0.0} s");
            status = text;
            stepTime = Now;
        }

        private void Update()
        {
            if (!isShown)
                return;

            if (startFrame >= 0)
            {
                // The battle starts one frame later. If it didn't, something went wrong, and hiding the game won't help.
                if (Time.frameCount > startFrame + 3)
                    isShown = false;
            }
            else if (loader != null)
            {
                if (loader.status != null)
                    SetStatus(loader.status.text ?? string.Empty);
                if (loader.loadingBar != null)
                    progress = Mathf.Max(progress, Mathf.Clamp01(loader.loadingBar.rectTransform.anchorMax.x));
            }
            else if (GameManager.IsInMainMenu())
            {
                isShown = false;
            }
            shownProgress = Mathf.MoveTowards(shownProgress, progress, Mathf.Max(0.02f, progress - shownProgress) * 4f * Time.unscaledDeltaTime);
        }

        private void OnGUI()
        {
            if (!IsVisible)
                return;
            GUI.depth = -1000;

            float width = MenuGui.Width, height = MenuGui.Height;
            MenuGui.Fill(new Rect(0f, 0f, width, height), new Color(0.07f, 0.07f, 0.075f));
            if (isBuilt && map.image != null && map.image.texture != null)
            {
                // Fills the screen without stretching the picture.
                var picture = map.image.texture;
                float scale = Mathf.Max(width / picture.width, height / picture.height);
                var size = new Vector2(picture.width, picture.height) * scale;
                MenuGui.Texture(new Rect((width - size.x) / 2f, (height - size.y) / 2f, size.x, size.y), picture, new Color(0.55f, 0.55f, 0.55f));
            }

            const float SIDE = 90f;
            MenuGui.Fill(new Rect(0f, height - 250f, width, 250f), new Color(0f, 0f, 0f, 0.7f));
            MenuGui.Label(new Rect(SIDE, height - 225f, width - SIDE * 2f, 70f), map?.metaData.displayName, 56, MenuGui.TEXT);

            if (hasFailed)
            {
                MenuGui.Label(new Rect(SIDE, height - 145f, width - SIDE * 2f, 40f), "This map could not be loaded. The reason is in BepInEx/LogOutput.log.", 26, MenuGui.RED);
                if (MenuGui.Button(new Rect(SIDE, height - 90f, 340f, 50f), "BACK TO THE MENU"))
                    GoBack();
                return;
            }

            // The dots keep moving even if a step takes long.
            string dots = new string('.', 1 + (int)(Now * 2f) % 3);
            MenuGui.Label(new Rect(SIDE, height - 145f, width - SIDE * 2f, 40f), (status == string.Empty ? "Loading" : status) + dots, 26, MenuGui.TEXT);
            MenuGui.Label(new Rect(SIDE, height - 145f, width - SIDE * 2f, 40f), $"{shownProgress * 100f:0} %   {Now - startTime:0} s", 26, MenuGui.DIM, TextAnchor.MiddleRight);
            var bar = new Rect(SIDE, height - 85f, width - SIDE * 2f, 14f);
            MenuGui.Fill(bar, new Color(1f, 1f, 1f, 0.15f));
            MenuGui.Fill(new Rect(bar.x, bar.y, bar.width * shownProgress, bar.height), MenuGui.TEXT);
        }

        private void GoBack()
        {
            isShown = false;
            try
            {
                GameManager.ReturnToMenu();
            }
            catch (Exception exception)
            {
                Plugin.logger.LogError($"Could not leave the map: {exception}");
                SceneManager.LoadScene(1);
            }
        }
    }

    [HarmonyPatch(typeof(LoadingScreen), nameof(LoadingScreen.Start))]
    public class MapLoadingOpenPatch
    {
        static void Prefix(LoadingScreen __instance) => MapLoadingScreen.Open(__instance);
    }

    [HarmonyPatch(typeof(GameManager), "StartIngameLevel")]
    public class MapLoadingStartPatch
    {
        static void Prefix(GameManager __instance)
        {
            if (!__instance.generateNavCache)
                MapLoadingScreen.OnBattleStarts();
        }
    }

    [HarmonyPatch(typeof(GameManager), "StartGame")]
    public class MapLoadingEndPatch
    {
        [HarmonyPriority(Priority.Last)]
        static void Postfix() => MapLoadingScreen.OnBattleStarted();
    }
}
