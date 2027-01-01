using System;
using RavenM.Conquest;
using RavenM.Strategy;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// The picture of the Earth, and what lies over it: the land that each team controls, and the front line between them.
    /// </summary>
    public class ControlMap
    {
        private const float INTERVAL = 1f;
        // Of 255
        private const float TINT = 165f;
        // How many cells away a color can still be seen
        private const float REACH = 1.5f;
        private const float TEAM_LIGHT = 0.75f;
        private const float EDGE_LIGHT = 0.23f;

        private static readonly Color32 FRONT = new Color32(255, 236, 190, 255);

        /// <summary>
        /// The Earth itself. It is large, so it stays as it is, and only what lies over it is painted.
        /// </summary>
        public readonly Texture2D Earth;

        private readonly Texture2D texture;
        private readonly Color32[] pixels = new Color32[EarthBoard.COLUMNS * EarthBoard.ROWS];
        private readonly bool[] isLand = new bool[EarthBoard.COLUMNS * EarthBoard.ROWS];

        private readonly int columns = EarthGrid.Instance.Columns;
        private readonly int rows = EarthGrid.Instance.Rows;
        // Pixels for each cell of the grid
        private readonly int size = EarthBoard.COLUMNS / EarthGrid.Instance.Columns;

        // What is painted.
        private readonly sbyte[] shown;
        private readonly bool[] isOld;
        private bool isEmpty = true;
        private float nextUpdate;
        private int shownTeam = -1;

        public ControlMap()
        {
            // The smaller versions of it are used when the whole Earth is shown.
            Earth = new Texture2D(2, 2, TextureFormat.RGB24, true)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Trilinear,
            };
            Earth.LoadImage(EarthMap.ReadResource("earth_large.jpg"), true);
            Loop(Earth);

            texture = new Texture2D(EarthBoard.COLUMNS, EarthBoard.ROWS, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
            };
            Loop(texture);
            EarthMap.ReadRegions(EarthMap.ReadResource("earth.regions"), (city, start, length) =>
            {
                for (int i = start; i < start + length; i++)
                    isLand[i] = city != ConquestLandscape.SEA;
            });

            shown = new sbyte[columns * rows];
            isOld = new bool[shown.Length];
            for (int i = 0; i < shown.Length; i++)
                shown[i] = -1;
            Upload();
        }

        /// <summary>
        /// The left and the right edge of the Earth meet, but not the top and the bottom.
        /// </summary>
        public static void Loop(Texture2D texture)
        {
            texture.wrapModeU = TextureWrapMode.Repeat;
            texture.wrapModeV = TextureWrapMode.Clamp;
        }

        /// <param name="team">Only show the changes that this team can see, or -1 for all</param>
        /// <param name="canSee">Whether the team sees a cell</param>
        public Texture2D GetTexture(StrategyState state, int team, Func<int, bool> canSee)
        {
            if (state == null || !state.IsStarted)
            {
                if (!isEmpty)
                    Show(x => -1);
                isEmpty = true;
                return texture;
            }
            if (!isEmpty && team == shownTeam && Time.unscaledTime < nextUpdate)
                return texture;

            nextUpdate = Time.unscaledTime + INTERVAL;
            // Someone who just got here has to start with something.
            bool isNew = isEmpty || team != shownTeam;
            isEmpty = false;
            shownTeam = team;
            // Everyone knows who holds a city.
            foreach (var city in state.Cities)
            {
                foreach (int cell in state.LandOfCity(city))
                    Set(cell, state.Control[cell]);
            }
            Show(x => isNew || team == -1 || state.Control[x] == team || shown[x] == team || canSee(x) ? state.Control[x] : shown[x]);
            return texture;
        }

        private void Set(int cell, int owner)
        {
            if (shown[cell] == owner)
                return;
            shown[cell] = (sbyte)owner;
            // The colors reach into the cells next to it.
            for (int y = -1; y <= 1; y++)
            {
                for (int x = -1; x <= 1; x++)
                {
                    int next = EarthGrid.Instance.Step(cell, x, y);
                    if (next != -1)
                        isOld[next] = true;
                }
            }
        }

        private void Show(Func<int, int> getOwner)
        {
            for (int i = 0; i < shown.Length; i++)
                Set(i, getOwner(i));
            bool hasChanged = false;
            for (int i = 0; i < isOld.Length; i++)
            {
                if (!isOld[i])
                    continue;
                isOld[i] = false;
                hasChanged = true;
                Paint(i % columns, i / columns);
            }
            if (hasChanged)
                Upload();
        }

        private void Paint(int column, int row)
        {
            for (int v = 0; v < size; v++)
            {
                for (int u = 0; u < size; u++)
                {
                    int x = column * size + u, y = row * size + v;
                    // Unity starts at the bottom.
                    int i = (EarthBoard.ROWS - 1 - y) * EarthBoard.COLUMNS + x;
                    var color = GetColor(x, y);
                    // The sea keeps the color, so that the coast doesn't get a dark edge.
                    pixels[i] = isLand[i] ? color : new Color32(color.r, color.g, color.b, 0);
                }
            }
        }

        /// <summary>
        /// Soft edges, as the picture is smaller than the screen when it is zoomed in.
        /// </summary>
        private Color32 GetColor(int x, int y)
        {
            // How much of the land around this pixel belongs to each team, which gives smooth lines.
            float placeX = (x + 0.5f) / size - 0.5f, placeY = (y + 0.5f) / size - 0.5f;
            int column = x / size, row = y / size;
            float blue = 0f, red = 0f, all = 0f;
            for (int v = Math.Max(0, row - 1); v <= Math.Min(rows - 1, row + 1); v++)
            {
                for (int u = column - 1; u <= column + 1; u++)
                {
                    int cell = v * columns + (u + columns) % columns;
                    if (EarthGrid.Instance.LandPartOf(cell) == 0)
                        continue;
                    float weight = (REACH - Math.Abs(placeX - u)) * (REACH - Math.Abs(placeY - v));
                    all += weight;
                    if (shown[cell] == 0)
                        blue += weight;
                    else if (shown[cell] == 1)
                        red += weight;
                }
            }
            if (blue + red <= 0f)
                return default;
            blue /= all;
            red /= all;

            var team = EarthMap.TEAMS[blue > red ? 0 : 1];
            float held = blue + red;
            // A darker edge to the land of nobody
            float light = EDGE_LIGHT + (TEAM_LIGHT - EDGE_LIGHT) * Mathf.Clamp01((held - 0.5f) / 0.4f);
            float alpha = TINT * Mathf.Clamp01((held - 0.35f) / 0.2f);
            float front = held > 0.6f ? Mathf.Clamp01((Mathf.Min(blue, red) * 2f - 0.3f) / 0.25f) : 0f;
            return new Color32(Blend(team.r * light, FRONT.r, front), Blend(team.g * light, FRONT.g, front), Blend(team.b * light, FRONT.b, front), Blend(alpha, 255f, front));
        }

        private static byte Blend(float from, float to, float part) => (byte)(from + (to - from) * part);

        private void Upload()
        {
            texture.SetPixels32(pixels);
            texture.Apply(false);
        }
    }
}
