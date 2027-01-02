using System;
using RavenM.Strategy;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// Shows a battle that the computer fights on a small map.
    /// </summary>
    public class BattleView
    {
        private const float HEADER = 128f;
        private const float FOOTER = 84f;
        private const float MARGIN = 24f;

        /// <summary>The pixels of the ground for each meter.</summary>
        private const int DETAIL = 2;

        private static readonly Color[] TEAMS = { new Color(0.45f, 0.68f, 1f), new Color(1f, 0.42f, 0.36f) };
        private static readonly string[] NAMES = { "BLUE", "RED" };
        private static readonly Color DARK = new Color(0f, 0f, 0f, 0.75f);

        private Texture2D ground;
        private BattleSimulation shown;
        private static Texture2D dot;

        private Rect field;
        private float scale;

        /// <returns>true if the host doesn't want to wait for the result</returns>
        public bool Draw(StrategyModel model, BattleSimulation simulation)
        {
            // Leaves some space below for the chat.
            float height = Mathf.Min(MenuGui.Height - 220f, (MenuGui.Width - 120f) / (float)(BattleSimulation.WIDTH / BattleSimulation.HEIGHT) + HEADER + FOOTER);
            float width = (height - HEADER - FOOTER) * (float)(BattleSimulation.WIDTH / BattleSimulation.HEIGHT) + MARGIN * 2f;
            var panel = new Rect((MenuGui.Width - width) / 2f, 30f, width, height);
            MenuGui.Fill(new Rect(0f, 0f, MenuGui.Width, MenuGui.Height), new Color(0f, 0f, 0f, 0.6f));
            MenuGui.Fill(new Rect(panel.x - 2f, panel.y - 2f, panel.width + 4f, panel.height + 4f), new Color(1f, 1f, 1f, 0.25f));
            MenuGui.Fill(panel, new Color(0.08f, 0.08f, 0.085f, 1f));

            field = new Rect(panel.x + MARGIN, panel.y + HEADER, panel.width - MARGIN * 2f, panel.height - HEADER - FOOTER);
            scale = field.width / (float)BattleSimulation.WIDTH;
            DrawHeader(model, simulation, panel);

            // Everything else only reacts to the mouse.
            if (Event.current.type == EventType.Repaint)
                DrawField(simulation, model.State);

            var footer = new Rect(field.x, field.yMax + 14f, field.width, 56f);
            int seconds = (int)simulation.Time;
            MenuGui.Label(footer, $"{seconds / 60}:{seconds % 60:00}   {BattleSimulation.PACE:0}x speed", 22, MenuGui.DIM);
            bool isSkipped = false;
            if (!model.IsHost)
                MenuGui.Label(footer, "The computer fights this battle.", 22, MenuGui.DIM, TextAnchor.MiddleRight);
            else
                isSkipped = MenuGui.Button(new Rect(footer.xMax - 220f, footer.y, 220f, 56f), simulation.Winner == -1 ? "SKIP" : "CONTINUE", 24, color: new Color(1f, 1f, 1f, 0.1f));
            if (simulation.Winner != -1)
                DrawWinner(simulation);

            // Clicks must not reach anything behind it.
            if (Event.current.isMouse)
                Event.current.Use();
            return isSkipped;
        }

        private void DrawHeader(StrategyModel model, BattleSimulation simulation, Rect panel)
        {
            MenuGui.Label(new Rect(field.x, panel.y + 8f, field.width, 44f), $"BATTLE: {model.State.Battle.Place.ToUpperInvariant()}", 28, MenuGui.TEXT, TextAnchor.MiddleCenter);
            float half = field.width / 2f - 8f;
            for (int team = 0; team < 2; team++)
            {
                var anchor = team == 0 ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight;
                float x = team == 0 ? field.x : field.xMax - half;
                MenuGui.Label(new Rect(x, panel.y + 48f, half, 26f), $"{NAMES[team]} ({model.Players[team]})", 20, TEAMS[team], anchor);
                MenuGui.Label(new Rect(x, panel.y + 74f, half, 26f), $"{simulation.CountSoldiers(team)} soldiers, {simulation.CountVehicles(team)} vehicles", 20, MenuGui.TEXT, anchor);
                // Both bars shrink to the outside.
                float strength = (float)simulation.GetStrength(team) * half;
                MenuGui.Fill(new Rect(x, panel.y + 104f, half, 10f), new Color(1f, 1f, 1f, 0.1f));
                MenuGui.Fill(new Rect(team == 0 ? x : x + half - strength, panel.y + 104f, strength, 10f), TEAMS[team]);
            }
        }

        private void DrawWinner(BattleSimulation simulation)
        {
            var banner = new Rect(field.x, field.center.y - 50f, field.width, 100f);
            MenuGui.Fill(banner, DARK);
            MenuGui.Label(banner, $"{NAMES[simulation.Winner]} WINS", 52, TEAMS[simulation.Winner], TextAnchor.MiddleCenter);
        }

        #region Field

        private Vector2 ToField(double x, double y) => new Vector2(field.x + (float)x * scale, field.y + (float)y * scale);

        /// <summary>
        /// Planes come from outside, and those who lose run away.
        /// </summary>
        private static bool IsInside(SimulatedFighter fighter) => fighter.X >= fighter.Radius && fighter.X <= BattleSimulation.WIDTH - fighter.Radius
            && fighter.Y >= fighter.Radius && fighter.Y <= BattleSimulation.HEIGHT - fighter.Radius;

        private void DrawField(BattleSimulation simulation, StrategyState state)
        {
            if (shown != simulation || ground == null)
            {
                if (ground != null)
                    UnityEngine.Object.Destroy(ground);
                ground = CreateGround(simulation, state.GetBattleBiome(), state.Battle.IsNight);
                shown = simulation;
            }
            MenuGui.Texture(field, ground, Color.white);

            foreach (var wreck in simulation.Wrecks)
                DrawWreck(wreck, (float)(simulation.Time - wreck.Time));
            foreach (var fighter in simulation.Fighters)
            {
                if (!fighter.IsVehicle && IsInside(fighter))
                    DrawDot(ToField(fighter.X, fighter.Y), 5f, TEAMS[fighter.Team]);
            }
            foreach (var fighter in simulation.Fighters)
            {
                if (fighter.IsVehicle && !fighter.IsFlying && IsInside(fighter))
                    DrawVehicle(fighter);
            }
            foreach (var shot in simulation.Shots)
                DrawShot(shot, (float)(simulation.Time - shot.Time));
            foreach (var fighter in simulation.Fighters)
            {
                if (fighter.IsVehicle && fighter.IsFlying && IsInside(fighter))
                    DrawVehicle(fighter);
            }
        }

        private void DrawVehicle(SimulatedFighter fighter)
        {
            var position = ToField(fighter.X, fighter.Y);
            float size = Mathf.Max(11f, (float)fighter.Radius * scale * 1.1f);
            var previous = GUI.matrix;
            string icon = fighter.Kind;
            var area = new Rect(position.x - size * 1.6f, position.y - size * 0.8f, size * 3.2f, size * 1.6f);
            if (fighter.IsPlane)
            {
                // Seen from above, with the nose at the top.
                icon = fighter.Kind == "BomberPlane" ? "bomber" : "jet";
                area = new Rect(position.x - size, position.y - size, size * 2f, size * 2f);
                float angle = Mathf.Atan2((float)fighter.HeadingY, (float)fighter.HeadingX) * Mathf.Rad2Deg + 90f;
                GUIUtility.RotateAroundPivot(angle, position * MenuGui.Scale);
            }
            else if (fighter.HeadingX < 0.0)
                GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), position * MenuGui.Scale);
            // An edge, so that it can be seen on any ground.
            foreach (var offset in EDGES)
                Icons.Draw(new Rect(area.x + offset.x, area.y + offset.y, area.width, area.height), icon, DARK);
            Icons.Draw(area, icon, TEAMS[fighter.Team]);
            GUI.matrix = previous;

            float health = (float)(fighter.Health / fighter.MaxHealth);
            if (health >= 0.99f)
                return;
            var bar = new Rect(position.x - size, position.y - size - 5f, size * 2f, 4f);
            MenuGui.Fill(bar, DARK);
            MenuGui.Fill(new Rect(bar.x, bar.y, bar.width * Mathf.Clamp01(health), bar.height), health > 0.5f ? MenuGui.GREEN : health > 0.25f ? MenuGui.YELLOW : MenuGui.RED);
        }

        private static readonly Vector2[] EDGES = { new Vector2(-1.5f, 0f), new Vector2(1.5f, 0f), new Vector2(0f, -1.5f), new Vector2(0f, 1.5f) };

        private void DrawWreck(SimulatedWreck wreck, float age)
        {
            var position = ToField(wreck.X, wreck.Y);
            float size = (float)wreck.Radius * scale;
            if (!wreck.IsVehicle)
            {
                if (!wreck.IsSunk)
                    DrawDot(position, 3f, new Color(0.3f, 0.06f, 0.05f, 0.6f));
                return;
            }
            if (!wreck.IsSunk)
                DrawDot(position, size, new Color(0.06f, 0.05f, 0.04f, 0.75f));
            else if (age < 20f)
                DrawDot(position, size, new Color(0.8f, 0.9f, 1f, 0.5f * (1f - age / 20f)));
            if (age < 7f)
            {
                float part = age / 7f;
                DrawDot(position, size * (0.8f + part * 1.4f), new Color(1f, 0.75f - part * 0.5f, 0.15f, 0.9f * (1f - part)));
            }
        }

        private void DrawShot(SimulatedShot shot, float age)
        {
            Vector2 from = ToField(shot.FromX, shot.FromY), to = ToField(shot.ToX, shot.ToY);
            if (age < 1.2f)
            {
                var color = Color.Lerp(TEAMS[shot.Team], Color.white, 0.5f);
                color.a = (shot.IsHeavy ? 0.9f : 0.55f) * (1f - age / 1.2f);
                MenuGui.Line(from.x < to.x ? from : to, from.x < to.x ? to : from, shot.IsHeavy ? 2.5f : 1.2f, color);
            }
            if (shot.IsHeavy && age < 4f)
                DrawDot(to, 5f + age * 3f, new Color(1f, 0.7f, 0.25f, 0.8f * (1f - age / 4f)));
        }

        private static void DrawDot(Vector2 position, float radius, Color color)
        {
            if (dot == null)
                dot = CreateDot();
            MenuGui.Texture(new Rect(position.x - radius, position.y - radius, radius * 2f, radius * 2f), dot, color);
        }

        /// <summary>
        /// A circle with a dark edge.
        /// </summary>
        private static Texture2D CreateDot()
        {
            const int SIZE = 32;
            var texture = new Texture2D(SIZE, SIZE, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[SIZE * SIZE];
            for (int y = 0; y < SIZE; y++)
            {
                for (int x = 0; x < SIZE; x++)
                {
                    float distance = new Vector2(x + 0.5f - SIZE / 2f, y + 0.5f - SIZE / 2f).magnitude;
                    float light = Mathf.Lerp(1f, 0.1f, Mathf.InverseLerp(10f, 12f, distance));
                    pixels[y * SIZE + x] = new Color(light, light, light, Mathf.Clamp01(SIZE / 2f - distance));
                }
            }
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        #endregion

        #region Ground

        private static Texture2D CreateGround(BattleSimulation simulation, Biome biome, bool isNight)
        {
            int width = (int)BattleSimulation.WIDTH * DETAIL, height = (int)BattleSimulation.HEIGHT * DETAIL;
            var pixels = new Color[width * height];
            Color land = biome == Biome.Desert ? new Color(0.66f, 0.56f, 0.38f)
                : biome == Biome.Snow ? new Color(0.74f, 0.78f, 0.82f)
                : biome == Biome.Jungle ? new Color(0.2f, 0.34f, 0.16f) : new Color(0.34f, 0.42f, 0.22f);
            var water = new Color(0.1f, 0.24f, 0.36f);
            var sand = new Color(0.72f, 0.65f, 0.46f);
            float offset = simulation.Seed % 1000;
            var light = isNight ? new Color(0.5f, 0.55f, 0.72f) : Color.white;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float noise = Mathf.PerlinNoise(x * 0.012f + offset, y * 0.012f) * 0.7f + Mathf.PerlinNoise(x * 0.07f, y * 0.07f + offset) * 0.3f;
                    float depth = (float)(simulation.GetShore((double)x / DETAIL) - (double)y / DETAIL);
                    var color = depth > 0f ? Color.Lerp(sand, water, Mathf.Clamp01(depth / 9f + 0.35f)) * (0.88f + noise * 0.24f)
                        : Color.Lerp(sand, land, Mathf.Clamp01(-depth / 10f)) * (0.78f + noise * 0.44f);
                    // Textures start at the bottom.
                    pixels[(height - 1 - y) * width + x] = color;
                }
            }

            void Paint(double fromX, double fromY, double toX, double toY, Func<float, float, Color?> getColor)
            {
                int left = Mathf.Max(0, (int)(fromX * DETAIL)), right = Mathf.Min(width - 1, (int)(toX * DETAIL));
                int top = Mathf.Max(0, (int)(fromY * DETAIL)), bottom = Mathf.Min(height - 1, (int)(toY * DETAIL));
                for (int y = top; y <= bottom; y++)
                {
                    for (int x = left; x <= right; x++)
                    {
                        var color = getColor((float)x / DETAIL, (float)y / DETAIL);
                        if (color != null)
                            pixels[(height - 1 - y) * width + x] = color.Value;
                    }
                }
            }

            var tree = biome == Biome.Desert ? new Color(0.44f, 0.43f, 0.25f) : biome == Biome.Snow ? new Color(0.35f, 0.45f, 0.42f) : new Color(0.13f, 0.24f, 0.1f);
            foreach (var cover in simulation.Cover)
            {
                float x = (float)cover.X, y = (float)cover.Y, radius = (float)cover.Radius;
                if (cover.IsHouse)
                {
                    float shade = 0.42f + Mathf.Repeat(x * 7.3f, 1f) * 0.2f;
                    var roof = new Color(shade + 0.05f, shade, shade * 0.93f);
                    Paint(x - radius + 1.5f, y - radius * 0.8f + 1.5f, x + radius + 1.5f, y + radius * 0.8f + 1.5f, (a, b) => new Color(0.1f, 0.1f, 0.1f));
                    Paint(x - radius, y - radius * 0.8f, x + radius, y + radius * 0.8f, (a, b) => b < y ? roof : roof * 0.8f);
                }
                else
                {
                    Paint(x - radius, y - radius, x + radius, y + radius, (a, b) =>
                    {
                        float distance = new Vector2(a - x, b - y).magnitude / radius;
                        return distance > 0.75f + Mathf.PerlinNoise(a * 0.6f, b * 0.6f) * 0.3f ? (Color?)null : tree * (1.25f - 0.4f * Mathf.Clamp01((a + b - x - y) / radius + 0.5f));
                    });
                }
            }

            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] *= light;
                pixels[i].a = 1f;
            }
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        #endregion
    }
}
